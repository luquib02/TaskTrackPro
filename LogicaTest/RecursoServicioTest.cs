using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dominio;
using Repositorio;
using Logica;

namespace LogicaTest
{
    [TestClass]
    public class RecursoServicioTest
    {
        private RecursoServicio _recursoServicio;
        private RecursoMemoria _recursoRepo;
        private UsuarioServicio _usuarioServicio;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        
        private Usuario _adminUser;
        private Usuario _normalUser;
        
        [TestInitialize]
        public void Setup()
        {
            _recursoRepo = new RecursoMemoria();
            _usuarioRepo = new UsuarioMemoria(true);
            _notificacionRepo = new NotificacionMemoria();
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio);
            
            // Crear usuarios de prueba
            _adminUser = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(2000, 1, 1), "Admin123@");
            _normalUser = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_adminUser);
            _usuarioRepo.Agregar(_normalUser);
        }
        
        [TestMethod]
        public void CrearRecurso_ConAdminLogueado_DebeCrearRecurso()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            string nombre = "Servidor AWS";
            string descripcion = "Servidor de producción";
            TipoRecurso tipo = TipoRecurso.INFRAESTRUCTURA;
            
            // Act
            var recurso = _recursoServicio.CrearRecurso(nombre, descripcion, tipo);
            
            // Assert
            Assert.IsNotNull(recurso);
            Assert.AreEqual(nombre, recurso.Nombre);
            Assert.AreEqual(descripcion, recurso.Descripcion);
            Assert.AreEqual(tipo, recurso.Tipo);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearRecurso_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            // Act
            _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        public void ActualizarRecurso_ConAdminLogueado_DebeActualizarRecurso()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Recurso Original", "Desc Original", TipoRecurso.HUMANO);
            
            string nuevoNombre = "Recurso Actualizado";
            string nuevaDescripcion = "Nueva descripción";
            TipoRecurso nuevoTipo = TipoRecurso.SOFTWARE;
            
            // Act
            _recursoServicio.ActualizarRecurso(recurso.IdRecurso, nuevoNombre, nuevaDescripcion, nuevoTipo);
            
            // Assert
            var recursoActualizado = _recursoRepo.ObtenerPorId(recurso.IdRecurso);
            Assert.AreEqual(nuevoNombre, recursoActualizado.Nombre);
            Assert.AreEqual(nuevaDescripcion, recursoActualizado.Descripcion);
            Assert.AreEqual(nuevoTipo, recursoActualizado.Tipo);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _recursoServicio.ActualizarRecurso(recurso.IdRecurso, "Nuevo", "Nueva desc", TipoRecurso.SOFTWARE);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarRecurso_RecursoNoExiste_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            // Act
            _recursoServicio.ActualizarRecurso(999, "Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        public void EliminarRecurso_ConAdminLogueado_DebeEliminarRecurso()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            // Act
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
            
            // Assert
            Assert.IsNull(_recursoRepo.ObtenerPorId(recurso.IdRecurso));
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EliminarRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
        }
        
        [TestMethod]
        public void ObtenerRecurso_ConUsuarioLogueado_DebeRetornarRecurso()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            // Act
            var recursoObtenido = _recursoServicio.ObtenerRecurso(recurso.IdRecurso);
            
            // Assert
            Assert.IsNotNull(recursoObtenido);
            Assert.AreEqual(recurso.IdRecurso, recursoObtenido.IdRecurso);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerRecurso_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            _usuarioServicio.Logout();
            
            // Act
            _recursoServicio.ObtenerRecurso(recurso.IdRecurso);
        }
        
        [TestMethod]
        public void ObtenerTodosLosRecursos_ConUsuarioLogueado_DebeRetornarRecursos()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Recurso 1", "Desc 1", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 2", "Desc 2", TipoRecurso.SOFTWARE);
            _recursoServicio.CrearRecurso("Recurso 3", "Desc 3", TipoRecurso.INFRAESTRUCTURA);
            
            // Act
            var recursos = _recursoServicio.ObtenerTodosLosRecursos();
            
            // Assert
            Assert.AreEqual(3, recursos.Count);
        }
        
        [TestMethod]
        public void ObtenerRecursosPorTipo_ConUsuarioLogueado_DebeRetornarRecursosFiltrados()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Recurso 1", "Desc 1", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 2", "Desc 2", TipoRecurso.SOFTWARE);
            _recursoServicio.CrearRecurso("Recurso 3", "Desc 3", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 4", "Desc 4", TipoRecurso.INFRAESTRUCTURA);
            
            // Act
            var recursosHumanos = _recursoServicio.ObtenerRecursosPorTipo(TipoRecurso.HUMANO);
            
            // Assert
            Assert.AreEqual(2, recursosHumanos.Count);
            Assert.IsTrue(recursosHumanos.All(r => r.Tipo == TipoRecurso.HUMANO));
        }
        
        [TestMethod]
        public void BuscarRecursosPorNombre_ConUsuarioLogueado_DebeRetornarRecursosFiltrados()
        {
            // Arrange
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Servidor AWS", "Desc 1", TipoRecurso.INFRAESTRUCTURA);
            _recursoServicio.CrearRecurso("Servidor Azure", "Desc 2", TipoRecurso.INFRAESTRUCTURA);
            _recursoServicio.CrearRecurso("Desarrollador Senior", "Desc 3", TipoRecurso.HUMANO);
            
            // Act
            var servidores = _recursoServicio.BuscarRecursosPorNombre("Servidor");
            
            // Assert
            Assert.AreEqual(2, servidores.Count);
            Assert.IsTrue(servidores.All(r => r.Nombre.Contains("Servidor")));
        }
    }
}