using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Proyecto))]
public class ProyectoTest
{
    private Proyecto p = new Proyecto();
    [TestMethod]
    public void set_y_get_idProyecto()
    {
        int aSetear = 1234;
        p.idProyecto = aSetear;
        bool resultado = p.idProyecto.Equals(aSetear);
        Assert.IsTrue(resultado);
    }
    // Test para nombre
    [TestMethod]
    public void set_y_get_nombre()
    {
        string valorEsperado = "Proyecto A";
        p.nombre = valorEsperado;
        string valorObtenido = p.nombre;

        Assert.AreEqual(valorEsperado, valorObtenido, "El nombre no se estableció o recuperó correctamente.");
    }

    // Test para descripcion
    [TestMethod]
    public void set_y_get_descripcion()
    {
        string valorEsperado = "Descripción del proyecto A";
        p.descripcion = valorEsperado;
        string valorObtenido = p.descripcion;

        Assert.AreEqual(valorEsperado, valorObtenido, "La descripción no se estableció o recuperó correctamente.");
    }

    // Test para fechaInicio
    [TestMethod]
    public void set_y_get_fechaInicio()
    {
        DateTime valorEsperado = new DateTime(2023, 1, 1);
        p.fechaInicio = valorEsperado;
        DateTime valorObtenido = p.fechaInicio;

        Assert.AreEqual(valorEsperado, valorObtenido, "La fechaInicio no se estableció o recuperó correctamente.");
    }

    // Test para fechaFin
    [TestMethod]
    public void set_y_get_fechaFin()
    {
        DateTime valorEsperado = new DateTime(2023, 12, 31);
        p.fechaFin = valorEsperado;
        DateTime valorObtenido = p.fechaFin;

        Assert.AreEqual(valorEsperado, valorObtenido, "La fechaFin no se estableció o recuperó correctamente.");
    }
    [TestMethod]
    
    // Test para holugra
    public void set_y_get_holgura()
    {
        DateTime valorEsperado = new DateTime(2024, 6, 15);
        p.holgura = valorEsperado;
        DateTime valorObtenido = p.holgura;
        Assert.AreEqual(valorEsperado, valorObtenido, "La holgura del proyecto no se estableció o recuperó correctamente.");
    }
}