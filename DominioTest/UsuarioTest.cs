using Dominio;
namespace DominioTest
{
    [TestClass]
    public class UsuarioTest
    {
        [TestMethod]
        public void Nombre_Usuario_Igual_Ana()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");

            
            Assert.AreEqual("Ana", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Nombre_Vacio()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("");
        }

        [TestMethod]
        public void Apellido_Usuario_Igual_Silva()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");

            
            Assert.AreEqual("Silva", usuario.Apellido);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Apellido_Vacio()
        {
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("");
        }

        [TestMethod]
        public void Email_Usuario_Valido()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");
            Assert.AreEqual("ana@example.com", usuario.Email);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_Vacio()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            
            usuario.AgregarEmail("");
        }

        [TestMethod]
        public void Usuario_FechaNacimiento_Valida()
        {
            
            var fechaNacimiento = new DateTime(2000, 1, 1);
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(fechaNacimiento);
            usuario.AgregarContrasena("ZXryt345@");

            
            Assert.AreEqual(fechaNacimiento, usuario.FechaNacimiento);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_FechaNacimiento_Futura_LanzaExcepcion()
        {
            
            var fechaFutura = DateTime.Today.AddDays(1);
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            
            usuario.AgregarFechaNacimiento(fechaFutura);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Usuario_FechaNacimiento_DiaInvalido()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            
            usuario.AgregarFechaNacimiento(new DateTime(2000, 2, 30));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Usuario_FechaNacimiento_MesInvalido()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            
            
            usuario.AgregarFechaNacimiento(new DateTime(2000, 13, 1));
        }

        [TestMethod]
        public void Usuario_Contrasena_Valida()
        {
            
            string contrasena = "ZXryt345@";
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena(contrasena);

            
            Assert.AreEqual(contrasena, usuario.Contrasena);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_LongitudInvalida()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("Abc1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Caracter_Especial()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("Abcdefg1");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Minuscula()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("ABCDEFG1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Mayuscula()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("abcdefg1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Sin_Numero()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("Abcdefg@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Contrasena_Caracteres_No_Permitidos()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            
            
            usuario.AgregarContrasena("Abc123#$^");
        }

        [TestMethod]
        public void Usuario_EsAdmin_Verdadero()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");
            usuario.DarAdmin();

            
            Assert.IsTrue(usuario.Admin);
        }

        [TestMethod]
        public void Usuario_EsAdmin_Falso()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@example.com");
            usuario.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
            usuario.AgregarContrasena("ZXryt345@");
            usuario.QuitarAdmin();

            
            Assert.IsFalse(usuario.Admin);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_SinArroba_LanzaExcepcion()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            
            
            usuario.AgregarEmail("anaexample.com");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_SinPunto_LanzaExcepcion()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@examplecom");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Usuario_Email_FormatoInvalido_LanzaExcepcion()
        {
            
            var usuario = new Usuario();
            usuario.AgregarNombre("Ana");
            usuario.AgregarApellido("Silva");
            usuario.AgregarEmail("ana@.com");
        }
        
        [TestMethod]
        public void Usuario_DebeHashearContrasena()
        {
            // Arrange
            var contrasenaTextoPlano = "MiPassword123@";
            
            // Act
            var usuario = new Usuario(1, false, "Test", "User", "test@test.com", 
                DateTime.Now.AddYears(-20), contrasenaTextoPlano);
            
            // Assert
            Assert.AreNotEqual(contrasenaTextoPlano, usuario.Contrasena);
            Assert.IsTrue(usuario.Contrasena.StartsWith("$2"));
            Assert.IsTrue(usuario.VerificarContrasena(contrasenaTextoPlano));
            Assert.IsFalse(usuario.VerificarContrasena("ContraseñaIncorrecta"));
        }
        [TestMethod]
        public void Constructor_ConParametros_CreaUsuarioCorrectamente()
        {
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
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
            
            new Usuario(1, false, "", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_ConContrasenaInvalida_LanzaExcepcion()
        {
            
            new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "invalid");
        }

        [TestMethod]
        public void ModificarContrasena_ContrasenaValida_CambiaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.ModificarContrasena("NewPass2@");

            
            Assert.AreEqual("NewPass2@", usuario.Contrasena);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarContrasena_ContrasenaInvalida_LanzaExcepcion()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.ModificarContrasena("invalid");
        }

        [TestMethod]
        public void ModificarNombre_NombreValido_CambiaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            
            usuario.ModificarNombre("Carlos");
            Assert.AreEqual("Carlos", usuario.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarNombre_NombreVacio_LanzaExcepcion()
        {
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            
            usuario.ModificarNombre("");
        }

        [TestMethod]
        public void ModificarApellido_ApellidoValido_CambiaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            
            usuario.ModificarApellido("Rodriguez");
            Assert.AreEqual("Rodriguez", usuario.Apellido);
        }

        [TestMethod]
        public void ModificarEmail_EmailValido_CambiaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.ModificarEmail("juan.perez@newdomain.com");

            
            Assert.AreEqual("juan.perez@newdomain.com", usuario.Email);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ModificarEmail_EmailInvalido_LanzaExcepcion()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.ModificarEmail("invalid-email");
        }

        [TestMethod]
        public void ModificarPermisoAdmin_CambiaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.ModificarPermisoAdmin(true);

            
            Assert.IsTrue(usuario.Admin);

            
            usuario.ModificarPermisoAdmin(false);

            
            Assert.IsFalse(usuario.Admin);
        }

