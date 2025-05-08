using Dominio;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Proyecto))]
public class ProyectoTest
{
    // Instancia de proyecto para realizar las pruebas
    private Proyecto p = new Proyecto();
    
    // Test para idProyecto
    [TestMethod]
    public void SetYGetIdProyecto_DeberiaEstablecerYRecuperarCorrectamente()
    {
        int aSetear = 1234;
        p.IdProyecto = aSetear;
        Assert.AreEqual(aSetear, p.IdProyecto, "El ID del proyecto no se estableció o recuperó correctamente.");
    }

    // Test para nombre
    [TestMethod]
    public void SetYGetNombre_DeberiaEstablecerYRecuperarCorrectamente()
    {
        string valorEsperado = "Proyecto A";
        p.ModificarNombre(valorEsperado);
        Assert.AreEqual(valorEsperado, p.Nombre, "El nombre no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_Vacio_DeberiaLanzarExcepcion()
    {
        p.ModificarNombre(string.Empty); // Valor inválido
    }

    // Test para descripcion
    [TestMethod]
    public void SetYGetDescripcion_DeberiaEstablecerYRecuperarCorrectamente()
    {
        string valorEsperado = "Descripción del proyecto A";
        p.ModificarDescripcion(valorEsperado);
        Assert.AreEqual(valorEsperado, p.Descripcion, "La descripción no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetDescripcion_Nula_DeberiaLanzarExcepcion()
    {
        p.ModificarDescripcion(null); // Valor inválido
    }

    // Test para fechaInicio
    [TestMethod]
    public void SetYGetFechaInicio_DeberiaEstablecerYRecuperarCorrectamente()
    {
        DateTime valorEsperado = new DateTime(2023, 1, 1);
        p.ModificarFechaInicio(valorEsperado);
        Assert.AreEqual(valorEsperado, p.FechaInicio, "La fecha de inicio no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetFechaInicio_Default_DeberiaLanzarExcepcion()
    {
        p.ModificarFechaInicio(default); // Valor inválido
    }

    // Test para fechaFin
    [TestMethod]
    public void SetYGetFechaFin_DeberiaEstablecerYRecuperarCorrectamente()
    {
        p.ModificarFechaInicio(new DateTime(2023, 1, 1));
        DateTime valorEsperado = new DateTime(2023, 12, 31);
        p.ModificarFechaFin(valorEsperado);
        Assert.AreEqual(valorEsperado, p.FechaFin, "La fecha de fin no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetFechaFin_AnteriorAFechaInicio_DeberiaLanzarExcepcion()
    {
        p.ModificarFechaInicio(new DateTime(2023, 1, 1)); 
        p.ModificarFechaFin(new DateTime(2022, 12, 31)); // FechaFin < FechaInicio
    }

    // Test para holgura
    [TestMethod]
    public void SetYGetHolgura_DeberiaEstablecerYRecuperarCorrectamente()
    {
        int valorEsperado = 203;
        p.AgregarHolgura(valorEsperado);
        Assert.AreEqual(valorEsperado, p.Holgura, "La holgura no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetHolgura_Negativa_DeberiaLanzarExcepcion()
    {
        p.AgregarHolgura(-10); // Valor inválido
    }
    
    // Test para administrador
    [TestMethod]
    public void SetYGetAdministrador_DeberiaEstablecerYRecuperarCorrectamente()
    {
        int valorEsperado = 1001;
        p.ModificarAdministrador(valorEsperado);
        Assert.AreEqual(valorEsperado, p.Administrador, "El ID del administrador no corresponde al valor esperado.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetAdministrador_Cero_DeberiaLanzarExcepcion()
    {
        p.ModificarAdministrador(0); // ID inválido
    }

    // Test para miembros
    [TestMethod]
    public void SetYGetMiembros_DeberiaEstablecerYRecuperarCorrectamente()
    {
        var miembrosEsperados = new List<int> { 1001, 1002, 1003 };
        p.AgregarMiembros(miembrosEsperados);
        CollectionAssert.AreEqual(miembrosEsperados, p.Miembros, "La lista de miembros no corresponde a los valores esperados.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetMiembros_Vacios_DeberiaLanzarExcepcion()
    {
        p.AgregarMiembros(new List<int>(Array.Empty<int>())); // Colección vacía
    }

    [TestMethod]
    public void Proyecto_AdministradorDefault_DeberiaSerCero()
    {
        var proyecto = new Proyecto();
        Assert.AreEqual(0, proyecto.Administrador, "El valor por defecto del administrador debería ser 0.");
    }
    
}