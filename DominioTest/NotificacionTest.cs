using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Notificacion))]
public class NotificacionTest
{
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Notificacion_CrearNotificacion_MensajeVacio_LanzaExcepcion()
    {
        // Act
        DateTime fechaEsperada = DateTime.Now;
        var notificacion = new Notificacion("", fechaEsperada);
    }
    
    [TestMethod]
    public void Notificacion_VerificarFechaCreacion_FechaSeteadaCorrectamente()
    {
        // Arrange
        var fechaEsperada = DateTime.Now;
    
        // Act
        var notificacion = new Notificacion("Notificación activa", fechaEsperada);
    
        // Assert
        Assert.AreEqual(fechaEsperada, notificacion.Fecha, "La fecha de creación no es correcta.");
        Assert.AreEqual("Notificación activa", notificacion.Mensaje, "El mensaje no es correcto.");
    }
}