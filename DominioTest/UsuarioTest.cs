using System;
using System.Text.RegularExpressions;
using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DominioTest
{
    [TestClass]
    public class UsuarioTest
    {
        // Tests existentes (mantenidos para compatibilidad)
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

        // NUEVOS TESTS PARA CONSTRUCTOR Y METODOS ADICIONALES

        [TestMethod]
        public void Constructor_ConParametros_CreaUsuarioCorrectamente()
        {
            // Arrange & Act
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Assert
            Assert.AreEqual(1, usuario.Id);
            Assert.AreEqual("Juan", usuario.Nombre);
            Assert.AreEqual("Perez", usuario.Apellido);
            Assert.AreEqual("juan@example.com", usuario.Email);
            Assert.AreEqual(new DateTime(1990, 1, 1), usuario.FechaNacimiento);
            Assert.AreEqual("Password1@", usuario.Contrasena);
            Assert.IsFalse(usuario.Admin);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_ConNombreVacio_LanzaExcepcion()
        {
            // Act & Assert
            new Usuario(1, false, "", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_ConContrasenaInvalida_LanzaExcepcion()
        {
            // Act & Assert
            new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "invalid");
        }

        [TestMethod]
        public void ModificarContrasena_ContrasenaValida_CambiaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            usuario.ModificarContrasena("NewPass2@");

            // Assert
            Assert.AreEqual("NewPass2@", usuario.Contrasena);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarContrasena_ContrasenaInvalida_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            usuario.ModificarContrasena("invalid");
        }

        [TestMethod]
        public void ModificarNombre_NombreValido_CambiaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            usuario.ModificarNombre("Carlos");

            // Assert
            Assert.AreEqual("Carlos", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarNombre_NombreVacio_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            usuario.ModificarNombre("");
        }

        [TestMethod]
        public void ModificarApellido_ApellidoValido_CambiaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            usuario.ModificarApellido("Rodriguez");

            // Assert
            Assert.AreEqual("Rodriguez", usuario.Apellido);
        }

        [TestMethod]
        public void ModificarEmail_EmailValido_CambiaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            usuario.ModificarEmail("juan.perez@newdomain.com");

            // Assert
            Assert.AreEqual("juan.perez@newdomain.com", usuario.Email);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarEmail_EmailInvalido_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            usuario.ModificarEmail("invalid-email");
        }

        [TestMethod]
        public void ModificarPermisoAdmin_CambiaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            usuario.ModificarPermisoAdmin(true);

            // Assert
            Assert.IsTrue(usuario.Admin);

            // Act
            usuario.ModificarPermisoAdmin(false);

            // Assert
            Assert.IsFalse(usuario.Admin);
        }

        [TestMethod]
        public void VerificarContrasena_ContrasenaCorrecta_RetornaTrue()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.IsTrue(usuario.VerificarContrasena("Password1@"));
        }

        [TestMethod]
        public void VerificarContrasena_ContrasenaIncorrecta_RetornaFalse()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.IsFalse(usuario.VerificarContrasena("WrongPassword"));
        }

        [TestMethod]
        public void Equals_MismoIdYEmail_RetornaTrue()
        {
            // Arrange
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.IsTrue(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void Equals_DiferenteId_RetornaFalse()
        {
            // Arrange
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(2, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.IsFalse(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void Equals_DiferenteEmail_RetornaFalse()
        {
            // Arrange
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "otro@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.IsFalse(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void GetHashCode_MismoUsuario_RetornaMismoHash()
        {
            // Arrange
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            Assert.AreEqual(usuario1.GetHashCode(), usuario2.GetHashCode());
        }

        [TestMethod]
        public void ToString_FormatoEsperado()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act
            var resultado = usuario.ToString();

            // Assert
            Assert.AreEqual("Juan Perez (juan@example.com)", resultado);
        }

        [TestMethod]
        public void AgregarNotificacion_NotificacionValida_AgregaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion = new Notificacion("Mensaje de prueba", DateTime.Now);

            // Act
            usuario.AgregarNotificacion(notificacion);

            // Assert
            Assert.AreEqual(1, usuario.ObtenerNotificaciones().Count);
            Assert.AreEqual("Mensaje de prueba", usuario.ObtenerNotificaciones()[0].Mensaje);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AgregarNotificacion_NotificacionNula_LanzaExcepcion()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            // Act & Assert
            usuario.AgregarNotificacion(null);
        }

        [TestMethod]
        public void ObtenerNotificacionesNoLeidas_FiltraCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion1 = new Notificacion("Mensaje 1", DateTime.Now);
            var notificacion2 = new Notificacion("Mensaje 2", DateTime.Now);
            notificacion2.idNotificacion = 2;

            usuario.AgregarNotificacion(notificacion1);
            usuario.AgregarNotificacion(notificacion2);
            usuario.MarcarNotificacionComoLeida(2);

            // Act
            var noLeidas = usuario.ObtenerNotificacionesNoLeidas();

            // Assert
            Assert.AreEqual(1, noLeidas.Count);
            Assert.AreEqual("Mensaje 1", noLeidas[0].Mensaje);
        }

        [TestMethod]
        public void MarcarNotificacionComoLeida_NotificacionExistente_MarcaCorrectamente()
        {
            // Arrange
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion = new Notificacion("Mensaje", DateTime.Now);
            notificacion.idNotificacion = 1;
            usuario.AgregarNotificacion(notificacion);

            // Act
            usuario.MarcarNotificacionComoLeida(1);

            // Assert
            Assert.IsTrue(notificacion.Estado);
            Assert.AreEqual(0, usuario.ObtenerNotificacionesNoLeidas().Count);
        }

        [TestMethod]
        public void Usuario_ConstructorSinParametros_EsAdminFalsoPorDefecto()
        {
            // Act
            var usuario = new Usuario();

            // Assert
            Assert.IsFalse(usuario.Admin);
        }
    }
}