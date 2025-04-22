using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Tarea))]
public class TareaTest
{
    
    private Tarea t = new Tarea();
    t.setDura(1);
    t.setNombre("Tarea 1");
    t.setDesc("Descripción tarea 1");
    
    [TestMethod]
    public void PruebaDuracion()
    {
        int valorObtenido = t.getDura();
        Assert.AreEqual(1, valorObtenido, "El valor no se establecio correctamente");
    }

    [TestMethod]
    public void PruebaNombre()
    {
        string valorObtenido = t.getNombre();
        Assert.AreEqual("Tarea 1", valorObtenido, "El valor no se establecio correctamente");
    }

    [TestMethod]
    public void PruebaDescripcion()
    {
        string valorObtenido = t.getNombre();
        Assert.AreEqual("Descripción tarea 1", valorObtenido, "El valor no se establecio correctamente");
    }
}