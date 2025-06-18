// using Dominio;
// namespace DominioTest;
//
//  [TestClass]
//     public class RecursoTest
//     {
//         private Recurso recurso;
//         
//         [TestInitialize]
//         public void Inicializar()
//         {
//             recurso = new Recurso
//             {
//                 Nombre = "Programador Senior",
//                 Descripcion = "Desarrollador con experiencia en .NET",
//                 Tipo = TipoRecurso.HUMANO
//             };
//         }
//         [TestMethod]
//         public void Recurso_EstablecerNombre_NombreValido()
//         {
//             
//             string nuevoNombre = "Desarrollador Frontend";
//             
//             
//             recurso.Nombre = nuevoNombre;
//             
//             
//             Assert.AreEqual(nuevoNombre, recurso.Nombre, "El nombre no se estableció correctamente");
//         }
//         
//         [TestMethod]
//         [ExpectedException(typeof(ArgumentException))]
//         public void Recurso_EstablecerNombre_NombreVacio_LanzaExcepcion()
//         {
//             recurso.Nombre = "";
//         }
//         
//         [TestMethod]
//         public void Recurso_EstablecerTipo_TipoValido()
//         {
//             TipoRecurso nuevoTipo = TipoRecurso.SOFTWARE;
//             recurso.Tipo = nuevoTipo;
//             
//             Assert.AreEqual(nuevoTipo, recurso.Tipo, "El tipo no se estableció correctamente");
//         }
//
//         [TestMethod]
//         public void Recruso_EstablecerFechaVencimientoYCantidadVaLido()
//         {
//             TipoRecurso nuevoTipo = TipoRecurso.HUMANO;
//             recurso.Tipo = nuevoTipo;
//             recurso.FechaVencimiento = new DateTime(2026, 12, 25);
//             recurso.Cantidad = 2;
//         }
//     }