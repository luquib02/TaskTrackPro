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
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("juan@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario.AgregarContrasena("Password1@");
            
            var resultado = _repositorio.Agregar(usuario);
            Assert.AreEqual(1, resultado.Id);
            Assert.AreEqual("Juan", resultado.Nombre);
            Assert.AreEqual("Perez", resultado.Apellido);
            Assert.AreEqual("juan@example.com", resultado.Email);
        }

        [TestMethod]
        public void Agregar_DosUsuarios_AsignaIdsConsecutivos()
        {
            var usuario1 = new Usuario();
            usuario1.AgregarNombre("Juan");
            usuario1.AgregarApellido("Perez");
            usuario1.AgregarEmail("juan@example.com");
            usuario1.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario1.AgregarContrasena("Password1@");
            
            var usuario2 = new Usuario();
            usuario2.AgregarNombre("Maria");
            usuario2.AgregarApellido("Lopez");
            usuario2.AgregarEmail("maria@example.com");
            usuario2.AgregarFechaNacimiento(new DateTime(1992, 5, 10));
            usuario2.AgregarContrasena("Password2@");
            
            var resultado1 = _repositorio.Agregar(usuario1);
            var resultado2 = _repositorio.Agregar(usuario2);
            Assert.AreEqual(1, resultado1.Id);
            Assert.AreEqual(2, resultado2.Id);
        }

        [TestMethod]
        public void ObtenerPorEmail_UsuarioExiste_RetornaUsuario()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("juan@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario.AgregarContrasena("Password1@");
            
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
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("juan@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario.AgregarContrasena("Password1@");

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
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("emailinvalido");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario.AgregarContrasena("Password1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Agregar_ContrasenaInvalida_LanzaExcepcion()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("juan@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuario.AgregarContrasena("password");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Agregar_FechaNacimientoFutura_LanzaExcepcion()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("Juan");
            usuario.AgregarApellido("Perez");
            usuario.AgregarEmail("juan@example.com");
            usuario.AgregarFechaNacimiento(DateTime.Today.AddDays(1));
            usuario.AgregarContrasena("Password1@");
        }
    }
}
