using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Proyecto))]
public class ProyectoTest
{
    private Proyecto p = new Proyecto();
    [TestMethod]
    public void METHOD()
    {
        int aSetear = 1234;
        p.setIdProyecto(aSetear);
        bool resultado = p.getIdProyecto().equals(aSetear);
        Assert.IsTrue(resultado);
    }
}