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

            
            var usuarioPrueba = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                                     new DateTime(1990, 1, 1), "Password1@");
            _repositorio.Agregar(usuario);
        }

        [TestMethod]
        public void IniciarSesion_CredencialesCorrectas_RetornaTrue()
        {
            // Act
            var resultado = _sesionLogica.IniciarSesion(usuarioPrueba.Email, "Password1@");

            // Assert
            Assert.IsTrue(resultado);
            Assert.IsNotNull(_sesionLogica.UsuarioActual);
            Assert.AreEqual(usuarioPrueba.Email, _sesionLogica.UsuarioActual.Email);
        }

        [TestMethod]
        public void IniciarSesion_EmailIncorrecto_RetornaFalse()
        {
            // Act
            var resultado = _sesionLogica.IniciarSesion("noexiste@example.com", "Password1@");

            // Assert
            Assert.IsFalse(resultado);
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void IniciarSesion_ContrasenaIncorrecta_RetornaFalse()
        {
            // Act
            var resultado = _sesionLogica.IniciarSesion(usuarioPrueba.Email, "PasswordIncorrecto");

            // Assert
            Assert.IsFalse(resultado);
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void CerrarSesion_EstablecerUsuarioActualANull()
        {
            // Arrange
            _sesionLogica.IniciarSesion(usuarioPrueba.Email, "Password1@");
            Assert.IsNotNull(_sesionLogica.UsuarioActual); // Verificamos que el usuario está autenticado

            // Act
            _sesionLogica.CerrarSesion();

            // Assert
            Assert.IsNull(_sesionLogica.UsuarioActual);
        }

        [TestMethod]
        public void RegistrarUsuario_DatosValidos_RetornaTrue()
        {
            // Act
            var resultado = _sesionLogica.RegistrarUsuario("Maria", "Lopez", "maria@example.com", 
                                                       new DateTime(1992, 5, 10), "Password2@", "Password2@");

            // Assert
            Assert.IsTrue(resultado);
            var usuario = _repositorio.ObtenerPorEmail("maria@example.com");
            Assert.IsNotNull(usuario);
            Assert.AreEqual("Maria", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RegistrarUsuario_ContrasenasNoCoinciden_LanzaExcepcion()
        {
            // Act
            _sesionLogica.RegistrarUsuario("Maria", "Lopez", "maria@example.com", 
                                         new DateTime(1992, 5, 10), "Password2@", "DiferentePassword");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void RegistrarUsuario_EmailYaExiste_LanzaExcepcion()
        {
            // Act
            _sesionLogica.RegistrarUsuario("Otro", "Usuario", usuarioPrueba.Email, 
                new DateTime(1985, 3, 15), "Password3@", "Password3@");
        }
    }
}