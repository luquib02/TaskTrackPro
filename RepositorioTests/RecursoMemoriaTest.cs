// using Dominio;
// using Microsoft.EntityFrameworkCore;
//
// using Repositorio;
//
// namespace RepositorioTests
// {
//     [TestClass]
//     public class RecursoMemoriaTest
//     {
//         private IDbContextFactory<SqlContext> _contextFactory;
//         private RecursoMemoria _repositorio;
//
//         [TestInitialize]
//         public void Inicializar()
//         {
//             var opciones = new DbContextOptionsBuilder<SqlContext>()
//                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
//                 .Options;
//             
//             _contextFactory = new TestDbContextFactory(opciones);
//             _repositorio = new RecursoMemoria(_contextFactory);
//         }
//
//         [TestCleanup]
//         public void Limpiar()
//         {
//             using var contexto = _contextFactory.CreateDbContext();
//             contexto.Database.EnsureDeleted();
//         }
//
//         private Recurso CrearRecursoValido(string nombre = "Recurso Test")
//         {
//             return new Recurso
//             {
//                 Nombre = nombre,
//                 Descripcion = "Descripción de prueba",
//                 Tipo = TipoRecurso.INFRAESTRUCTURA,
//                 Cantidad = 10,
//                 FechaVencimiento = DateTime.Now.AddDays(30)
//             };
//         }
//
//         [TestMethod]
//         public void Agregar_RecursoValido_RetornaRecursoConId()
//         {
//             var recurso = CrearRecursoValido();
//
//             var resultado = _repositorio.Agregar(recurso);
//
//             Assert.IsNotNull(resultado);
//             Assert.IsTrue(resultado.IdRecurso > 0);
//             Assert.AreEqual("Recurso Test", resultado.Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_RecursoExiste_RetornaRecurso()
//         {
//             var recurso = CrearRecursoValido();
//             var agregado = _repositorio.Agregar(recurso);
//
//             var resultado = _repositorio.ObtenerPorId(agregado.IdRecurso);
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(agregado.IdRecurso, resultado.IdRecurso);
//             Assert.AreEqual("Recurso Test", resultado.Nombre);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_RecursoNoExiste_RetornaNull()
//         {
//             var resultado = _repositorio.ObtenerPorId(999);
//
//             Assert.IsNull(resultado);
//         }
//
//         [TestMethod]
//         public void ObtenerTodos_SinRecursos_RetornaListaVacia()
//         {
//             var resultado = _repositorio.ObtenerTodos();
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerTodos_ConVariosRecursos_RetornaTodos()
//         {
//             _repositorio.Agregar(CrearRecursoValido("Recurso 1"));
//             _repositorio.Agregar(CrearRecursoValido("Recurso 2"));
//             _repositorio.Agregar(CrearRecursoValido("Recurso 3"));
//
//             var resultado = _repositorio.ObtenerTodos();
//
//             Assert.AreEqual(3, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerPorTipo_TipoInfraestructura_RetornaRecursosDelTipo()
//         {
//             var infra1 = CrearRecursoValido("Servidor");
//             infra1.Tipo = TipoRecurso.INFRAESTRUCTURA;
//             var software = CrearRecursoValido("App");
//             software.Tipo = TipoRecurso.SOFTWARE;
//             var infra2 = CrearRecursoValido("Router");
//             infra2.Tipo = TipoRecurso.INFRAESTRUCTURA;
//
//             _repositorio.Agregar(infra1);
//             _repositorio.Agregar(software);
//             _repositorio.Agregar(infra2);
//
//             var resultado = _repositorio.ObtenerPorTipo(TipoRecurso.INFRAESTRUCTURA);
//
//             Assert.AreEqual(2, resultado.Count);
//             Assert.IsTrue(resultado.All(r => r.Tipo == TipoRecurso.INFRAESTRUCTURA));
//         }
//
//         [TestMethod]
//         public void ObtenerPorTipo_TipoSinRecursos_RetornaListaVacia()
//         {
//             _repositorio.Agregar(CrearRecursoValido());
//
//             var resultado = _repositorio.ObtenerPorTipo(TipoRecurso.HUMANO);
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerPorTipo_BaseDatosVacia_RetornaListaVacia()
//         {
//             var resultado = _repositorio.ObtenerPorTipo(TipoRecurso.SOFTWARE);
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void Actualizar_RecursoExistente_RetornaTrue()
//         {
//             var recurso = CrearRecursoValido();
//             var agregado = _repositorio.Agregar(recurso);
//             
//             agregado.Nombre = "Nombre Actualizado";
//             agregado.Descripcion = "Descripción Actualizada";
//             agregado.Cantidad = 50;
//
//             var resultado = _repositorio.Actualizar(agregado);
//
//             Assert.IsTrue(resultado);
//             var actualizado = _repositorio.ObtenerPorId(agregado.IdRecurso);
//             Assert.AreEqual("Nombre Actualizado", actualizado.Nombre);
//             Assert.AreEqual("Descripción Actualizada", actualizado.Descripcion);
//             Assert.AreEqual(50, actualizado.Cantidad);
//         }
//
//         [TestMethod]
//         public void Actualizar_RecursoNoExiste_RetornaFalse()
//         {
//             var recursoInexistente = CrearRecursoValido();
//             recursoInexistente.IdRecurso = 999;
//
//             var resultado = _repositorio.Actualizar(recursoInexistente);
//
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void Eliminar_RecursoExistente_RetornaTrue()
//         {
//             var recurso = CrearRecursoValido();
//             var agregado = _repositorio.Agregar(recurso);
//
//             var resultado = _repositorio.Eliminar(agregado.IdRecurso);
//
//             Assert.IsTrue(resultado);
//             Assert.IsNull(_repositorio.ObtenerPorId(agregado.IdRecurso));
//         }
//
//         [TestMethod]
//         public void Eliminar_RecursoNoExiste_RetornaFalse()
//         {
//             var resultado = _repositorio.Eliminar(999);
//
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_NombreExiste_RetornaRecursos()
//         {
//             _repositorio.Agregar(CrearRecursoValido("Servidor AWS"));
//             _repositorio.Agregar(CrearRecursoValido("Servidor Azure"));
//             _repositorio.Agregar(CrearRecursoValido("Base de Datos"));
//
//             var resultado = _repositorio.BuscarPorNombre("Servidor");
//
//             Assert.AreEqual(2, resultado.Count);
//             Assert.IsTrue(resultado.All(r => r.Nombre.Contains("Servidor")));
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_NombreNoExiste_RetornaListaVacia()
//         {
//             _repositorio.Agregar(CrearRecursoValido());
//
//             var resultado = _repositorio.BuscarPorNombre("NoExiste");
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_NombreNulo_RetornaListaVacia()
//         {
//             _repositorio.Agregar(CrearRecursoValido());
//
//             var resultado = _repositorio.BuscarPorNombre(null);
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_NombreVacio_RetornaListaVacia()
//         {
//             _repositorio.Agregar(CrearRecursoValido());
//
//             var resultado = _repositorio.BuscarPorNombre("");
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void BuscarPorNombre_BaseDatosVacia_RetornaListaVacia()
//         {
//             var resultado = _repositorio.BuscarPorNombre("Cualquier");
//
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void Constructor_ConFactoryValido_CreaInstancia()
//         {
//             var repositorio = new RecursoMemoria(_contextFactory);
//
//             Assert.IsNotNull(repositorio);
//         }
//
//         [TestMethod]
//         public void TodosLosTiposRecurso_FuncionanCorrectamente()
//         {
//             var humano = CrearRecursoValido("Desarrollador");
//             humano.Tipo = TipoRecurso.HUMANO;
//             var software = CrearRecursoValido("Visual Studio");
//             software.Tipo = TipoRecurso.SOFTWARE;
//             var infra = CrearRecursoValido("Servidor");
//             infra.Tipo = TipoRecurso.INFRAESTRUCTURA;
//             var otro = CrearRecursoValido("Otro");
//             otro.Tipo = TipoRecurso.OTRO;
//
//             _repositorio.Agregar(humano);
//             _repositorio.Agregar(software);
//             _repositorio.Agregar(infra);
//             _repositorio.Agregar(otro);
//
//             Assert.AreEqual(1, _repositorio.ObtenerPorTipo(TipoRecurso.HUMANO).Count);
//             Assert.AreEqual(1, _repositorio.ObtenerPorTipo(TipoRecurso.SOFTWARE).Count);
//             Assert.AreEqual(1, _repositorio.ObtenerPorTipo(TipoRecurso.INFRAESTRUCTURA).Count);
//             Assert.AreEqual(1, _repositorio.ObtenerPorTipo(TipoRecurso.OTRO).Count);
//         }
//
//         private class TestDbContextFactory : IDbContextFactory<SqlContext>
//         {
//             private readonly DbContextOptions<SqlContext> _opciones;
//
//             public TestDbContextFactory(DbContextOptions<SqlContext> opciones)
//             {
//                 _opciones = opciones;
//             }
//
//             public SqlContext CreateDbContext()
//             {
//                 return new SqlContext(_opciones);
//             }
//         }
//     }
// }