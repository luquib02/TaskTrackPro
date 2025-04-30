
using Dominio;

namespace DominioTest;

[TestClass]

public class UsuarioTest
{
    
    [TestMethod]
    public void Nombre_Usuario_Igual_Ana()
    {
        Usuario u_prueba = new (1234, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Ana", u_prueba.Nombre);
    } 
    
    [TestMethod]
    public void Apellido_Usuario_Igual_Silva()
    {
        Usuario u_prueba = new (1234, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Silva", u_prueba.Apellido);
    }
    
    [TestMethod]
    public void Email_Usuario_Valido()
    {
        Usuario u_prueba = new Usuario(1234, "Ana", "Silva", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("juan@example.com", u_prueba.Email);
    }
}
