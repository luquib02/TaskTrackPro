using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Roles))]
public class RolTest
{
    private Roles rol;
    private Usuario usuario;
    private Usuario usuario0;
    [TestInitialize]
    public void Inicializar()
    {
        
        // Assuming Rol has a parameterless constructor

        // Creating a sample Usuario instance
        usuario0 = new Usuario(23, true, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        usuario = new Usuario(1, false, "Juan", "Pérez", "juan.perez@example.com", new DateTime(1990, 1, 1), "SecureP@ssw0rd");
        rol = new Roles(usuario);
    }

    [TestMethod]
    public void Rol_AsignarUsuario_UsuarioValido()
    {
        // Act
        rol.AgregarMiembro(usuario);

        // Assert
        Assert.AreEqual(usuario, rol.BuscarMiembroPorId(1), "El usuario no se asignó correctamente al rol.");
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
        rol.AgregarMiembro(usuario);
        rol.AgregarMiembro(usuario); // Adding the same user again

        // Assert
        var usuarios = rol.Miembros.ToList();
        Assert.AreEqual(1, usuarios.Count(u => u.Id == usuario.Id), "El mismo usuario fue añadido más de una vez.");
    }
}

