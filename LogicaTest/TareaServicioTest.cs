using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dominio;
using Repositorio;
using Logica;

namespace LogicaTest
{
    [TestClass]
    public class TareaServicioTest
    {
        private TareaServicio _tareaServicio;
        private ProyectoServicio _proyectoServicio;
        private UsuarioServicio _usuarioServicio;
        private RecursoServicio _recursoServicio;
        
        private ProyectoMemoria _proyectoRepo;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        private RecursoMemoria _recursoRepo;
        
        private Usuario _adminUser;
        private Usuario _normalUser1;
        private Usuario _normalUser2;
        private Proyecto _proyecto;
        
        [TestInitialize]
        public void Setup()
        {
            _proyectoRepo = new ProyectoMemoria();
            _usuarioRepo = new UsuarioMemoria(true);
            _notificacionRepo = new NotificacionMemoria();
            _recursoRepo = new RecursoMemoria();
            
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio);
            _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionRepo, _usuarioServicio, _proyectoRepo);
            
            // Crear usuarios de prueba
            _adminUser = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(2000, 1, 1), "Admin123@");
            _normalUser1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _normalUser2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_adminUser);
            _usuarioRepo.Agregar(_normalUser1);
            _usuarioRepo.Agregar(_normalUser2);
            
            // Crear proyecto de prueba
            _usuarioServicio.Login("user1@test.com", "User123@");
            _proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción test",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser2 });
        }
        
        [TestMethod]
        public void CrearTarea_ConPermisos_DebeCrearTarea()
        {
            // Arrange
            string titulo = "Tarea Test";
            string descripcion = "Descripción tarea";
            int duracion = 5;
            
            // Act
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, titulo, descripcion, duracion);
            
            // Assert
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            Assert.AreEqual(1, tareas.Count);
            Assert.AreEqual(titulo, tareas[0].Titulo);
            Assert.AreEqual(descripcion, tareas[0].Descripcion);
            Assert.AreEqual(duracion, tareas[0].Duracion);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearTarea_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Logout();
            
            // Act
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Test", "Test", 5);
        }
        
        [TestMethod]
        public void MarcarTareaCompletada_ConPermisoLectura_DebeMarcarCompletada()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea Test", "Desc", 5);
            var tarea = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto)[0];
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@"); // Miembro del proyecto
            
            // Act
            _tareaServicio.MarcarTareaCompletada(_proyecto.IdProyecto, tarea, DateTime.Now);
            
            // Assert
            Assert.AreEqual(Tarea.EstadoTarea.COMPLETADA, tarea.Estado);
        }
        
        [TestMethod]
        public void AgregarDependencia_ConPermisos_DebeAgregarDependencia()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea 1", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea 2", "Desc", 5);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            // Act
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            
            // Assert
            Assert.AreEqual(1, tarea2.Dependencias.Count);
            Assert.IsTrue(tarea2.Dependencias.Contains(tarea1));
        }
        
        [TestMethod]
        public void AsignarRecursos_ConPermisos_DebeAsignarRecursos()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea Test", "Desc", 5);
            var tarea = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto)[0];
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            var recurso1 = _recursoServicio.CrearRecurso("Desarrollador", "Dev Senior", TipoRecurso.HUMANO);
            var recurso2 = _recursoServicio.CrearRecurso("Servidor", "AWS", TipoRecurso.INFRAESTRUCTURA);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            // Act
            _tareaServicio.AsignarRecursos(_proyecto.IdProyecto, tarea, new List<Recurso> { recurso1, recurso2 });
            
            // Assert
            Assert.AreEqual(2, tarea.RecursosAsignados.Count);
        }
        
        [TestMethod]
        public void DesasignarRecursos_ConPermisos_DebeDesasignarRecursos()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea Test", "Desc", 5);
            var tarea = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto)[0];
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            var recurso = _recursoServicio.CrearRecurso("Desarrollador", "Dev Senior", TipoRecurso.HUMANO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            _tareaServicio.AsignarRecursos(_proyecto.IdProyecto, tarea, new List<Recurso> { recurso });
            
            // Act
            _tareaServicio.DesasignarRecursos(_proyecto.IdProyecto, tarea, new List<Recurso> { recurso });
            
            // Assert
            Assert.AreEqual(0, tarea.RecursosAsignados.Count);
        }
        
        [TestMethod]
        public void CalcularRutaCritica_ConTareasSecuenciales_DebeIdentificarRutaCritica()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea A", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea B", "Desc", 2);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea C", "Desc", 4);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tareaA = tareas[0];
            var tareaB = tareas[1];
            var tareaC = tareas[2];
            
            // B depende de A, C depende de B (A → B → C)
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaB, tareaA);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaC, tareaB);
            
            // Act
            var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
            
            // Assert
            Assert.AreEqual(3, rutaCritica.Count);
            Assert.IsTrue(rutaCritica.Contains(tareaA));
            Assert.IsTrue(rutaCritica.Contains(tareaB));
            Assert.IsTrue(rutaCritica.Contains(tareaC));
        }
        
        [TestMethod]
        public void CalcularRutaCritica_ConTareasParalelas_DebeIdentificarRutaMasLarga()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea A", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea B", "Desc", 2);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea C", "Desc", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea D", "Desc", 4);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tareaA = tareas[0];
            var tareaB = tareas[1];
            var tareaC = tareas[2];
            var tareaD = tareas[3];
            
            // A → B → D (3 + 2 + 4 = 9 días)
            // A → C → D (3 + 5 + 4 = 12 días) - Esta es la ruta crítica
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaB, tareaA);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaC, tareaA);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaD, tareaB);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaD, tareaC);
            
            // Act
            var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
            
            // Assert
            Assert.IsTrue(rutaCritica.Contains(tareaA));
            Assert.IsTrue(rutaCritica.Contains(tareaC));
            Assert.IsTrue(rutaCritica.Contains(tareaD));
            Assert.IsFalse(rutaCritica.Contains(tareaB)); // B no está en la ruta crítica
        }
        
        [TestMethod]
        public void CalcularFechaFinalizacionProyecto_ConTareasSinDependencias_DebeCalcularFecha()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea 1", "Desc", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea 2", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea 3", "Desc", 7);
            
            // Act
            var fechaFinalizacion = _tareaServicio.CalcularFechaFinalizacionProyecto(_proyecto);
            
            // Assert
            // La tarea más larga es de 7 días
            Assert.AreEqual(_proyecto.FechaInicio.AddDays(7), fechaFinalizacion);
        }
        
        [TestMethod]
        public void CalcularFechaFinalizacionProyecto_ConDependencias_DebeCalcularFecha()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea A", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea B", "Desc", 2);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea C", "Desc", 4);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tareaA = tareas[0];
            var tareaB = tareas[1];
            var tareaC = tareas[2];
            
            // A → B → C (3 + 2 + 4 = 9 días)
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaB, tareaA);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaC, tareaB);
            
            // Act
            var fechaFinalizacion = _tareaServicio.CalcularFechaFinalizacionProyecto(_proyecto);
            
            // Assert
            Assert.AreEqual(_proyecto.FechaInicio.AddDays(9), fechaFinalizacion);
        }
        
        [TestMethod]
        public void CalcularHolguraTarea_TareaCritica_DebeRetornarCero()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea A", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea B", "Desc", 2);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tareaA = tareas[0];
            var tareaB = tareas[1];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaB, tareaA);
            
            // Act
            var holguraTareaA = _tareaServicio.CalcularHolguraTarea(_proyecto, tareaA);
            
            // Assert
            Assert.AreEqual(0, holguraTareaA); // Tarea crítica tiene holgura 0
        }
        
        [TestMethod]
        public void ActualizarTarea_TareaCritica_DebeNotificarCambio()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea A", "Desc", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea B", "Desc", 2);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tareaA = tareas[0];
            var tareaB = tareas[1];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tareaB, tareaA);
            
            var notificacionesAntes = _notificacionRepo.ObtenerPorUsuario(_normalUser1.Id).Count;
            
            // Act
            tareaA.Duracion = 5; // Cambiar duración de tarea crítica
            _tareaServicio.ActualizarTarea(_proyecto.IdProyecto, tareaA);
            
            // Assert
            var notificacionesDespues = _notificacionRepo.ObtenerPorUsuario(_normalUser1.Id).Count;
            Assert.IsTrue(notificacionesDespues > notificacionesAntes);
        }
    }
}