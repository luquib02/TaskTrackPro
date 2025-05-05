
using Dominio;

namespace DominioTest;

[TestClass]

public class UsuarioTest
{
    
    [TestMethod]
    public void Nombre_Usuario_Igual_Ana()
    {
        Usuario uPrueba = new (1234, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Ana", uPrueba.Nombre);
    } 
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Nombre_Vacio()
    {
        Usuario u = new Usuario(1, "", "Pérez", "juan@example.com", new DateTime(2000, 1, 1), "Abcd123@");
    }
    
    [TestMethod]
    public void Apellido_Usuario_Igual_Silva()
    {
        Usuario uPrueba = new (1234, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Silva", uPrueba.Apellido);
    }
    
    [TestMethod]
    public void Email_Usuario_Valido()
    {
        Usuario uPrueba = new (1234, "Ana", "Silva", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("juan@example.com", uPrueba.Email);
    }
    
    
}
