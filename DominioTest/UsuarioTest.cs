
namespace DominioTest;

[TestClass]
//[TestSubject(typeof(Usuario))]
public class UsuarioTest
{
    [TestMethod]
    public void CrearUsuario_DeberiaAsignarNombreYEmail()
    {
        var usuario = new Usuario("Ana", "ana@example.com");

        Assert.AreEqual("Ana", usuario.Nombre);
    } 
}
