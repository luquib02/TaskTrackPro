using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Roles))]
public class NotificacionTest
{
[TestMethod]
public void Notificacion_CrearNotificacion_PropiedadesValidas()
{
    // Arrange
    string titulo = "Nueva notificación";
    DateTime fecha = DateTime.Now;

    // Act
    var notificacion = new Notificacion(titulo, fecha);

    // Assert
    Assert.AreEqual(titulo, notificacion.Mensaje, "El título no se asignó correctamente.");
    Assert.AreEqual(fecha, notificacion.Fecha, "La fecha no se asignó correctamente.");
}

[TestMethod]
[ExpectedException(typeof(ArgumentException))]
public void Notificacion_CrearNotificacion_FaltaTitulo_LanzaExcepcion()
{
    // Act
    var notificacion = new Notificacion("",  DateTime.Now);
}

[TestMethod]
[ExpectedException(typeof(ArgumentException))]
public void Notificacion_CrearNotificacion_FechaInvalida_LanzaExcepcion()
{
    // Act
    var notificacion = new Notificacion("Título válido", DateTime.Now.AddDays(1));
}

}