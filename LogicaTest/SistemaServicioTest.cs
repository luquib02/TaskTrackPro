using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dominio;
using Repositorio;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaTest
{
    [TestClass]
    public class SistemaServicioTest
    {
        private SistemaServicio _servicio;
        private UsuarioMemoria _usuarioRepo;
        private ProyectoMemoria _proyectoRepo;
        private RecursoMemoria _recursoRepo;
        private NotificacionMemoria _notificacionRepo;
        
        [TestInitialize]
        public void Setup()
        {
            _usuarioRepo = new UsuarioMemoria(true); // modo test
            _proyectoRepo = new ProyectoMemoria();
            _recursoRepo = new RecursoMemoria();
            _notificacionRepo = new NotificacionMemoria();
            
            _servicio = new SistemaServicio(_usuarioRepo, _proyectoRepo, _recursoRepo, _notificacionRepo);
            
            // Crear un usuario admin para pruebas
            var admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(2000, 1, 1), "Admin123@");
            _usuarioRepo.Agregar(admin);
        }
        
        [TestMethod]
        public void LoginYLogout_DebenFuncionarCorrectamente()
        {
            // Arrange
            string email = "admin@test.com";
            string contrasena = "Admin123@";
            
            // Act
            var usuario = _servicio.Login(email, contrasena);
            
            // Assert
            Assert.IsNotNull(usuario);
            Assert.IsNotNull(_servicio.UsuarioLogueado);
            Assert.AreEqual(email, _servicio.UsuarioLogueado.Email);
            
            // Act Logout
            _servicio.Logout();
            
            // Assert Logout
            Assert.IsNull(_servicio.UsuarioLogueado);
        }
        
        [TestMethod]
        public void FlujoCompletoCreacionProyectoTareasYRutaCritica()
        {
            // 1. Login como admin
            _servicio.Login("admin@test.com", "Admin123@");
            
            // 2. Crear usuarios
            var user1 = _servicio.CrearUsuario("Juan", "Perez", "juan@test.com",
                new DateTime(1990, 1, 1), "User123@");
            var user2 = _servicio.CrearUsuario("Maria", "Garcia", "maria@test.com",
                new DateTime(1995, 1, 1), "User123@");
            
            // 3. Logout y login como user1
            _servicio.Logout();
            _servicio.Login("juan@test.com", "User123@");
            
            // 4. Crear proyecto
            var proyecto = _servicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30),
                new List<Usuario> { user2 });
            
            // 5. Crear tareas
            _servicio.CrearTarea(proyecto.IdProyecto, "Análisis", "Análisis de requerimientos", 3);
            _servicio.CrearTarea(proyecto.IdProyecto, "Diseño", "Diseño del sistema", 5);
            _servicio.CrearTarea(proyecto.IdProyecto, "Desarrollo", "Desarrollo del sistema", 8);
            _servicio.CrearTarea(proyecto.IdProyecto, "Pruebas", "Pruebas del sistema", 4);
            
            var tareas = _servicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            Assert.AreEqual(4, tareas.Count);
            
            // 6. Agregar dependencias
            var analisis = tareas[0];
            var diseno = tareas[1];
            var desarrollo = tareas[2];
            var pruebas = tareas[3];
            
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, diseno, analisis);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, desarrollo, diseno);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, pruebas, desarrollo);
            
            // 7. Crear recursos (como admin)
            _servicio.Logout();
            _servicio.Login("admin@test.com", "Admin123@");
            
            var recurso1 = _servicio.CrearRecurso("Analista Senior", "Analista con experiencia", TipoRecurso.HUMANO);
            var recurso2 = _servicio.CrearRecurso("Desarrollador", "Desarrollador Full Stack", TipoRecurso.HUMANO);
            var recurso3 = _servicio.CrearRecurso("Servidor AWS", "Servidor de producción", TipoRecurso.INFRAESTRUCTURA);
            
            // 8. Volver a user1 y asignar recursos
            _servicio.Logout();
            _servicio.Login("juan@test.com", "User123@");
            
            _servicio.AsignarRecursosTarea(proyecto.IdProyecto, analisis, new List<Recurso> { recurso1 });
            _servicio.AsignarRecursosTarea(proyecto.IdProyecto, desarrollo, new List<Recurso> { recurso2, recurso3 });
            
            // 9. Calcular ruta crítica
            var rutaCritica = _servicio.CalcularRutaCritica(proyecto.IdProyecto);
            
            // La ruta crítica debe ser: Análisis -> Diseño -> Desarrollo -> Pruebas
            Assert.AreEqual(4, rutaCritica.Count);
            Assert.IsTrue(rutaCritica.Contains(analisis));
            Assert.IsTrue(rutaCritica.Contains(diseno));
            Assert.IsTrue(rutaCritica.Contains(desarrollo));
            Assert.IsTrue(rutaCritica.Contains(pruebas));
            
            // 10. Verificar fecha de finalización
            var fechaFin = _servicio.CalcularFechaFinalizacionProyecto(proyecto.IdProyecto);
            // 3 + 5 + 8 + 4 = 20 días
            Assert.AreEqual(proyecto.FechaInicio.AddDays(20), fechaFin);
            
            // 11. Marcar tarea como completada (como user2)
            _servicio.Logout();
            _servicio.Login("maria@test.com", "User123@");
            
            _servicio.MarcarTareaCompletada(proyecto.IdProyecto, analisis, DateTime.Now);
            Assert.AreEqual(Tarea.EstadoTarea.COMPLETADA, analisis.Estado);
            
            // 12. Verificar que todas las tareas son críticas (holgura = 0)
            Assert.IsTrue(_servicio.EsTareaCritica(proyecto.IdProyecto, analisis));
            Assert.IsTrue(_servicio.EsTareaCritica(proyecto.IdProyecto, diseno));
            Assert.IsTrue(_servicio.EsTareaCritica(proyecto.IdProyecto, desarrollo));
            Assert.IsTrue(_servicio.EsTareaCritica(proyecto.IdProyecto, pruebas));
        }
        
        [TestMethod]
        public void ProyectoConTareasParalelas_CalculaRutaCriticaCorrectamente()
        {
            // Login
            _servicio.Login("admin@test.com", "Admin123@");
            
            // Crear proyecto
            var proyecto = _servicio.CrearProyecto("Proyecto con rutas paralelas", "Test",
                DateTime.Today, DateTime.Today.AddDays(60));
            
            // Crear tareas
            _servicio.CrearTarea(proyecto.IdProyecto, "Inicio", "Tarea inicial", 2);
            _servicio.CrearTarea(proyecto.IdProyecto, "Ruta A-1", "Primera tarea ruta A", 5);
            _servicio.CrearTarea(proyecto.IdProyecto, "Ruta A-2", "Segunda tarea ruta A", 3);
            _servicio.CrearTarea(proyecto.IdProyecto, "Ruta B-1", "Primera tarea ruta B", 4);
            _servicio.CrearTarea(proyecto.IdProyecto, "Ruta B-2", "Segunda tarea ruta B", 6);
            _servicio.CrearTarea(proyecto.IdProyecto, "Fin", "Tarea final", 2);
            
            var tareas = _servicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            var inicio = tareas[0];
            var rutaA1 = tareas[1];
            var rutaA2 = tareas[2];
            var rutaB1 = tareas[3];
            var rutaB2 = tareas[4];
            var fin = tareas[5];
            
            // Crear dependencias
            // Ruta A: Inicio -> A1 -> A2 -> Fin (2 + 5 + 3 + 2 = 12 días)
            // Ruta B: Inicio -> B1 -> B2 -> Fin (2 + 4 + 6 + 2 = 14 días) <- Esta es la crítica
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, rutaA1, inicio);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, rutaA2, rutaA1);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, rutaB1, inicio);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, rutaB2, rutaB1);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, fin, rutaA2);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, fin, rutaB2);
            
            // Calcular ruta crítica
            var rutaCritica = _servicio.CalcularRutaCritica(proyecto.IdProyecto);
            
            // La ruta crítica debe ser: Inicio -> B1 -> B2 -> Fin
            Assert.IsTrue(rutaCritica.Contains(inicio));
            Assert.IsTrue(rutaCritica.Contains(rutaB1));
            Assert.IsTrue(rutaCritica.Contains(rutaB2));
            Assert.IsTrue(rutaCritica.Contains(fin));
            
            // Las tareas de la ruta A no deben estar en la ruta crítica
            Assert.IsFalse(rutaCritica.Contains(rutaA1));
            Assert.IsFalse(rutaCritica.Contains(rutaA2));
            
            // Verificar holguras
            var holguraA1 = _servicio.CalcularHolguraTarea(proyecto.IdProyecto, rutaA1);
            var holguraA2 = _servicio.CalcularHolguraTarea(proyecto.IdProyecto, rutaA2);
            Assert.IsTrue(holguraA1 > 0);
            Assert.IsTrue(holguraA2 > 0);
        }
        
        [TestMethod]
        public void ObtenerEstadisticasProyecto_RetornaInformacionCorrecta()
        {
            // Login
            _servicio.Login("admin@test.com", "Admin123@");
            
            // Crear proyecto con tareas
            var proyecto = _servicio.CrearProyecto("Proyecto Estadísticas", "Test",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            _servicio.CrearTarea(proyecto.IdProyecto, "Tarea 1", "Desc", 5);
            _servicio.CrearTarea(proyecto.IdProyecto, "Tarea 2", "Desc", 3);
            _servicio.CrearTarea(proyecto.IdProyecto, "Tarea 3", "Desc", 7);
            
            var tareas = _servicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[2], tareas[1]);
            
            // Obtener estadísticas
            var stats = _servicio.ObtenerEstadisticasProyecto(proyecto.IdProyecto);
            
            Assert.AreEqual(proyecto.IdProyecto, stats.ProyectoId);
            Assert.AreEqual("Proyecto Estadísticas", stats.NombreProyecto);
            Assert.AreEqual(3, stats.TotalTareas);
            Assert.AreEqual(3, stats.TareasCriticas); // Todas son críticas en cadena
            
            // Fecha de finalización: 5 + 3 + 7 = 15 días
            var fechaEsperada = proyecto.FechaInicio.AddDays(15);
            Assert.AreEqual(fechaEsperada, stats.FechaFinalizacionEstimada);
        }
        
        [TestMethod]
        public void NotificacionesCambioTareaCritica_SeGeneranCorrectamente()
        {
            // Login como admin
            _servicio.Login("admin@test.com", "Admin123@");
            
            // Crear usuario
            var user1 = _servicio.CrearUsuario("User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            
            // Login como user
            _servicio.Logout();
            _servicio.Login("user@test.com", "User123@");
            
            // Crear proyecto y tareas
            var proyecto = _servicio.CrearProyecto("Proyecto Notificaciones", "Test",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            _servicio.CrearTarea(proyecto.IdProyecto, "Tarea Crítica", "Desc", 5);
            
            var tareas = _servicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            var tareaCritica = tareas[0];
            
            // Verificar notificaciones antes del cambio
            var notificacionesAntes = _servicio.ObtenerNotificacionesUsuario(user1.Id).Count;
            
            // Actualizar tarea crítica (cambiar duración)
            tareaCritica.Duracion = 8;
            _servicio.ActualizarTarea(proyecto.IdProyecto, tareaCritica);
            
            // Verificar que se generó notificación
            var notificacionesDespues = _servicio.ObtenerNotificacionesUsuario(user1.Id).Count;
            Assert.IsTrue(notificacionesDespues > notificacionesAntes);
            
            // Verificar notificaciones no leídas
            var noLeidas = _servicio.ObtenerNotificacionesNoLeidas(user1.Id);
            Assert.IsTrue(noLeidas.Count > 0);
            
            // Marcar como leída
            var notificacion = noLeidas[0];
            _servicio.MarcarNotificacionComoLeida(notificacion.idNotificacion);
            
            // Verificar que se marcó como leída
            var noLeidasDespues = _servicio.ObtenerNotificacionesNoLeidas(user1.Id);
            Assert.AreEqual(noLeidas.Count - 1, noLeidasDespues.Count);
        }
        
        [TestMethod]
        public void ObtenerTareasConHolgura_RetornaCorrectamente()
        {
            // Login
            _servicio.Login("admin@test.com", "Admin123@");
            
            // Crear proyecto con tareas paralelas
            var proyecto = _servicio.CrearProyecto("Proyecto Holguras", "Test",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            // Crear estructura con holgura
            _servicio.CrearTarea(proyecto.IdProyecto, "Inicio", "Desc", 2);
            _servicio.CrearTarea(proyecto.IdProyecto, "Critica 1", "Desc", 5);
            _servicio.CrearTarea(proyecto.IdProyecto, "Critica 2", "Desc", 3);
            _servicio.CrearTarea(proyecto.IdProyecto, "Con Holgura", "Desc", 2);
            _servicio.CrearTarea(proyecto.IdProyecto, "Fin", "Desc", 1);
            
            var tareas = _servicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            var inicio = tareas[0];
            var critica1 = tareas[1];
            var critica2 = tareas[2];
            var conHolgura = tareas[3];
            var fin = tareas[4];
            
            // Dependencias
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, critica1, inicio);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, critica2, critica1);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, conHolgura, inicio);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, fin, critica2);
            _servicio.AgregarDependenciaTarea(proyecto.IdProyecto, fin, conHolgura);
            
            // Obtener tareas con holgura
            var tareasConHolgura = _servicio.ObtenerTareasConHolgura(proyecto.IdProyecto);
            
            // Solo la tarea "Con Holgura" debe aparecer en la lista
            Assert.IsTrue(tareasConHolgura.Any(t => t.Tarea.Titulo == "Con Holgura"));
            Assert.IsFalse(tareasConHolgura.Any(t => t.Tarea.Titulo == "Critica 1"));
            Assert.IsFalse(tareasConHolgura.Any(t => t.Tarea.Titulo == "Critica 2"));
        }
    }
}