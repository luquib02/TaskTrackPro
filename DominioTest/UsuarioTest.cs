using System;
using System.Text.RegularExpressions;
using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DominioTest
{
    [TestClass]
    public class UsuarioTest
    {
        [TestMethod]
        public void Nombre_Usuario_Igual_Ana()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");

            // Assert
            Assert.AreEqual("Ana", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Nombre_Vacio()
        {
            // Arrange
            var usuario = new Usuario();
            
            // Act - Exception expected
            usuario.AgregarNombre("");
        }

        [TestMethod]
        public void Apellido_Usuario_Igual_Silva()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");

            // Assert
            Assert.AreEqual("Silva", usuario.Apellido);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Apellido_Vacio()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            
            // Act - Exception expected
            usuario.AgregarApellido("");
        }

        [TestMethod]
        public void Email_Usuario_Valido()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");

            // Assert
            Assert.AreEqual("ana@example.com", usuario.Email);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_Vacio()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            // Act - Exception expected
            usuario.AgregarEmail("");
        }

        [TestMethod]
        public void Usuario_FechaNacimiento_Valida()
        {
            // Arrange
            var fechaNacimiento = new DateTime(2000, 1, 1);
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(fechaNacimiento);
            usuario.AgregarContrasena("ZXryt345@");

            // Assert
            Assert.AreEqual(fechaNacimiento, usuario.FechaNacimiento);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_FechaNacimiento_Futura_LanzaExcepcion()
        {
            // Arrange
            var fechaFutura = DateTime.Today.AddDays(1);
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            // Act - Exception expected
            usuario.AgregarFechaNacimiento(fechaFutura);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Usuario_FechaNacimiento_DiaInvalido()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            // Act - Exception expected
            usuario.AgregarFechaNacimiento(new DateTime(2000, 2, 30));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Usuario_FechaNacimiento_MesInvalido()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            // Act - Exception expected
            usuario.AgregarFechaNacimiento(new DateTime(2000, 13, 1));
        }

        [TestMethod]
        public void Usuario_Contrasena_Valida()
        {
            // Arrange
            string contrasena = "ZXryt345@";
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena(contrasena);

            // Assert
            Assert.AreEqual(contrasena, usuario.Contrasena);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_LongitudInvalida()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("Abc1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Caracter_Especial()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("Abcdefg1");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Minuscula()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("ABCDEFG1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Mayuscula()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("abcdefg1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Numero()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("Abcdefg@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Caracteres_No_Permitidos()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            // Act - Exception expected
            usuario.AgregarContrasena("Abc123#$^");
        }

        [TestMethod]
        public void Usuario_EsAdmin_Verdadero()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");
            usuario.DarAdmin();

            // Assert
            Assert.IsTrue(usuario.Admin);
        }

        [TestMethod]
        public void Usuario_EsAdmin_Falso()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");
            
            // Por defecto el usuario no es admin, pero explicitamente lo quitamos
            usuario.QuitarAdmin();

            // Assert
            Assert.IsFalse(usuario.Admin);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_SinArroba_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            // Act - Exception expected
            usuario.AgregarEmail("anaexample.com");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_SinPunto_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            // Act - Exception expected
            usuario.AgregarEmail("ana@examplecom");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_FormatoInvalido_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            // Act - Exception expected
            usuario.AgregarEmail("ana@.com");
        }
    }
}