using Dominio;
using Repositorio;
using Logica;
using System.Text.RegularExpressions;

namespace LogicaTest
{
    [TestClass]
    public class UsuarioServicioTest
    {
        private UsuarioServicio _usuarioServicio;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        
        [TestInitialize]
        public void Setup()
        {
            _usuarioRepo = new UsuarioMemoria(true); 
            _notificacionRepo = new NotificacionMemoria();
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            
            var admin = new Usuario(1, true, "Admin", "Test", "admin@test.com", 
                new DateTime(2000, 1, 1), "Admin123@");
            _usuarioRepo.Agregar(admin);
        }
        
        [TestMethod]
        public void Login_ConCredencialesCorrectas_DebeLoguearUsuario()
        {
            
            string email = "admin@test.com";
            string contrasena = "Admin123@";
            
            
            var usuario = _usuarioServicio.Login(email, contrasena);
            
            
            Assert.IsNotNull(usuario);
            Assert.AreEqual(email, usuario.Email);
            Assert.IsNotNull(_usuarioServicio.UsuarioLogueado);
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Login_ConEmailVacio_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("", "password");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Login_ConContrasenaVacia_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Login_ConEmailInexistente_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("noexiste@test.com", "password");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Login_ConContrasenaIncorrecta_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "incorrecta");
        }
        