        [TestMethod]
        public void VerificarContrasena_ContrasenaCorrecta_RetornaTrue()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.IsTrue(usuario.VerificarContrasena("Password1@"));
        }

        [TestMethod]
        public void VerificarContrasena_ContrasenaIncorrecta_RetornaFalse()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.IsFalse(usuario.VerificarContrasena("WrongPassword"));
        }

        [TestMethod]
        public void Equals_MismoIdYEmail_RetornaTrue()
        {
            
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.IsTrue(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void Equals_DiferenteId_RetornaFalse()
        {
            
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(2, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.IsFalse(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void Equals_DiferenteEmail_RetornaFalse()
        {
            
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "otro@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.IsFalse(usuario1.Equals(usuario2));
        }

        [TestMethod]
        public void GetHashCode_MismoUsuario_RetornaMismoHash()
        {
            
            var usuario1 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            Assert.AreEqual(usuario1.GetHashCode(), usuario2.GetHashCode());
        }

        [TestMethod]
        public void ToString_FormatoEsperado()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            var resultado = usuario.ToString();

            
            Assert.AreEqual("Juan Perez (juan@example.com)", resultado);
        }

        [TestMethod]
        public void AgregarNotificacion_NotificacionValida_AgregaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion = new Notificacion("Mensaje de prueba", DateTime.Now);

            
            usuario.AgregarNotificacion(notificacion);

            
            Assert.AreEqual(1, usuario.ObtenerNotificaciones().Count);
            Assert.AreEqual("Mensaje de prueba", usuario.ObtenerNotificaciones()[0].Mensaje);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AgregarNotificacion_NotificacionNula_LanzaExcepcion()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");

            
            usuario.AgregarNotificacion(null);
        }

        [TestMethod]
        public void ObtenerNotificacionesNoLeidas_FiltraCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion1 = new Notificacion("Mensaje 1", DateTime.Now);
            var notificacion2 = new Notificacion("Mensaje 2", DateTime.Now);
            notificacion2.idNotificacion = 2;

            usuario.AgregarNotificacion(notificacion1);
            usuario.AgregarNotificacion(notificacion2);
            usuario.MarcarNotificacionComoLeida(2);

            
            var noLeidas = usuario.ObtenerNotificacionesNoLeidas();

            
            Assert.AreEqual(1, noLeidas.Count);
            Assert.AreEqual("Mensaje 1", noLeidas[0].Mensaje);
        }

        [TestMethod]
        public void MarcarNotificacionComoLeida_NotificacionExistente_MarcaCorrectamente()
        {
            
            var usuario = new Usuario(1, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var notificacion = new Notificacion("Mensaje", DateTime.Now);
            notificacion.idNotificacion = 1;
            usuario.AgregarNotificacion(notificacion);

            
            usuario.MarcarNotificacionComoLeida(1);

            
            Assert.IsTrue(notificacion.Estado);
            Assert.AreEqual(0, usuario.ObtenerNotificacionesNoLeidas().Count);
        }

        [TestMethod]
        public void Usuario_ConstructorSinParametros_EsAdminFalsoPorDefecto()
        {
            
            var usuario = new Usuario();

            
            Assert.IsFalse(usuario.Admin);
        }
    }
}