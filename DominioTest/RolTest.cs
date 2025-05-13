using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Roles))]
public class RolTest
{
    private Roles rol;
    private static Usuario usuario0;
    private static Usuario usuario1;
    private static List<Usuario> usuarios;

    [TestInitialize]
    public static void InicializarUsuarios()
    {
        // Inicializar usuario0
        usuario0 = new Usuario();
        usuario0.AgregarId(23);
        usuario0.DarAdmin();
        usuario0.AgregarNombre("Ana");
        usuario0.AgregarApellido("Silva");
        usuario0.AgregarEmail("ana@example.com");
        usuario0.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
        usuario0.AgregarContrasena("ZXryt345@");

        // Inicializar usuario1
        usuario1 = new Usuario();
        usuario1.AgregarId(1);
        usuario1.AgregarNombre("Juan");
        usuario1.AgregarApellido("Pérez");
        usuario1.AgregarEmail("juan.perez@example.com");
        usuario1.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
        usuario1.AgregarContrasena("SecureP@ssw0rd");

        usuarios = new List<Usuario> { usuario1 };
    }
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
        // Verificar que no se agregó el mismo usuario más de una vez
        Assert.AreEqual(1, rol.Miembros.Count(m => usuarios.Any(u => u.Id == m.Id)), 
            "El usuario duplicado no fue prevenido correctamente.");
        
        // Verificar que la lista total tiene solo un elemento
        Assert.AreEqual(1, rol.Miembros.Count, 
            "La lista de miembros debería tener exactamente un usuario.");

    }
}

