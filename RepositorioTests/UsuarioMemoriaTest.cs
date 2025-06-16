// using Dominio;
// using Microsoft.EntityFrameworkCore;
//
// namespace Repositorio.Tests
// {
//     [TestClass]
//     public class UsuarioMemoriaTest
//     {
//         private SqlContext _context;
//         private UsuarioMemoria _repositorio;
//
//         [TestInitialize]
//         public void Inicializar()
//         {
//             // ====================================
//             // CREAR BASE DE DATOS EN MEMORIA PARA TESTING
//             // ====================================
//             var options = new DbContextOptionsBuilder<SqlContext>()
//                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // DB única por test
//                 .Options;
//
//             _context = new SqlContext(options);
//             _repositorio = new UsuarioMemoria(_context);
//
//             // Asegurar que la base de datos esté creada
//             _context.Database.EnsureCreated();
//         }
//
//         [TestCleanup]
//         public void Limpiar()
//         {
//             _context.Database.EnsureDeleted();
//             _context.Dispose();
//         }
//
//         [TestMethod]
//         public void Agregar_CreaNuevoUsuario_RetornaUsuarioConId()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             
//             // Act
//             var resultado = _repositorio.Agregar(usuario);
//             
//             // Assert
//             Assert.IsTrue(resultado.Id > 0); // EF asigna ID automáticamente
//             Assert.AreEqual("Juan", resultado.Nombre);
//             Assert.AreEqual("Perez", resultado.Apellido);
//             Assert.AreEqual("juan@example.com", resultado.Email);
//         }
//
//         [TestMethod]
//         public void Agregar_DosUsuarios_AsignaIdsConsecutivos()
//         {
//             // Arrange
//             var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuario2 = new Usuario(0, false, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             
//             // Act
//             var resultado1 = _repositorio.Agregar(usuario1);
//             var resultado2 = _repositorio.Agregar(usuario2);
//             
//             // Assert
//             Assert.IsTrue(resultado1.Id > 0);
//             Assert.IsTrue(resultado2.Id > 0);
//             Assert.AreNotEqual(resultado1.Id, resultado2.Id);
//         }
//
//         [TestMethod]
//         public void ObtenerPorEmail_UsuarioExiste_RetornaUsuario()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             _repositorio.Agregar(usuario);
//
//             // Act
//             var resultado = _repositorio.ObtenerPorEmail("juan@example.com");
//             
//             // Assert
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual("Juan", resultado.Nombre);
//             Assert.AreEqual("juan@example.com", resultado.Email);
//         }
//
//         [TestMethod]
//         public void ObtenerPorEmail_UsuarioNoExiste_RetornaNull()
//         {
//             // Act
//             var resultado = _repositorio.ObtenerPorEmail("noexiste@example.com");
//             
//             // Assert
//             Assert.IsNull(resultado);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_UsuarioExiste_RetornaUsuario()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
//             
//             // Assert
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(usuarioAgregado.Id, resultado.Id);
//             Assert.AreEqual("Juan", resultado.Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_UsuarioNoExiste_RetornaNull()
//         {
//             // Act
//             var resultado = _repositorio.ObtenerPorId(999);
//             
//             // Assert
//             Assert.IsNull(resultado);
//         }
//
//         [TestMethod]
//         public void ExisteUsuario_UsuarioExiste_RetornaTrue()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.ExisteUsuario("juan@example.com");
//             
//             // Assert
//             Assert.IsTrue(resultado);
//         }
//
//         [TestMethod]
//         public void ExisteUsuario_UsuarioNoExiste_RetornaFalse()
//         {
//             // Act
//             var resultado = _repositorio.ExisteUsuario("noexiste@example.com");
//             
//             // Assert
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void ExisteUsuarioPorId_UsuarioExiste_RetornaTrue()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.ExisteUsuarioPorId(usuarioAgregado.Id);
//             
//             // Assert
//             Assert.IsTrue(resultado);
//         }
//
//         [TestMethod]
//         public void ExisteUsuarioPorId_UsuarioNoExiste_RetornaFalse()
//         {
//             // Act
//             var resultado = _repositorio.ExisteUsuarioPorId(999);
//             
//             // Assert
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void ObtenerTodos_ConVariosUsuarios_RetornaListaCompleta()
//         {
//             // Arrange
//             var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             _repositorio.Agregar(usuario1);
//             _repositorio.Agregar(usuario2);
//             
//             // Act
//             var resultado = _repositorio.ObtenerTodos();
//
//             // Assert
//             Assert.AreEqual(2, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerAdministradores_ConVariosUsuarios_RetornaSoloAdmins()
//         {
//             // Arrange
//             var usuarioNormal = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAdmin = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             _repositorio.Agregar(usuarioNormal);
//             _repositorio.Agregar(usuarioAdmin);
//             
//             // Act
//             var resultado = _repositorio.ObtenerAdministradores();
//             
//             // Assert
//             Assert.AreEqual(1, resultado.Count);
//             Assert.IsTrue(resultado.All(u => u.Admin));
//             Assert.AreEqual("Maria", resultado[0].Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerUsuariosNormales_ConVariosUsuarios_RetornaSoloNoAdmins()
//         {
//             // Arrange
//             var usuarioNormal = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAdmin = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             _repositorio.Agregar(usuarioNormal);
//             _repositorio.Agregar(usuarioAdmin);
//            
//             // Act
//             var resultado = _repositorio.ObtenerUsuariosNormales();
//             
//             // Assert
//             Assert.AreEqual(1, resultado.Count);
//             Assert.IsTrue(resultado.All(u => !u.Admin));
//             Assert.AreEqual("Juan", resultado[0].Nombre);
//         }
//
//         [TestMethod]
//         public void Actualizar_UsuarioExistente_ActualizaCorrectamente()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Modificar el usuario
//             usuarioAgregado.ModificarNombre("Carlos");
//             usuarioAgregado.ModificarApellido("Rodriguez");
//             
//             // Act
//             var resultado = _repositorio.Actualizar(usuarioAgregado);
//             
//             // Assert
//             Assert.IsTrue(resultado);
//             var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
//             Assert.AreEqual("Carlos", usuarioActualizado.Nombre);
//             Assert.AreEqual("Rodriguez", usuarioActualizado.Apellido);
//         }
//
//         [TestMethod]
//         public void Actualizar_UsuarioNoExiste_RetornaFalse()
//         {
//             // Arrange
//             var usuario = new Usuario(999, false, "Juan", "Perez", "juan@example.com",
//                 new DateTime(1990, 1, 1), "Password1@");
//
//             // Act
//             var resultado = _repositorio.Actualizar(usuario);
//
//             // Assert
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void Eliminar_UsuarioExiste_EliminaCorrectamente()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.Eliminar(usuarioAgregado.Id);
//             
//             // Assert
//             Assert.IsTrue(resultado);
//             Assert.IsNull(_repositorio.ObtenerPorId(usuarioAgregado.Id));
//         }
//
//         [TestMethod]
//         public void Eliminar_UsuarioNoExiste_RetornaFalse()
//         {
//             // Act
//             var resultado = _repositorio.Eliminar(999);
//             
//             // Assert
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void CambiarContrasena_UsuarioExiste_CambiaCorrectamente()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.CambiarContrasena(usuarioAgregado.Id, "NewPass2@");
//             
//             // Assert
//             Assert.IsTrue(resultado);
//             var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
//             Assert.IsTrue(usuarioActualizado.VerificarContrasena("NewPass2@"));
//         }
//
//         [TestMethod]
//         public void CambiarContrasena_ContrasenaInvalida_RetornaFalse()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.CambiarContrasena(usuarioAgregado.Id, "invalid");
//             
//             // Assert
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void ModificarPermisoAdmin_UsuarioExiste_ModificaCorrectamente()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuarioAgregado = _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.ModificarPermisoAdmin(usuarioAgregado.Id, true);
//             
//             // Assert
//             Assert.IsTrue(resultado);
//             var usuarioActualizado = _repositorio.ObtenerPorId(usuarioAgregado.Id);
//             Assert.IsTrue(usuarioActualizado.Admin);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_ConCoincidencias_RetornaUsuarios()
//         {
//             // Arrange
//             var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuario2 = new Usuario(0, false, "Maria", "Juan", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             var usuario3 = new Usuario(0, false, "Carlos", "Rodriguez", "carlos@example.com", 
//                 new DateTime(1992, 5, 10), "Password3@");
//             _repositorio.Agregar(usuario1);
//             _repositorio.Agregar(usuario2);
//             _repositorio.Agregar(usuario3);
//             
//             // Act
//             var resultado = _repositorio.BuscarPorNombre("Juan");
//             
//             // Assert
//             Assert.AreEqual(2, resultado.Count);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_SinCoincidencias_RetornaListaVacia()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.BuscarPorNombre("Pedro");
//             
//             // Assert
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ContarUsuarios_ConVariosUsuarios_RetornaConteoCorreto()
//         {
//             // Arrange
//             var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             _repositorio.Agregar(usuario1);
//             _repositorio.Agregar(usuario2);
//             
//             // Act
//             var resultado = _repositorio.ContarUsuarios();
//
//             // Assert
//             Assert.AreEqual(2, resultado);
//         }
//
//         [TestMethod]
//         public void ContarAdministradores_ConVariosUsuarios_RetornaConteoCorreto()
//         {
//             // Arrange
//             var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//                 new DateTime(1992, 5, 10), "Password2@");
//             var usuario3 = new Usuario(0, true, "Admin", "Test", "admin@example.com", 
//                 new DateTime(1992, 5, 10), "Password3@");
//             _repositorio.Agregar(usuario1);
//             _repositorio.Agregar(usuario2);
//             _repositorio.Agregar(usuario3);
//             
//             // Act
//             var resultado = _repositorio.ContarAdministradores();
//             
//             // Assert
//             Assert.AreEqual(2, resultado);
//         }
// // TODO: Arreglar este test
//         // [TestMethod]
//         // // public void LimpiarTodo_ConUsuarios_EliminaTodos()
//         // // {
//         // //     // Arrange
//         // //     var usuario1 = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//         // //         new DateTime(1990, 1, 1), "Password1@");
//         // //     var usuario2 = new Usuario(0, true, "Maria", "Lopez", "maria@example.com", 
//         // //         new DateTime(1992, 5, 10), "Password2@");
//         // //     _repositorio.Agregar(usuario1);
//         // //     _repositorio.Agregar(usuario2);
//         // //     
//         // //     // Act
//         // //     _repositorio.LimpiarTodo();
//         // //     
//         // //     // Assert
//         // //     Assert.AreEqual(0, _repositorio.ContarUsuarios());
//         // //     Assert.AreEqual(0, _repositorio.ObtenerTodos().Count);
//         // // }
//
//         [TestMethod]
//         [ExpectedException(typeof(ArgumentException))]
//         public void Agregar_EmailInvalido_LanzaExcepcion()
//         {
//             // Act & Assert - Exception expected
//             var usuario = new Usuario(0, false, "Juan", "Perez", "emailinvalido", 
//                 new DateTime(1990, 1, 1), "Password1@");
//         }
//
//         [TestMethod]
//         [ExpectedException(typeof(ArgumentException))]
//         public void Agregar_ContrasenaInvalida_LanzaExcepcion()
//         {
//             // Act & Assert - Exception expected
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 new DateTime(1990, 1, 1), "password");
//         }
//
//         [TestMethod]
//         [ExpectedException(typeof(ArgumentException))]
//         public void Agregar_FechaNacimientoFutura_LanzaExcepcion()
//         {
//             // Act & Assert - Exception expected
//             var usuario = new Usuario(0, false, "Juan", "Perez", "juan@example.com", 
//                 DateTime.Today.AddDays(1), "Password1@");
//         }
//
//         // ====================================
//         // TESTS ESPECÍFICOS PARA ENTITY FRAMEWORK
//         // ====================================
//
//         [TestMethod]
//         public void Agregar_ConContextoEF_PersisteDatosCorrectamente()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Test", "EF", "test@ef.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             
//             // Act
//             var resultado = _repositorio.Agregar(usuario);
//             
//             // Assert - Verificar que se persiste en la BD
//             var usuarioPersistido = _context.Usuarios.Find(resultado.Id);
//             Assert.IsNotNull(usuarioPersistido);
//             Assert.AreEqual("Test", usuarioPersistido.Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerPorEmail_ConIncludeNotificaciones_CargaRelaciones()
//         {
//             // Arrange
//             var usuario = new Usuario(0, false, "Test", "Relations", "test@relations.com", 
//                 new DateTime(1990, 1, 1), "Password1@");
//             _repositorio.Agregar(usuario);
//             
//             // Act
//             var resultado = _repositorio.ObtenerPorEmail("test@relations.com");
//             
//             // Assert - Verificar que las notificaciones están incluidas
//             Assert.IsNotNull(resultado);
//             Assert.IsNotNull(resultado.Notificaciones); // Verifica que la relación se carga
//         }
//     }
// }