using Dominio;
using Repositorio;

namespace Logica.Test
{
    [TestClass]
    public class NotificacionServicioTest
    {
        private NotificacionServicio _notificacionServicio;
        private NotificacionMemoria _notificacionRepo;
        private UsuarioMemoria _usuarioRepo;
        private UsuarioServicio _usuarioServicio;
        
        private Usuario _admin;
        private Usuario _usuario1;
        private Usuario _usuario2;
        private Proyecto _proyecto;
        
        [TestInitialize]
        public void Setup()
        {
            _notificacionRepo = new NotificacionMemoria();
            _usuarioRepo = new UsuarioMemoria(true);
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
            
            _admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Admin123@");
            _usuario1 = new Usuario(2, false, "Usuario1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuario2 = new Usuario(3, false, "Usuario2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_admin);
            _usuarioRepo.Agregar(_usuario1);
            _usuarioRepo.Agregar(_usuario2);
            
            _proyecto = new Proyecto();
            _proyecto.ModificarNombre("Proyecto Test");
            _proyecto.ModificarDescripcion("Descripción de prueba");
            _proyecto.ModificarFechaInicio(DateTime.Today);
            _proyecto.ModificarFechaFin(DateTime.Today.AddDays(30));
            
            var roles = new Roles(_admin);
            roles.AgregarMiembro(new List<Usuario> { _usuario1, _usuario2 });
            _proyecto.Roles = roles;
        }
        
        [TestMethod]
        public void NotificarCambioTareaCritica_ConDatosValidos_DebeCrearNotificaciones()
        {
            var tarea = new Tarea
            {
                Titulo = "Tarea Crítica",
                Descripcion = "Descripción",
                Duracion = 5
            };
            string tipoModificacion = "modificada";
            
            _notificacionServicio.NotificarCambioTareaCritica(_proyecto, tarea, tipoModificacion);
            
            var notificacionesAdmin = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            var notificacionesUsuario1 = _notificacionRepo.ObtenerPorUsuario(_usuario1.Id);
            var notificacionesUsuario2 = _notificacionRepo.ObtenerPorUsuario(_usuario2.Id);
            
            Assert.AreEqual(1, notificacionesAdmin.Count);
            Assert.AreEqual(1, notificacionesUsuario1.Count);
            Assert.AreEqual(1, notificacionesUsuario2.Count);
            
            var mensaje = notificacionesAdmin[0].Mensaje;
            Assert.IsTrue(mensaje.Contains("Tarea Crítica"));
            Assert.IsTrue(mensaje.Contains("Proyecto Test"));
            Assert.IsTrue(mensaje.Contains("modificada"));
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void NotificarCambioTareaCritica_ConProyectoNulo_DebeArrojarExcepcion()
        {
            var tarea = new Tarea { Titulo = "Tarea" };
            _notificacionServicio.NotificarCambioTareaCritica(null, tarea, "modificada");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void NotificarCambioTareaCritica_ConTareaNula_DebeArrojarExcepcion()
        {
            _notificacionServicio.NotificarCambioTareaCritica(_proyecto, null, "modificada");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotificarCambioTareaCritica_ConTipoModificacionVacio_DebeArrojarExcepcion()
        {
            var tarea = new Tarea { Titulo = "Tarea" };
            _notificacionServicio.NotificarCambioTareaCritica(_proyecto, tarea, "");
        }
        
        [TestMethod]
        public void NotificarRetrasoTarea_ConDatosValidos_DebeCrearNotificaciones()
        {
            var tarea = new Tarea
            {
                Titulo = "Tarea Retrasada",
                Descripcion = "Descripción",
                Duracion = 5
            };
            int diasRetraso = 3;
            
            _notificacionServicio.NotificarRetrasoTarea(_proyecto, tarea, diasRetraso);
            
            var notificacionesAdmin = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.AreEqual(1, notificacionesAdmin.Count);
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("retraso de 3 días"));
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotificarRetrasoTarea_ConDiasRetrasoInvalido_DebeArrojarExcepcion()
        {
            var tarea = new Tarea { Titulo = "Tarea" };
            
            _notificacionServicio.NotificarRetrasoTarea(_proyecto, tarea, 0);
        }
        
        [TestMethod]
        public void NotificarCambioFechaProyecto_ConRetraso_DebeNotificarCorrectamente()
        {
           
            var fechaAnterior = DateTime.Today.AddDays(30);
            var nuevaFecha = DateTime.Today.AddDays(35);
            _notificacionServicio.NotificarCambioFechaProyecto(_proyecto, nuevaFecha, fechaAnterior);
            var notificacionesAdmin = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.AreEqual(1, notificacionesAdmin.Count);
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("retrasada"));
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("5 días"));
        }
        
        [TestMethod]
        public void NotificarCambioFechaProyecto_ConAdelanto_DebeNotificarCorrectamente()
        {
            var fechaAnterior = DateTime.Today.AddDays(30);
            var nuevaFecha = DateTime.Today.AddDays(25);
            _notificacionServicio.NotificarCambioFechaProyecto(_proyecto, nuevaFecha, fechaAnterior);
            var notificacionesAdmin = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.AreEqual(1, notificacionesAdmin.Count);
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("adelantada"));
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("5 días"));
        }
        
