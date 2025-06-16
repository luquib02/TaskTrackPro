// using Dominio;
//
// namespace Repositorio.Test
// {
//     [TestClass]
//     public class RecursoMemoriaTest
//     {
//         private SqlContext _contexto;
//         private RecursoMemoria _repositorio;
//         private Recurso _recursoTest;
//
//         [TestInitialize]
//         public void Inicializar()
//         {
//             _repositorio = new RecursoMemoria(_contexto);
//             _recursoTest = new Recurso
//             {
//                 Nombre = "Servidor AWS 1",
//                 Descripcion = "Servidor principal de producción",
//                 Tipo = TipoRecurso.INFRAESTRUCTURA
//             };
//         }
//
//         [TestMethod]
//         public void Agregar_CreaNuevoRecurso_RetornaRecursoConId()
//         {
//             var resultado = _repositorio.Agregar(_recursoTest);
//
//             Assert.AreEqual(1, resultado.IdRecurso);
//             Assert.AreEqual("Servidor AWS 1", resultado.Nombre);
//             Assert.AreEqual(TipoRecurso.INFRAESTRUCTURA, resultado.Tipo);
//         }
//
//         [TestMethod]
//         public void Agregar_DosRecursos_AsignaIdsConsecutivos()
//         {
//             var recurso1 = new Recurso { Nombre = "Recurso 1", Tipo = TipoRecurso.HUMANO };
//             var recurso2 = new Recurso { Nombre = "Recurso 2", Tipo = TipoRecurso.SOFTWARE };
//             var resultado1 = _repositorio.Agregar(recurso1);
//             var resultado2 = _repositorio.Agregar(recurso2);
//             Assert.AreEqual(1, resultado1.IdRecurso);
//             Assert.AreEqual(2, resultado2.IdRecurso);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_RecursoExiste_RetornaRecurso()
//         {
//             _repositorio.Agregar(_recursoTest);
//             var resultado = _repositorio.ObtenerPorId(1);
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(1, resultado.IdRecurso);
//             Assert.AreEqual("Servidor AWS 1", resultado.Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_RecursoNoExiste_RetornaNull()
//         {
//             var resultado = _repositorio.ObtenerPorId(999);
//             Assert.IsNull(resultado);
//         }
//
//         [TestMethod]
//         public void ObtenerTodos_ConRecursos_RetornaListaCompleta()
//         {
//             _repositorio.Agregar(_recursoTest);
//             _repositorio.Agregar(new Recurso { Nombre = "Recurso 2", Tipo = TipoRecurso.SOFTWARE });
//             var resultado = _repositorio.ObtenerTodos();
//             Assert.AreEqual(2, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerPorTipo_ExistenRecursos_RetornaRecursosDelTipo()
//         {
//             _repositorio.Agregar(_recursoTest); // INFRAESTRUCTURA
//             _repositorio.Agregar(new Recurso { Nombre = "Recurso Humano", Tipo = TipoRecurso.HUMANO });
//             _repositorio.Agregar(new Recurso { Nombre = "Otro Servidor", Tipo = TipoRecurso.INFRAESTRUCTURA });
//             var infraestructura = _repositorio.ObtenerPorTipo(TipoRecurso.INFRAESTRUCTURA);
//             var humanos = _repositorio.ObtenerPorTipo(TipoRecurso.HUMANO);
//             Assert.AreEqual(2, infraestructura.Count);
//             Assert.AreEqual(1, humanos.Count);
//         }
//
//         [TestMethod]
//         public void Actualizar_RecursoExistente_ActualizaCorrectamente()
//         {
//             var recursoOriginal = _repositorio.Agregar(_recursoTest);
//             recursoOriginal.Nombre = "Servidor AWS Actualizado";
//             recursoOriginal.Descripcion = "Descripción actualizada";
//             var resultado = _repositorio.Actualizar(recursoOriginal);
//             Assert.IsTrue(resultado);
//             var recursoActualizado = _repositorio.ObtenerPorId(1);
//             Assert.AreEqual("Servidor AWS Actualizado", recursoActualizado.Nombre);
//             Assert.AreEqual("Descripción actualizada", recursoActualizado.Descripcion);
//         }
//
//         [TestMethod]
//         public void Eliminar_RecursoExiste_EliminaCorrectamente()
//         {
//             _repositorio.Agregar(_recursoTest);
//             var resultado = _repositorio.Eliminar(1);
//             Assert.IsTrue(resultado);
//             Assert.IsNull(_repositorio.ObtenerPorId(1));
//             Assert.AreEqual(0, _repositorio.ObtenerTodos().Count);
//         }
//
//         [TestMethod]
//         [ExpectedException(typeof(ArgumentException))]
//         public void Agregar_NombreVacio_LanzaExcepcion()
//         {
//             var recurso = new Recurso
//             {
//                 Nombre = "",
//                 Tipo = TipoRecurso.OTRO
//             };
//             _repositorio.Agregar(recurso);
//         }
//     }
// }