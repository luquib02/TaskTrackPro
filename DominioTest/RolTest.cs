using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Roles))]
public class RolTest
{
    private Roles rol;
    private static Usuario usuario0 = new Usuario (23, true, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
    private static Usuario usuario1 = new Usuario(1, false, "Juan", "Pérez", "juan.perez@example.com", new DateTime(1990, 1, 1), "SecureP@ssw0rd");
    private static List<Usuario> usuarios = new List<Usuario> { usuario1 };
    [TestInitialize]
    public void Inicializar()
    {
        rol = new Roles(usuario0);
    }

    [TestMethod]
    public void Rol_AsignarUsuario_UsuarioValido()
    {
        // Act
        rol.AgregarMiembro(usuarios);

        // Assert
        Assert.AreEqual(usuario1, rol.BuscarMiembroPorId(1), "El usuario no se asignó correctamente al rol.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Rol_AsignarUsuario_Nulo_LanzaExcepcion()
    {
        // Act
        rol.AgregarMiembro(null);
    }

    [TestMethod]
    public void Rol_PrevenirUsuariosDuplicados()
    {
        // Act
        rol.AgregarMiembro(usuarios);
        rol.AgregarMiembro(usuarios); // Adding the same user again

        // Assert
        usuarios = rol.Miembros.ToList();
        Assert.AreEqual(1, usuarios.Count(u => usuarios.Count(u2 => u2.Id == u.Id) == 1), "El mismo usuario fue añadido más de una vez.");
    }
}

