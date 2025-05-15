using Dominio;

namespace Repositorio.Tests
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
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            
            var resultado = _repositorio.Agregar(usuario);
            
            Assert.AreEqual(1, resultado.Id);
            Assert.AreEqual("Juan", resultado.Nombre);
            Assert.AreEqual("Perez", resultado.Apellido);
            Assert.AreEqual("juan@example.com", resultado.Email);
        }

        [TestMethod]
        public void Agregar_DosUsuarios_AsignaIdsConsecutivos()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, false, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            
            var resultado1 = _repositorio.Agregar(usuario1);
            var resultado2 = _repositorio.Agregar(usuario2);
            
            Assert.AreEqual(1, resultado1.Id);
            Assert.AreEqual(2, resultado2.Id);
        }

        [TestMethod]
        public void ObtenerPorEmail_UsuarioExiste_RetornaUsuario()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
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
        public void ObtenerPorId_UsuarioExiste_RetornaUsuario()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
            
            Assert.IsNotNull(resultado);
            Assert.AreEqual(usuarioAgregado.Id, resultado.Id);
            Assert.AreEqual("Juan", resultado.Nombre);
        }

        [TestMethod]
        public void ObtenerPorId_UsuarioNoExiste_RetornaNull()
        {
            var resultado = _repositorio.ObtenerPorId(999);
            
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_UsuarioExiste_RetornaTrue()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            _repositorio.Agregar(usuario);
            

            var resultado = _repositorio.ExisteUsuario("juan@example.com");
            

            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ExisteUsuarioPorId_UsuarioExiste_RetornaTrue()
        {
            
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            

            var resultado = _repositorio.ExisteUsuarioPorId(usuarioAgregado.Id);
            

            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ExisteUsuarioPorId_UsuarioNoExiste_RetornaFalse()
        {

            var resultado = _repositorio.ExisteUsuarioPorId(999);
            

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Constructor_ModoProduccion_CreaUsuarioAdmin()
        {
            var repoProduccion = new UsuarioMemoria(esModoTest: false);
            var adminUser = repoProduccion.ObtenerPorEmail("admin@sistema.com");
            
            Assert.IsNotNull(adminUser);
            Assert.IsTrue(adminUser.Admin);
            Assert.AreEqual("Admin", adminUser.Nombre);
            Assert.AreEqual("Sistema", adminUser.Apellido);
        }

        [TestMethod]
        public void ObtenerTodos_ConVariosUsuarios_RetornaListaCompleta()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            
            var resultado = _repositorio.ObtenerTodos();

            Assert.AreEqual(2, resultado.Count);
        }

        [TestMethod]
        public void ObtenerAdministradores_ConVariosUsuarios_RetornaSoloAdmins()
        {
            var usuarioNormal = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAdmin = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            _repositorio.Agregar(usuarioNormal);
            _repositorio.Agregar(usuarioAdmin);
            
            var resultado = _repositorio.ObtenerAdministradores();
            
            Assert.AreEqual(1, resultado.Count);
            Assert.IsTrue(resultado.All(u => u.Admin));
            Assert.AreEqual("Maria", resultado[0].Nombre);
        }

        [TestMethod]
        public void ObtenerUsuariosNormales_ConVariosUsuarios_RetornaSoloNoAdmins()
        {
            var usuarioNormal = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAdmin = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            _repositorio.Agregar(usuarioNormal);
            _repositorio.Agregar(usuarioAdmin);
           
            var resultado = _repositorio.ObtenerUsuariosNormales();
            
            Assert.AreEqual(1, resultado.Count);
            Assert.IsTrue(resultado.All(u => !u.Admin));
            Assert.AreEqual("Juan", resultado[0].Nombre);
        }

        [TestMethod]
        public void Actualizar_UsuarioExistente_ActualizaCorrectamente()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            usuarioAgregado.ModificarNombre("Carlos");
            usuarioAgregado.ModificarApellido("Rodriguez");
            
            var resultado = _repositorio.Actualizar(usuarioAgregado);
            
            Assert.IsTrue(resultado);
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
            Assert.AreEqual("Carlos", usuarioActualizado.Nombre);
            Assert.AreEqual("Rodriguez", usuarioActualizado.Apellido);
        }

        [TestMethod]
        public void Actualizar_UsuarioNoExiste_RetornaFalse()
        {
            var usuario = new Usuario(999, false, "Juan", "Perez", "juan@example.com",
                new DateTime(1990, 1, 1), "Password1@");

            var resultado = _repositorio.Actualizar(usuario);

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_UsuarioExiste_EliminaCorrectamente()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.Eliminar(usuarioAgregado.Id);
            
            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(usuarioAgregado.Id));
        }

        [TestMethod]
        public void Eliminar_UsuarioNoExiste_RetornaFalse()
        {
            var resultado = _repositorio.Eliminar(999);
            
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void CambiarContrasena_UsuarioExiste_CambiaCorrectamente()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.CambiarContrasena(usuarioAgregado.Id, "NewPass2@");
            
            Assert.IsTrue(resultado);
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
            Assert.IsTrue(usuarioActualizado.VerificarContrasena("NewPass2@"));
        }

        [TestMethod]
        public void CambiarContrasena_ContrasenaInvalida_RetornaFalse()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.CambiarContrasena(usuarioAgregado.Id, "invalid");
            
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ModificarPermisoAdmin_UsuarioExiste_ModificaCorrectamente()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuarioAgregado = _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.ModificarPermisoAdmin(usuarioAgregado.Id, true);
            
            Assert.IsTrue(resultado);
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
            Assert.IsTrue(usuarioActualizado.Admin);
        }

        [TestMethod]
        public void BuscarPorNombre_ConCoincidencias_RetornaUsuarios()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, false, "Maria", "Juan", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            var usuario3 = new Usuario(0, false, "Carlos", "Rodriguez", "carlos@example.com", 
                new DateTime(1992, 5, 10), "Password3@");
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            _repositorio.Agregar(usuario3);
            
            var resultado = _repositorio.BuscarPorNombre("Juan");
            
            Assert.AreEqual(2, resultado.Count);
        }

        [TestMethod]
        public void BuscarPorNombre_SinCoincidencias_RetornaListaVacia()
        {
            var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            _repositorio.Agregar(usuario);
            
            var resultado = _repositorio.BuscarPorNombre("Pedro");
            
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ContarUsuarios_ConVariosUsuarios_RetornaConteoCorreto()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            
            var resultado = _repositorio.ContarUsuarios();

            Assert.AreEqual(2, resultado);
        }

        [TestMethod]
        public void ContarAdministradores_ConVariosUsuarios_RetornaConteoCorreto()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            var usuario3 = new Usuario(0, true, "Admin", "Test", "admin@example.com", 
                new DateTime(1992, 5, 10), "Password3@");
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            _repositorio.Agregar(usuario3);
            
            var resultado = _repositorio.ContarAdministradores();
            
            Assert.AreEqual(2, resultado);
        }

        [TestMethod]
        public void LimpiarTodo_ConUsuarios_EliminaTodos()
        {
            var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
                new DateTime(1990, 1, 1), "Password1@");
            var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
                new DateTime(1992, 5, 10), "Password2@");
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            
            _repositorio.LimpiarTodo();
            
            Assert.AreEqual(0, _repositorio.ContarUsuarios());
            Assert.AreEqual(0, _repositorio.ObtenerTodos().Count);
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
