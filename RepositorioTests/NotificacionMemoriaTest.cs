// using Dominio;
// using Microsoft.VisualStudio.TestTools.UnitTesting;
// using System;
// using System.Linq;
//
// namespace Repositorio.Test
// {
//     [TestClass]
//     public class NotificacionMemoriaTest
//     {
//         private NotificacionMemoria _repositorio;
//         private Notificacion _notificacion1;
//         private Notificacion _notificacion2;
//
//         [TestInitialize]
//         public void Inicializar()
//         {
//             _repositorio = new NotificacionMemoria();
//             _notificacion1 = new Notificacion("Mensaje de prueba 1", DateTime.Now);
//             _notificacion2 = new Notificacion("Mensaje de prueba 2", DateTime.Now.AddMinutes(-30));
//         }
//
//         [TestMethod]
//         public void Agregar_NotificacionValida_RetornaNotificacionConId()
//         {
//             
//             var resultado = _repositorio.Agregar(_notificacion1, 1);
//
//             
//             Assert.AreEqual(1, resultado.idNotificacion);
//             Assert.AreEqual("Mensaje de prueba 1", resultado.Mensaje);
//             Assert.IsFalse(resultado.Estado);
//         }
//
//         [TestMethod]
//         public void Agregar_DosNotificaciones_AsignaIdsConsecutivos()
//         {
//             
//             var resultado1 = _repositorio.Agregar(_notificacion1, 1);
//             var resultado2 = _repositorio.Agregar(_notificacion2, 1);
//
//             
//             Assert.AreEqual(1, resultado1.idNotificacion);
//             Assert.AreEqual(2, resultado2.idNotificacion);
//         }
//
//         [TestMethod]
//         public void Agregar_NotificacionesDiferentesUsuarios_MantieneSeparadas()
//         {
//             
//             _repositorio.Agregar(_notificacion1, 1);
//             _repositorio.Agregar(_notificacion2, 2);
//
//             
//             var notificacionesUsuario1 = _repositorio.ObtenerPorUsuario(1);
//             var notificacionesUsuario2 = _repositorio.ObtenerPorUsuario(2);
//
//             Assert.AreEqual(1, notificacionesUsuario1.Count);
//             Assert.AreEqual(1, notificacionesUsuario2.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_NotificacionExiste_RetornaNotificacion()
//         {
//             var notificacionAgregada = _repositorio.Agregar(_notificacion1, 1);
//             var resultado = _repositorio.ObtenerPorId(notificacionAgregada.idNotificacion);
//             
//             Assert.IsNotNull(resultado);
//             Assert.AreEqual(notificacionAgregada.idNotificacion, resultado.idNotificacion);
//             Assert.AreEqual("Mensaje de prueba 1", resultado.Mensaje);
//         }
//
//         [TestMethod]
//         public void ObtenerPorId_NotificacionNoExiste_RetornaNull()
//         {
//             var resultado = _repositorio.ObtenerPorId(999);
//             
//             Assert.IsNull(resultado);
//         }
//
//         [TestMethod]
//         public void ObtenerPorUsuario_UsuarioConNotificaciones_RetornaListaOrdenada()
//         {
//             var notificacionAntigua = new Notificacion("Notificación antigua", DateTime.Now.AddHours(-2));
//             var notificacionReciente = new Notificacion("Notificación reciente", DateTime.Now);
//
//             _repositorio.Agregar(notificacionAntigua, 1);
//             _repositorio.Agregar(notificacionReciente, 1);
//             
//             var resultado = _repositorio.ObtenerPorUsuario(1);
//             
//             Assert.AreEqual(2, resultado.Count);
//             Assert.IsTrue(resultado[0].Fecha > resultado[1].Fecha);
//         }
//
//         [TestMethod]
//         public void ObtenerPorUsuario_UsuarioSinNotificaciones_RetornaListaVacia()
//         {
//             var resultado = _repositorio.ObtenerPorUsuario(999);
//             
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void ObtenerNoLeidasPorUsuario_ConNotificacionesMezcladas_RetornaSoloNoLeidas()
//         {
//             
//             var notificacion1 = _repositorio.Agregar(_notificacion1, 1);
//             var notificacion2 = _repositorio.Agregar(_notificacion2, 1);
//             
//             // Marcar una como leída
//             _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
//
//             
//             var resultado = _repositorio.ObtenerNoLeidasPorUsuario(1);
//
//             
//             Assert.AreEqual(1, resultado.Count);
//             Assert.AreEqual(notificacion2.idNotificacion, resultado[0].idNotificacion);
//         }
//
//         [TestMethod]
//         public void ObtenerNoLeidasPorUsuario_TodasLeidas_RetornaListaVacia()
//         {
//             
//             var notificacion1 = _repositorio.Agregar(_notificacion1, 1);
//             var notificacion2 = _repositorio.Agregar(_notificacion2, 1);
//             
//             _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
//             _repositorio.MarcarComoLeida(notificacion2.idNotificacion);
//
//             
//             var resultado = _repositorio.ObtenerNoLeidasPorUsuario(1);
//
//             
//             Assert.AreEqual(0, resultado.Count);
//         }
//
//         [TestMethod]
//         public void MarcarComoLeida_NotificacionExiste_CambiaEstado()
//         {
//             
//             var notificacion = _repositorio.Agregar(_notificacion1, 1);
//
//             
//             var resultado = _repositorio.MarcarComoLeida(notificacion.idNotificacion);
//
//             
//             Assert.IsTrue(resultado);
//             var notificacionActualizada = _repositorio.ObtenerPorId(notificacion.idNotificacion);
//             Assert.IsTrue(notificacionActualizada.Estado);
//         }
//
//         [TestMethod]
//         public void MarcarComoLeida_NotificacionNoExiste_RetornaFalse()
//         {
//             
//             var resultado = _repositorio.MarcarComoLeida(999);
//
//             
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void Eliminar_NotificacionExiste_EliminaCorrectamente()
//         {
//             
//             var notificacion = _repositorio.Agregar(_notificacion1, 1);
//
//             
//             var resultado = _repositorio.Eliminar(notificacion.idNotificacion);
//
//             
//             Assert.IsTrue(resultado);
//             Assert.IsNull(_repositorio.ObtenerPorId(notificacion.idNotificacion));
//             Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(1).Count);
//         }
//
//         [TestMethod]
//         public void Eliminar_NotificacionNoExiste_RetornaFalse()
//         {
//             
//             var resultado = _repositorio.Eliminar(999);
//
//             
//             Assert.IsFalse(resultado);
//         }
//
//         [TestMethod]
//         public void Eliminar_NotificacionDeVariosUsuarios_EliminaDeTodasLasAsociaciones()
//         {
//             
//             // Simular que la misma notificación está asociada a múltiples usuarios
//             // (aunque esto normalmente no debería ocurrir)
//             var notificacion = _repositorio.Agregar(_notificacion1, 1);
//             var notificacion2 = _repositorio.Agregar(_notificacion2, 2);
//
//             
//             _repositorio.Eliminar(notificacion.idNotificacion);
//
//             
//             Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(1).Count);
//             Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(2).Count);
//         }
//
//         [TestMethod]
//         public void EliminarTodasPorUsuario_UsuarioConNotificaciones_EliminaTodas()
//         {
//             
//             _repositorio.Agregar(_notificacion1, 1);
//             _repositorio.Agregar(_notificacion2, 1);
//             _repositorio.Agregar(new Notificacion("Otra notificación", DateTime.Now), 2);
//
//             
//             _repositorio.EliminarTodasPorUsuario(1);
//
//             
//             Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(1).Count);
//             Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(2).Count); // No afecta a otros usuarios
//         }
//
//         [TestMethod]
//         public void EliminarTodasPorUsuario_UsuarioSinNotificaciones_NoGeneraError()
//         {
//             _repositorio.EliminarTodasPorUsuario(999);
//
//             
//             Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(999).Count);
//         }
//
//         [TestMethod]
//         public void ContarNoLeidasPorUsuario_ConNotificacionesMezcladas_RetornaConteoCorreto()
//         {
//             
//             var notificacion1 = _repositorio.Agregar(_notificacion1, 1);
//             var notificacion2 = _repositorio.Agregar(_notificacion2, 1);
//             var notificacion3 = _repositorio.Agregar(new Notificacion("Notificación 3", DateTime.Now), 1);
//             
//             _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
//
//             
//             var resultado = _repositorio.ContarNoLeidasPorUsuario(1);
//
//             
//             Assert.AreEqual(2, resultado);
//         }
//
//         [TestMethod]
//         public void ContarNoLeidasPorUsuario_UsuarioSinNotificaciones_RetornaCero()
//         {
//             
//             var resultado = _repositorio.ContarNoLeidasPorUsuario(999);
//
//             
//             Assert.AreEqual(0, resultado);
//         }
//
//         [TestMethod]
//         public void ContarNoLeidasPorUsuario_TodasLeidas_RetornaCero()
//         {
//             
//             var notificacion1 = _repositorio.Agregar(_notificacion1, 1);
//             var notificacion2 = _repositorio.Agregar(_notificacion2, 1);
//             
//             _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
//             _repositorio.MarcarComoLeida(notificacion2.idNotificacion);
//
//             
//             var resultado = _repositorio.ContarNoLeidasPorUsuario(1);
//
//             
//             Assert.AreEqual(0, resultado);
//         }
//
//         [TestMethod]
//         public void NotificacionMemoria_ManejoMultiplesUsuarios_FuncionaCorrectamente()
//         {
//             for (int i = 1; i <= 5; i++)
//             {
//                 var notificacion = new Notificacion($"Notificación para usuario {i}", DateTime.Now);
//                 _repositorio.Agregar(notificacion, i);
//             }
//             for (int i = 1; i <= 5; i++)
//             {
//                 var notificaciones = _repositorio.ObtenerPorUsuario(i);
//                 Assert.AreEqual(1, notificaciones.Count);
//                 Assert.AreEqual($"Notificación para usuario {i}", notificaciones[0].Mensaje);
//             }
//         }
//
//         [TestMethod]
//         public void NotificacionMemoria_GranCantidadNotificaciones_ManejaCorrectamente()
//         {
//             for (int i = 0; i < 100; i++)
//             {
//                 var notificacion = new Notificacion($"Notificación {i}", DateTime.Now.AddMinutes(-i));
//                 _repositorio.Agregar(notificacion, 1);
//             }
//             var resultado = _repositorio.ObtenerPorUsuario(1);
//             
//             Assert.AreEqual(100, resultado.Count);
//             
//             for (int i = 0; i < resultado.Count - 1; i++)
//             {
//                 Assert.IsTrue(resultado[i].Fecha >= resultado[i + 1].Fecha);
//             }
//         }
//     }
// }