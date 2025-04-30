
using Dominio;

namespace DominioTest;

[TestClass]
//[TestSubject(typeof(Usuario))]
public class UsuarioTest
{
    private Usuario u = new Usuario();
    
    [TestMethod]
    public void Nombre_Usuario_Igual_Ana()
    {
        Usuario u_prueba = new (1234, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Ana", u_prueba.Nombre);
    } 
}
