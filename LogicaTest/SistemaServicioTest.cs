using Dominio;
using Repositorio;

namespace Logica.Test
{
    [TestClass]
    public class SistemaServicioTest
    {
        private SistemaServicio _sistemaServicio;
        private UsuarioMemoria _usuarioRepo;
        private ProyectoMemoria _proyectoRepo;
        private RecursoMemoria _recursoRepo;
        private NotificacionMemoria _notificacionRepo;
        
        private Usuario _admin;
        private Usuario _usuario1;
        private Usuario _usuario2;
        
        [TestInitialize]
        public void Setup()
        {
            // Inicializar repositorios
            _usuarioRepo = new UsuarioMemoria(true); // modo test para no crear admin por defecto
            _proyectoRepo = new ProyectoMemoria();
            _recursoRepo = new RecursoMemoria();
            _notificacionRepo = new NotificacionMemoria();
            
            // Inicializar servicio principal
            _sistemaServicio = new SistemaServicio(_usuarioRepo, _proyectoRepo, _recursoRepo, _notificacionRepo);
            
            // Crear usuarios de prueba
            _admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Admin123@");
            _usuario1 = new Usuario(2, false, "Usuario1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuario2 = new Usuario(3, false, "Usuario2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_admin);
            _usuarioRepo.Agregar(_usuario1);
            _usuarioRepo.Agregar(_usuario2);
        }
        
        #region Tests de Sesión
        
        [TestMethod]
        public void Login_ConCredencialesCorrectas_DebeLoguearUsuario()
        {
            
            var usuario = _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            Assert.IsNotNull(usuario);
            Assert.AreEqual("admin@test.com", usuario.Email);
            Assert.IsNotNull(_sistemaServicio.UsuarioLogueado);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Login_ConCredencialesIncorrectas_DebeArrojarExcepcion()
        {
            
            _sistemaServicio.Login("admin@test.com", "incorrecta");
        }
        
        [TestMethod]
        public void Logout_DebeEstablecerUsuarioLogueadoEnNull()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            _sistemaServicio.Logout();
            
            
            Assert.IsNull(_sistemaServicio.UsuarioLogueado);
        }
        
        #endregion
        
        #region Tests de Gestión de Usuarios
        
        [TestMethod]
        public void CrearUsuario_ConAdminLogueado_DebeCrearUsuario()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            var nuevoUsuario = _sistemaServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            Assert.IsNotNull(nuevoUsuario);
            Assert.AreEqual("test@test.com", nuevoUsuario.Email);
        }
        
