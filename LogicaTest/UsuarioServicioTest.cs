using Microsoft.VisualStudio.TestTools.UnitTesting;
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
            _usuarioRepo = new UsuarioMemoria(true); // modo test para no crear admin por defecto
            _notificacionRepo = new NotificacionMemoria();
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            
            // Crear un usuario admin para pruebas
            var admin = new Usuario(1, true, "Admin", "Test", "admin@test.com", 
                new DateTime(2000, 1, 1), "Admin123@");
            _usuarioRepo.Agregar(admin);
        }
        
        [TestMethod]
        public void Login_ConCredencialesCorrectas_DebeLoguearUsuario()
        {
            // Arrange
            string email = "admin@test.com";
            string contrasena = "Admin123@";
            
            // Act
            var usuario = _usuarioServicio.Login(email, contrasena);
            
            // Assert
            Assert.IsNotNull(usuario);
            Assert.AreEqual(email, usuario.Email);
            Assert.IsNotNull(_usuarioServicio.UsuarioLogueado);
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Login_ConEmailVacio_DebeArrojarExcepcion()
        {
            // Act
            _usuarioServicio.Login("", "password");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Login_ConContrasenaVacia_DebeArrojarExcepcion()
        {
            // Act
            _usuarioServicio.Login("admin@test.com", "");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Login_ConEmailInexistente_DebeArrojarExcepcion()
        {
            // Act
            _usuarioServicio.Login("noexiste@test.com", "password");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Login_ConContrasenaIncorrecta_DebeArrojarExcepcion()
        {
            // Act
            _usuarioServicio.Login("admin@test.com", "incorrecta");
        }
        
        [TestMethod]
        public void Logout_DebeEstablecerUsuarioLogueadoEnNull()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            // Act
            _usuarioServicio.Logout();
            
            // Assert
            Assert.IsNull(_usuarioServicio.UsuarioLogueado);
        }
        
        [TestMethod]
        public void CrearUsuario_ConUsuarioAdminLogueado_DebeCrearUsuario()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            // Act
            var nuevoUsuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Assert
            Assert.IsNotNull(nuevoUsuario);
            Assert.AreEqual("test@test.com", nuevoUsuario.Email);
            Assert.IsFalse(nuevoUsuario.Admin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearUsuario_ConUsuarioNoAdmin_DebeArrojarExcepcion()
        {
            // Arrange
            var usuarioNoAdmin = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuarioNoAdmin);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearUsuario_ConEmailExistente_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            // Act
            _usuarioServicio.CrearUsuario("Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Test123@");
        }
        
        [TestMethod]
        public void ActualizarUsuario_ConUsuarioAdminLogueado_DebeActualizarUsuario()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Act
            _usuarioServicio.ActualizarUsuario(usuario.Id, "NuevoNombre", "NuevoApellido", "nuevo@test.com");
            
            // Assert
            var usuarioActualizado = _usuarioRepo.ObtenerPorId(usuario.Id);
            Assert.AreEqual("NuevoNombre", usuarioActualizado.Nombre);
            Assert.AreEqual("NuevoApellido", usuarioActualizado.Apellido);
            Assert.AreEqual("nuevo@test.com", usuarioActualizado.Email);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EliminarUsuario_EliminarUsuarioLogueado_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var adminLogueado = _usuarioServicio.UsuarioLogueado;
            
            // Act
            _usuarioServicio.EliminarUsuario(adminLogueado.Id);
        }
        
        [TestMethod]
        public void EliminarUsuario_ConUsuarioAdminLogueado_DebeEliminarUsuario()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Act
            _usuarioServicio.EliminarUsuario(usuario.Id);
            
            // Assert
            Assert.IsNull(_usuarioRepo.ObtenerPorId(usuario.Id));
        }
        
        [TestMethod]
        public void CambiarContrasena_UsuarioCambiaSuPropiaContrasena_DebeCambiarContrasena()
        {
            // Arrange
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _usuarioServicio.CambiarContrasena(usuario.Id, "NewPass123@");
            
            // Assert
            _usuarioServicio.Logout();
            var result = _usuarioServicio.Login("user@test.com", "NewPass123@");
            Assert.IsNotNull(result);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CambiarContrasena_UsuarioNoPuedeCambiarContrasenaDeOtro_DebeArrojarExcepcion()
        {
            // Arrange
            var usuario1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            var usuario2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario1);
            _usuarioRepo.Agregar(usuario2);
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            // Act
            _usuarioServicio.CambiarContrasena(usuario2.Id, "NewPass123@");
        }
        
        [TestMethod]
        public void ModificarPermisoAdmin_ConUsuarioAdminLogueado_DebeModificarPermiso()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Act
            _usuarioServicio.ModificarPermisoAdmin(usuario.Id, true);
            
            // Assert
            var usuarioActualizado = _usuarioRepo.ObtenerPorId(usuario.Id);
            Assert.IsTrue(usuarioActualizado.Admin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ModificarPermisoAdmin_AdminQuitaSusPropiosPermisos_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var adminLogueado = _usuarioServicio.UsuarioLogueado;
            
            // Act
            _usuarioServicio.ModificarPermisoAdmin(adminLogueado.Id, false);
        }
        
        [TestMethod]
        public void ObtenerTodosLosUsuarios_ConUsuarioAdminLogueado_DebeRetornarUsuarios()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _usuarioServicio.CrearUsuario("Test1", "User", "test1@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            _usuarioServicio.CrearUsuario("Test2", "User", "test2@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Act
            var usuarios = _usuarioServicio.ObtenerTodosLosUsuarios();
            
            // Assert
            Assert.AreEqual(3, usuarios.Count); // Admin + 2 usuarios creados
        }
        
        [TestMethod]
        public void ObtenerUsuarioPorId_UsuarioVeSuPropiaInfo_DebeRetornarUsuario()
        {
            // Arrange
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            var result = _usuarioServicio.ObtenerUsuarioPorId(usuario.Id);
            
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(usuario.Id, result.Id);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerUsuarioPorId_UsuarioIntentaVerOtroUsuario_DebeArrojarExcepcion()
        {
            // Arrange
            var usuario1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            var usuario2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario1);
            _usuarioRepo.Agregar(usuario2);
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            // Act
            _usuarioServicio.ObtenerUsuarioPorId(usuario2.Id);
        }
        
        [TestMethod]
        public void BuscarUsuariosPorNombre_ConUsuarioAdminLogueado_DebeRetornarUsuarios()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _usuarioServicio.CrearUsuario("Juan", "Perez", "juan@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            _usuarioServicio.CrearUsuario("Juan", "Garcia", "juan2@test.com",
                new DateTime(1990, 1, 1), "Test123@");
            
            // Act
            var usuarios = _usuarioServicio.BuscarUsuariosPorNombre("Juan");
            
            // Assert
            Assert.AreEqual(2, usuarios.Count);
        }
        
        [TestMethod]
        public void MarcarNotificacionComoLeida_ConNotificacionDelUsuario_DebeMarcarComoLeida()
        {
            // Arrange
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            var notificacion = new Notificacion("Test", DateTime.Now);
            _notificacionRepo.Agregar(notificacion, usuario.Id);
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _usuarioServicio.MarcarNotificacionComoLeida(notificacion.idNotificacion);
            
            // Assert
            var notificacionActualizada = _notificacionRepo.ObtenerPorId(notificacion.idNotificacion);
            Assert.IsTrue(notificacionActualizada.Estado);
        }
        [TestMethod]
        public void GenerarContrasenaAleatoria_DebeGenerarContrasenaValida()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
    
            // Act
            var contrasena = _usuarioServicio.GenerarContrasenaAleatoria();
    
            // Assert
            Assert.IsNotNull(contrasena);
            Assert.IsTrue(contrasena.Length >= 8);
            // Verificar que cumple con el patrón de validación
            string patronContrasena = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!.,%*?&])[A-Za-z\d@$!.,%*?&]{8,}$";
            Assert.IsTrue(Regex.IsMatch(contrasena, patronContrasena));
        }

        [TestMethod]
        public void ReiniciarContrasena_ConUsuarioAdminLogueado_DebeReiniciarContrasena()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var usuario = _usuarioServicio.CrearUsuario("Test", "User", "test@test.com",
                new DateTime(1990, 1, 1), "Test123@");
    
            // Act
            var nuevaContrasena = _usuarioServicio.ReiniciarContrasena(usuario.Id);
    
            // Assert
            Assert.IsNotNull(nuevaContrasena);
            _usuarioServicio.Logout();
            var result = _usuarioServicio.Login("test@test.com", nuevaContrasena);
            Assert.IsNotNull(result);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ReiniciarContrasena_UsuarioNoAdmin_DebeArrojarExcepcion()
        {
            // Arrange
            var usuario = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(usuario);
            _usuarioServicio.Login("user@test.com", "User123@");
    
            // Act
            _usuarioServicio.ReiniciarContrasena(usuario.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ReiniciarContrasena_UsuarioInexistente_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
    
            // Act
            _usuarioServicio.ReiniciarContrasena(999);
        }
    }
}
