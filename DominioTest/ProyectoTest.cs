using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Proyecto))]
public class ProyectoTest
{
    private Proyecto p = new Proyecto();
    [TestMethod]
    public void setygetIdProyecto()
    {
        int aSetear = 1234;
        p.idProyecto = aSetear;
        bool resultado = p.idProyecto.Equals(aSetear);
        Assert.IsTrue(resultado);
    }
    // Test for NombreProyecto
    [TestMethod]
    public void setygetNombreProyecto()
    {
        string valorEsperado = "Proyecto A";
        p.nombre = valorEsperado;
        string valorObtenido = p.nombre;

        Assert.AreEqual(valorEsperado, valorObtenido, "El nombre no se estableció o recuperó correctamente.");
    }

    // Test for DescripcionProyecto
    [TestMethod]
    public void setygetDescripcionProyecto()
    {
        string valorEsperado = "Descripción del proyecto A";
        p.descripcion = valorEsperado;
        string valorObtenido = p.descripcion;

        Assert.AreEqual(valorEsperado, valorObtenido, "La DescripcionProyecto no se estableció o recuperó correctamente.");
    }

    // Test para FechaInicioProyecto
    [TestMethod]
    public void setygetFechaInicioProyecto()
    {
        DateTime valorEsperado = new DateTime(2023, 1, 1);
        p.fechaInicio = valorEsperado;
        DateTime valorObtenido = p.fechaInicio;

        Assert.AreEqual(valorEsperado, valorObtenido, "La FechaInicioProyecto no se estableció o recuperó correctamente.");
    }

    // Test for FechaFinProyecto
    [TestMethod]
    public void setygetFechaFinProyecto()
    {
        DateTime valorEsperado = new DateTime(2023, 12, 31);
        p.fechaFin = valorEsperado;
        DateTime valorObtenido = p.fechaFin;

        Assert.AreEqual(valorEsperado, valorObtenido, "La FechaFinProyecto no se estableció o recuperó correctamente.");
    }
    [TestMethod]
    public void setygetHolguraProyecto()
    {
        // Arrange
        DateTime valorEsperado = new DateTime(2024, 6, 15);

        // Act
        p.holgura = valorEsperado;
        DateTime valorObtenido = p.holgura;

        // Assert
        Assert.AreEqual(valorEsperado, valorObtenido, "La holgura del proyecto no se estableció o recuperó correctamente.");
    }
}