        [TestMethod]
        public void ActualizarUsuario_ConAdminLogueado_DebeActualizarUsuario()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            _sistemaServicio.ActualizarUsuario(_usuario1.Id, "NuevoNombre", "NuevoApellido", "nuevo@test.com");
            
            
            var usuarioActualizado = _sistemaServicio.ObtenerUsuarioPorId(_usuario1.Id);
            Assert.AreEqual("NuevoNombre", usuarioActualizado.Nombre);
            Assert.AreEqual("NuevoApellido", usuarioActualizado.Apellido);
            Assert.AreEqual("nuevo@test.com", usuarioActualizado.Email);
        }
        
        [TestMethod]
        public void EliminarUsuario_ConAdminLogueado_DebeEliminarUsuario()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var nuevoUsuario = _sistemaServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            _sistemaServicio.EliminarUsuario(nuevoUsuario.Id);
            
            
            var usuarios = _sistemaServicio.ObtenerTodosLosUsuarios();
            Assert.IsFalse(usuarios.Any(u => u.Id == nuevoUsuario.Id));
        }
        
        [TestMethod]
        public void CambiarContrasena_UsuarioCambiandoSuPropiaContrasena_DebeFuncionar()
        {
            
            _sistemaServicio.Login("user1@test.com", "User123@");
            
            
            _sistemaServicio.CambiarContrasena(_usuario1.Id, "NewPass123@");
            
            
            _sistemaServicio.Logout();
            var usuario = _sistemaServicio.Login("user1@test.com", "NewPass123@");
            Assert.IsNotNull(usuario);
        }
        
        #endregion
        
        #region Tests de Gestión de Proyectos
        
        [TestMethod]
        public void CrearProyecto_ConUsuarioLogueado_DebeCrearProyectoYNotificar()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var miembros = new List<Usuario> { _usuario1, _usuario2 };
            
            
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30), miembros);
            
            
            Assert.IsNotNull(proyecto);
            Assert.AreEqual("Proyecto Test", proyecto.Nombre);
            Assert.AreEqual(2, proyecto.Roles.Miembros.Count);
            
            // Verificar notificaciones
            var notificacionesUsuario1 = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            var notificacionesUsuario2 = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario2.Id);
            Assert.IsTrue(notificacionesUsuario1.Count > 0);
            Assert.IsTrue(notificacionesUsuario2.Count > 0);
        }
        
        [TestMethod]
        public void ActualizarProyecto_ConCambioDeFecha_DebeNotificar()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Original", "Desc Original",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
            
            
            _sistemaServicio.ActualizarProyecto(proyecto.IdProyecto, "Proyecto Actualizado",
                "Desc Actualizada", DateTime.Today.AddDays(1), DateTime.Today.AddDays(60));
            
            
            var proyectoActualizado = _sistemaServicio.ObtenerProyecto(proyecto.IdProyecto);
            Assert.AreEqual("Proyecto Actualizado", proyectoActualizado.Nombre);
            
            // Verificar notificación de cambio de fecha
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
            Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("fecha de finalización")));
        }
        
        [TestMethod]
        public void AgregarMiembrosProyecto_DebeNotificarANuevosMiembros()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            
            _sistemaServicio.AgregarMiembrosProyecto(proyecto.IdProyecto, new List<Usuario> { _usuario1 });
            
            
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("agregado al proyecto")));
        }
        
        #endregion
        
        #region Tests de Gestión de Recursos
        
        [TestMethod]
        public void CrearRecurso_ConAdminLogueado_DebeCrearRecurso()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            var recurso = _sistemaServicio.CrearRecurso("Recurso Test", "Descripción", TipoRecurso.SOFTWARE);
            
            
            Assert.IsNotNull(recurso);
            Assert.AreEqual("Recurso Test", recurso.Nombre);
            Assert.AreEqual(TipoRecurso.SOFTWARE, recurso.Tipo);
        }
        
        [TestMethod]
        public void ObtenerRecursosPorTipo_DebeRetornarRecursosDelTipo()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            _sistemaServicio.CrearRecurso("Recurso1", "Desc1", TipoRecurso.SOFTWARE);
            _sistemaServicio.CrearRecurso("Recurso2", "Desc2", TipoRecurso.HUMANO);
            _sistemaServicio.CrearRecurso("Recurso3", "Desc3", TipoRecurso.SOFTWARE);
            
            
            var recursosSoftware = _sistemaServicio.ObtenerRecursosPorTipo(TipoRecurso.SOFTWARE);
            
            
            Assert.AreEqual(2, recursosSoftware.Count);
            Assert.IsTrue(recursosSoftware.All(r => r.Tipo == TipoRecurso.SOFTWARE));
        }
        
        #endregion
        
        #region Tests de Gestión de Tareas
        
        [TestMethod]
        public void CrearTarea_ConPermisos_DebeCrearTarea()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea Test", "Descripción", 5);
            
            
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            Assert.AreEqual(1, tareas.Count);
            Assert.AreEqual("Tarea Test", tareas[0].Titulo);
        }
        
        [TestMethod]
        public void ActualizarTarea_TareaCritica_DebeNotificar()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
            
            
            tareas[0].Duracion = 10;
            _sistemaServicio.ActualizarTarea(proyecto.IdProyecto, tareas[0]);
            
            
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
            Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("tarea crítica")));
        }
        
        #endregion
        
        #region Tests de Ruta Crítica
        
        [TestMethod]
        public void CalcularRutaCritica_ConTareasEnSecuencia_DebeRetornarRutaCorrecta()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
            
            
            var rutaCritica = _sistemaServicio.CalcularRutaCritica(proyecto.IdProyecto);
            
            
            Assert.AreEqual(2, rutaCritica.Count);
        }
        
        [TestMethod]
        public void CalcularHolguraTarea_TareaNoEnRutaCritica_DebeRetornarHolguraMayorACero()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea3", "Desc3", 2); // Tarea paralela
            
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
            
            
            var holgura = _sistemaServicio.CalcularHolguraTarea(proyecto.IdProyecto, tareas[2]);
            
            
            Assert.IsTrue(holgura > 0);
        }
        
        #endregion
        
        #region Tests de Notificaciones
        
        [TestMethod]
        public void CrearNotificacionPersonalizada_DebeCrearNotificacion()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            
            
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación de prueba");
            
            
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.IsTrue(notificaciones.Any(n => n.Mensaje == "Notificación de prueba"));
        }
        
        [TestMethod]
        public void NotificarRetrasoTarea_DebeCrearNotificacionCorrectamente()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            
            
            _sistemaServicio.NotificarRetrasoTarea(proyecto.IdProyecto, tareas[0], 3);
            
            
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
            Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("retraso de 3 días")));
        }
        
        [TestMethod]
        public void ObtenerCantidadNotificacionesNoLeidas_DebeRetornarCantidadCorrecta()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 3");
            
            
            var cantidad = _sistemaServicio.ObtenerCantidadNotificacionesNoLeidas(_usuario1.Id);
            
            
            Assert.AreEqual(3, cantidad);
        }
        
        [TestMethod]
        public void MarcarTodasNotificacionesComoLeidas_DebeMarcarTodasLasNotificaciones()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
            
            
            _sistemaServicio.MarcarTodasNotificacionesComoLeidas(_usuario1.Id);
            
            
            var noLeidas = _sistemaServicio.ObtenerNotificacionesNoLeidas(_usuario1.Id);
            Assert.AreEqual(0, noLeidas.Count);
        }
        
        [TestMethod]
        public void EliminarTodasLasNotificaciones_DebeEliminarTodas()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
            _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
            
            
            _sistemaServicio.EliminarTodasLasNotificaciones(_usuario1.Id);
            
            
            var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.AreEqual(0, notificaciones.Count);
        }
        
        #endregion
        
        #region Tests de Consultas y Reportes
        
        [TestMethod]
        public void ObtenerEstadisticasProyecto_ConProyectoValido_DebeRetornarEstadisticasCompletas()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            _sistemaServicio.MarcarTareaCompletada(proyecto.IdProyecto, tareas[0], DateTime.Now);
            
            
            var estadisticas = _sistemaServicio.ObtenerEstadisticasProyecto(proyecto.IdProyecto);
            
            
            Assert.IsNotNull(estadisticas);
            Assert.AreEqual(proyecto.IdProyecto, estadisticas.ProyectoId);
            Assert.AreEqual("Proyecto Test", estadisticas.NombreProyecto);
            Assert.AreEqual(2, estadisticas.TotalTareas);
            Assert.AreEqual(1, estadisticas.TareasCompletadas);
            Assert.AreEqual(1, estadisticas.TareasPendientes);
            Assert.AreEqual(1, estadisticas.CantidadMiembros);
        }
        
        [TestMethod]
        public void GenerarReporteProyecto_DebeGenerarReporteCompleto()
        {
            
            _sistemaServicio.Login("admin@test.com", "Admin123@");
            var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            
            var reporte = _sistemaServicio.GenerarReporteProyecto(proyecto.IdProyecto);
            
            
            Assert.IsNotNull(reporte);
            Assert.IsNotNull(reporte.Proyecto);
            Assert.IsNotNull(reporte.Estadisticas);
            Assert.IsNotNull(reporte.RutaCritica);
            Assert.IsNotNull(reporte.TareasConHolgura);
            Assert.AreEqual("Admin Test (admin@test.com)", reporte.GeneradoPor);
        }
        
        #endregion
    }
}