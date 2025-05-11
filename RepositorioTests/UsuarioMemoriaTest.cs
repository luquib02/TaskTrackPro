using Dominio;

namespace Repositorio.Test
{
    [TestClass]
    public class UsuarioMemoriaTest
    {
        private UsuarioMemoria _repositorio;

        [TestInitialize]
        public void Inicializar()
        {
            _repositorio = new UsuarioMemoria(esModoTest: true);
        }

        [TestMethod]
        public void Agregar_CreaNuevoUsuario_RetornaUsuarioConId()
        {
          
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", new DateTime(1990, 1, 1), "Password1@");
            var resultado = _repositorio.Agregar(usuario);
            Assert.AreEqual(1, resultado.Id);
            Assert.AreEqual("Juan", resultado.Nombre);
            Assert.AreEqual("Perez", resultado.Apellido);
            Assert.AreEqual("juan@example.com", resultado.Email);
        }

        [TestMethod]
        public void Agregar_DosUsuarios_AsignaIdsConsecutivos()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, false, "Maria", "Lopez", "maria@example.com", new DateTime(1992, 5, 10), "Password2@"); 
            var resultado1 = _repositorio.Agregar(usuario1);
            var resultado2 = _repositorio.Agregar(usuario2);
            Assert.AreEqual(1, resultado1.Id);
            Assert.AreEqual(2, resultado2.Id);
        }

        [TestMethod]
        public void ObtenerPorEmail_UsuarioExiste_RetornaUsuario()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", new DateTime(1990, 1, 1), "Password1@");
            _repositorio.Agregar(usuario);
            var resultado = _repositorio.ObtenerPorEmail("juan@example.com");
            Assert.IsNotNull(resultado);
            Assert.AreEqual("Juan", resultado.Nombre);
            Assert.AreEqual("juan@example.com", resultado.Email);
        }

        [TestMethod]
        public void ObtenerPorEmail_UsuarioNoExiste_RetornaNull()
        {
            var resultado = _repositorio.ObtenerPorEmail("noexiste@example.com");
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_UsuarioExiste_RetornaTrue()
        {
           
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", new DateTime(1990, 1, 1), "Password1@");
            _repositorio.Agregar(usuario);
            var resultado = _repositorio.ExisteUsuario("juan@example.com");
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void Constructor_ModoProduccion_CreaUsuarioAdmin()
        {
            
            var repoProduccion = new UsuarioMemoria(esModoTest: false);
            var adminUser = repoProduccion.ObtenerPorEmail("admin@sistema.com");
            Assert.IsNotNull(adminUser);
            Assert.IsTrue(adminUser.Admin);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Agregar_EmailInvalido_LanzaExcepcion()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "emailinvalido", 
                new DateTime(1990, 1, 1), "Password1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Agregar_ContrasenaInvalida_LanzaExcepcion()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "password");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Agregar_FechaNacimientoFutura_LanzaExcepcion()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                DateTime.Today.AddDays(1), "Password1@");
        }
    }
}