        [TestMethod]
        public void NotificarNuevoMiembroProyecto_ConDatosValidos_DebeCrearNotificaciones()
        {
            var nuevoMiembro = new Usuario(4, false, "Nuevo", "Miembro", "nuevo@test.com",
                new DateTime(1990, 1, 1), "Nuevo123@");
            _notificacionServicio.NotificarNuevoMiembroProyecto(_proyecto, nuevoMiembro);
            var notificacionesAdmin = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.AreEqual(1, notificacionesAdmin.Count);
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("Nuevo Miembro"));
            Assert.IsTrue(notificacionesAdmin[0].Mensaje.Contains("ha sido agregado"));
        }
        
        [TestMethod]
        public void NotificarPersonalizada_ConDatosValidos_DebeCrearNotificacion()
        {
            string mensaje = "Notificación personalizada de prueba";
            _notificacionServicio.NotificarPersonalizada(_usuario1, mensaje);
            var notificaciones = _notificacionRepo.ObtenerPorUsuario(_usuario1.Id);
            Assert.AreEqual(1, notificaciones.Count);
            Assert.AreEqual(mensaje, notificaciones[0].Mensaje);
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NotificarPersonalizada_ConMensajeVacio_DebeArrojarExcepcion()
        {
            _notificacionServicio.NotificarPersonalizada(_usuario1, "");
        }
        
        [TestMethod]
        public void ObtenerNotificacionesUsuario_ConUsuarioLogueado_DebeRetornarNotificaciones()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 1");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 2");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.AreEqual(2, notificaciones.Count);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerNotificacionesUsuario_SinPermisos_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.ObtenerNotificacionesUsuario(_usuario2.Id);
        }
        
        [TestMethod]
        public void ObtenerNotificacionesUsuario_ConAdmin_DebePermitirVerCualquiera()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _notificacionServicio.NotificarPersonalizada(_usuario2, "Notificación para usuario 2");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario2.Id);
            Assert.AreEqual(1, notificaciones.Count);
        }
        
        [TestMethod]
        public void ObtenerNotificacionesNoLeidas_DebeRetornarSoloNoLeidas()
        {
            
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 1");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 2");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            _notificacionServicio.MarcarNotificacionComoLeida(notificaciones[0].idNotificacion);
            var noLeidas = _notificacionServicio.ObtenerNotificacionesNoLeidas(_usuario1.Id);
            Assert.AreEqual(1, noLeidas.Count);
        }
        
        [TestMethod]
        public void ObtenerCantidadNotificacionesNoLeidas_DebeRetornarCantidadCorrecta()
        {
            
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 1");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 2");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 3");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            _notificacionServicio.MarcarNotificacionComoLeida(notificaciones[0].idNotificacion);
            var cantidad = _notificacionServicio.ObtenerCantidadNotificacionesNoLeidas(_usuario1.Id);
            Assert.AreEqual(2, cantidad);
        }
        
        [TestMethod]
        public void MarcarNotificacionComoLeida_ConPermisos_DebeActualizarEstado()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            _notificacionServicio.MarcarNotificacionComoLeida(notificaciones[0].idNotificacion);
            var notificacionActualizada = _notificacionRepo.ObtenerPorId(notificaciones[0].idNotificacion);
            Assert.IsTrue(notificacionActualizada.Estado);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MarcarNotificacionComoLeida_SinPermisos_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario2, "Notificación");
            var notificaciones = _notificacionRepo.ObtenerPorUsuario(_usuario2.Id);
            _notificacionServicio.MarcarNotificacionComoLeida(notificaciones[0].idNotificacion);
        }
        
        [TestMethod]
        public void MarcarTodasComoLeidas_ConPermisos_DebeMarcarTodas()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 1");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 2");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 3");
            _notificacionServicio.MarcarTodasComoLeidas(_usuario1.Id);
            var noLeidas = _notificacionServicio.ObtenerNotificacionesNoLeidas(_usuario1.Id);
            Assert.AreEqual(0, noLeidas.Count);
        }
        
        [TestMethod]
        public void EliminarNotificacion_ConPermisos_DebeEliminar()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación");
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            _notificacionServicio.EliminarNotificacion(notificaciones[0].idNotificacion);
            var notificacionesActualizadas = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.AreEqual(0, notificacionesActualizadas.Count);
        }
        
        [TestMethod]
        public void EliminarTodasLasNotificaciones_ConPermisos_DebeEliminarTodas()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 1");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 2");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación 3");
            _notificacionServicio.EliminarTodasLasNotificaciones(_usuario1.Id);
            var notificaciones = _notificacionServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
            Assert.AreEqual(0, notificaciones.Count);
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ValidarUsuarioLogueado_SinUsuario_DebeArrojarExcepcion()
        {
            // Asegurarse que no hay usuario logueado
            _usuarioServicio.Logout();
        
            // Intentar obtener notificaciones sin estar logueado
            _notificacionServicio.ObtenerNotificacionesUsuario(1);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EliminarNotificacion_NotificacionNoExiste_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
        
            // Intentar eliminar notificación inexistente
            _notificacionServicio.EliminarNotificacion(999);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MarcarNotificacionComoLeida_NotificacionNoExiste_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
        
            // Intentar marcar como leída notificación inexistente
            _notificacionServicio.MarcarNotificacionComoLeida(999);
        }

        [TestMethod]
        public void EliminarNotificacion_UsuarioAdminEliminarDeOtroUsuario_DebeEliminar()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _notificacionServicio.NotificarPersonalizada(_usuario1, "Notificación prueba");
        
            var notificaciones = _notificacionRepo.ObtenerPorUsuario(_usuario1.Id);
            _notificacionServicio.EliminarNotificacion(notificaciones[0].idNotificacion);
        
            var notificacionesActualizadas = _notificacionRepo.ObtenerPorUsuario(_usuario1.Id);
            Assert.AreEqual(0, notificacionesActualizadas.Count);
        }
    }
}