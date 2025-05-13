using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dominio;
using Logica;
using Repositorio;

namespace Logica.Test
{
    [TestClass]
    public class SesionLogicaTest
    {
        private UsuarioMemoria _repositorio;
        private SesionLogica _sesionLogica;

        [TestInitialize]
        public void Inicializar()
        {
            _repositorio = new UsuarioMemoria(esModoTest: true);
            _sesionLogica = new SesionLogica(_repositorio);

            
            var usuarioPrueba = new Usuario();
            usuarioPrueba.AgregarId(0);
            usuarioPrueba.AgregarNombre("Juan");
            usuarioPrueba.AgregarApellido("Perez");
            usuarioPrueba.AgregarEmail("juan@example.com");
            usuarioPrueba.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            usuarioPrueba.AgregarContrasena("Password1@");

            _repositorio.Agregar(usuarioPrueba);
        }

        [TestMethod]
        public void IniciarSesion_CredencialesCorrectas_RetornaTrue()
        {
            var resultado = _sesionLogica.IniciarSesion("juan@example.com", "Password1@");
            Assert.IsTrue(resultado);
            Assert.IsNotNull(_sesionLogica.UsuarioActual);
            Assert.AreEqual("juan@example.com", _sesionLogica.UsuarioActual.Email);
        }

        [TestMethod]
        public void IniciarSesion_EmailIncorrecto_RetornaFalse()
        {
            var resultado = _sesionLogica.IniciarSesion("noexiste@example.com", "Password1@");
            Assert.IsFalse(resultado);
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void IniciarSesion_ContrasenaIncorrecta_RetornaFalse()
        {
            var resultado = _sesionLogica.IniciarSesion("juan@example.com", "PasswordIncorrecto");
            Assert.IsFalse(resultado);
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void CerrarSesion_EstablecerUsuarioActualANull()
        {
            _sesionLogica.IniciarSesion("juan@example.com", "Password1@");
            Assert.IsNotNull(_sesionLogica.UsuarioActual);
            _sesionLogica.CerrarSesion();
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void RegistrarUsuario_DatosValidos_RetornaTrue()
        {
            var resultado = _sesionLogica.RegistrarUsuario("Maria", "Lopez", "maria@example.com", 
                                                       new DateTime(1992, 5, 10), "Password2@", "Password2@");
            Assert.IsTrue(resultado);
            var usuario = _repositorio.ObtenerPorEmail("maria@example.com");
            Assert.IsNotNull(usuario);
            Assert.AreEqual("Maria", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RegistrarUsuario_ContrasenasNoCoinciden_LanzaExcepcion()
        {
            _sesionLogica.RegistrarUsuario("Maria", "Lopez", "maria@example.com", 
                                         new DateTime(1992, 5, 10), "Password2@", "DiferentePassword");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void RegistrarUsuario_EmailYaExiste_LanzaExcepcion()
        {
            _sesionLogica.RegistrarUsuario("Otro", "Usuario", "juan@example.com", 
                                         new DateTime(1985, 3, 15), "Password3@", "Password3@");
        }
    }
}