        [TestMethod]
        public void Logout_DebeEstablecerUsuarioLogueadoEnNull()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            
            _usuarioServicio.Logout();
            
            
            Assert.IsNull(_usuarioServicio.UsuarioLogueado);
        }
        
        [TestMethod]
        public void CrearUsuario_ConUsuarioAdminLogueado_DebeCrearUsuario()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            
            var nuevoUsuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            Assert.IsNotNull(nuevoUsuario);
            Assert.AreEqual("test@test.com", nuevoUsuario.Email);
            Assert.IsFalse(nuevoUsuario.Admin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearUsuario_ConUsuarioNoAdmin_DebeArrojarExcepcion()
        {
            
            var usuarioNoAdmin = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuarioNoAdmin);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearUsuario_ConEmailExistente_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            
            _usuarioServicio.CrearUsuario("Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Test123@");
        }
        
        [TestMethod]
        public void ActualizarUsuario_ConUsuarioAdminLogueado_DebeActualizarUsuario()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            _usuarioServicio.ActualizarUsuario(usuario.Id, "NuevoNombre", "NuevoApellido", "nuevo@test.com");
            
            
            var usuarioActualizado = _usuarioRepo.ObtenerPorId(usuario.Id);
            Assert.AreEqual("NuevoNombre", usuarioActualizado.Nombre);
            Assert.AreEqual("NuevoApellido", usuarioActualizado.Apellido);
            Assert.AreEqual("nuevo@test.com", usuarioActualizado.Email);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EliminarUsuario_EliminarUsuarioLogueado_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var adminLogueado = _usuarioServicio.UsuarioLogueado;
            
            
            _usuarioServicio.EliminarUsuario(adminLogueado.Id);
        }
        
        [TestMethod]
        public void EliminarUsuario_ConUsuarioAdminLogueado_DebeEliminarUsuario()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            _usuarioServicio.EliminarUsuario(usuario.Id);
            
            
            Assert.IsNull(_usuarioRepo.ObtenerPorId(usuario.Id));
        }
        
        [TestMethod]
        public void CambiarContrasena_UsuarioCambiaSuPropiaContrasena_DebeCambiarContrasena()
        {
            
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _usuarioServicio.CambiarContrasena(usuario.Id, "NewPass123@");
            
            
            _usuarioServicio.Logout();
            var result = _usuarioServicio.Login("user@test.com", "NewPass123@");
            Assert.IsNotNull(result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CambiarContrasena_UsuarioNoPuedeCambiarContrasenaDeOtro_DebeArrojarExcepcion()
        {
            
            var usuario1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            var usuario2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario1);
            _usuarioRepo.Agregar(usuario2);
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            
            _usuarioServicio.CambiarContrasena(usuario2.Id, "NewPass123@");
        }
        
        [TestMethod]
        public void ModificarPermisoAdmin_ConUsuarioAdminLogueado_DebeModificarPermiso()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            _usuarioServicio.ModificarPermisoAdmin(usuario.Id, true);
            
            
            var usuarioActualizado = _usuarioRepo.ObtenerPorId(usuario.Id);
            Assert.IsTrue(usuarioActualizado.Admin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ModificarPermisoAdmin_AdminQuitaSusPropiosPermisos_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var adminLogueado = _usuarioServicio.UsuarioLogueado;
            
            
            _usuarioServicio.ModificarPermisoAdmin(adminLogueado.Id, false);
        }
        
        [TestMethod]
        public void ObtenerTodosLosUsuarios_ConUsuarioAdminLogueado_DebeRetornarUsuarios()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _usuarioServicio.CrearUsuario("Test1", "User", "test1@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            _usuarioServicio.CrearUsuario("Test2", "User", "test2@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            var usuarios = _usuarioServicio.ObtenerTodosLosUsuarios();
            
            
            Assert.AreEqual(3, usuarios.Count); // Admin + 2 usuarios creados
        }
        
        [TestMethod]
        public void ObtenerUsuarioPorId_UsuarioVeSuPropiaInfo_DebeRetornarUsuario()
        {
            
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            var result = _usuarioServicio.ObtenerUsuarioPorId(usuario.Id);
            
            
            Assert.IsNotNull(result);
            Assert.AreEqual(usuario.Id, result.Id);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerUsuarioPorId_UsuarioIntentaVerOtroUsuario_DebeArrojarExcepcion()
        {
            
            var usuario1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            var usuario2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario1);
            _usuarioRepo.Agregar(usuario2);
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            
            _usuarioServicio.ObtenerUsuarioPorId(usuario2.Id);
        }
        
        [TestMethod]
        public void BuscarUsuariosPorNombre_ConUsuarioAdminLogueado_DebeRetornarUsuarios()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _usuarioServicio.CrearUsuario("Juan", "Perez", "juan@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            _usuarioServicio.CrearUsuario("Juan", "Garcia", "juan2@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            
            var usuarios = _usuarioServicio.BuscarUsuariosPorNombre("Juan");
            
            
            Assert.AreEqual(2, usuarios.Count);
        }
        
        [TestMethod]
        public void MarcarNotificacionComoLeida_ConNotificacionDelUsuario_DebeMarcarComoLeida()
        {
            
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            var notificacion = new Notificacion("Test", DateTime.Now);
            _notificacionRepo.Agregar(notificacion, usuario.Id);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _usuarioServicio.MarcarNotificacionComoLeida(notificacion.idNotificacion);
            
            
            var notificacionActualizada = _notificacionRepo.ObtenerPorId(notificacion.idNotificacion);
            Assert.IsTrue(notificacionActualizada.Estado);
        }
        [TestMethod]
        public void GenerarContrasenaAleatoria_DebeGenerarContrasenaValida()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var contrasena = _usuarioServicio.GenerarContrasenaAleatoria();
            
            Assert.IsNotNull(contrasena);
            Assert.IsTrue(contrasena.Length >= 8);
            string patronContrasena = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!.,%*?&])[A-Za-z\d@$!.,%*?&]{8,}$";
            Assert.IsTrue(Regex.IsMatch(contrasena, patronContrasena));
        }

        [TestMethod]
        public void ReiniciarContrasena_ConUsuarioAdminLogueado_DebeReiniciarContrasena()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
    
            
            var nuevaContrasena = _usuarioServicio.ReiniciarContrasena(usuario.Id);
    
            
            Assert.IsNotNull(nuevaContrasena);
            _usuarioServicio.Logout();
            var result = _usuarioServicio.Login("test@test.com", nuevaContrasena);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ReiniciarContrasena_UsuarioNoAdmin_DebeArrojarExcepcion()
        {
            
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
    
            
            _usuarioServicio.ReiniciarContrasena(usuario.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ReiniciarContrasena_UsuarioInexistente_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
    
            
            _usuarioServicio.ReiniciarContrasena(999);
        }
        [TestMethod]
        public void ActualizarPerfilPropio_ConUsuarioLogueado_DebeActualizarPerfil()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
        
            _usuarioServicio.ActualizarPerfilPropio("NuevoNombre", "NuevoApellido", "admin@test.com");
            
            var usuario = _usuarioServicio.ObtenerPerfilPropio();
            Assert.AreEqual("NuevoNombre", usuario.Nombre);
            Assert.AreEqual("NuevoApellido", usuario.Apellido);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarPerfilPropio_EmailYaExistente_DebeArrojarExcepcion()
        {
            var user = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com", 
                new DateTime(1990, 1, 1), "Test123@");
        
            _usuarioServicio.Logout();
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            _usuarioServicio.ActualizarPerfilPropio("Admin", "Test", "test@test.com");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerPerfilPropio_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            _usuarioServicio.Logout();
        
            _usuarioServicio.ObtenerPerfilPropio();
        }
    }
}
