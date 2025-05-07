using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Tarea))]
public class TareaTest
{
    
    private Tarea t = new Tarea();
    
    [TestMethod]
    public void PruebaDuracion()
    {
        t.dura = 1;
        int valorObtenido = t.dura;
        Assert.AreEqual(1, valorObtenido, "El valor no se establecio correctamente");
    }

    [TestMethod]
    public void PruebaNombre()
    {
        t.nombre = "Tarea 1";
        string valorObtenido = t.nombre;
        Assert.AreEqual("Tarea 1", valorObtenido, "El valor no se establecio correctamente");
    }

    [TestMethod]
    public void PruebaDescripcion()
    {
        t.descripcion = "Descripción tarea 1";
        string valorObtenido = t.descripcion;
        Assert.AreEqual("Descripción tarea 1", valorObtenido, "El valor no se establecio correctamente");
    }
}