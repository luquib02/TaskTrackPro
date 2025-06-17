using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Roles))]
public class RolesTest
{
    private Roles rol;
    private static Usuario usuario0;
    private static Usuario usuario1;
    private static List<Usuario> usuarios;

    [TestInitialize]
    public void InicializarUsuarios()
    {
        usuario0 = new Usuario();
        usuario0.AgregarId(23);
        usuario0.DarAdmin();
        usuario0.AgregarNombre("Ana");
        usuario0.AgregarApellido("Silva");
        usuario0.AgregarEmail("ana@example.com");
        usuario0.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
        usuario0.AgregarContrasena("ZXryt345@");
        
        usuario1 = new Usuario();
        usuario1.AgregarId(1);
        usuario1.AgregarNombre("Juan");
        usuario1.AgregarApellido("Pérez");
        usuario1.AgregarEmail("juan.perez@example.com");
        usuario1.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
        usuario1.AgregarContrasena("SecureP@ssw0rd");

        usuarios = new List<Usuario> { usuario1 };

        // Inicializar el rol aquí para que esté disponible en todos los tests
        rol = new Roles(usuario0);
    }

    [TestMethod]
    public void Rol_AsignarUsuario_UsuarioValido()
    {
        rol.AgregarMiembro(usuarios);

        Assert.AreEqual(usuario1, rol.BuscarMiembroPorId(1), "El usuario no se asignó correctamente al rol.");
    }

    [TestMethod]
    public void Rol_AsignarLider_UsuarioValido()
    {
        rol.AgregarLider(usuario0);
        
        Assert.AreEqual(usuario0, rol.Lider);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Rol_AsignarLider_UsuarioNulo()
    {
        rol.AgregarLider(null);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Rol_AsignarUsuario_Nulo_LanzaExcepcion()
    {
        rol.AgregarMiembro(null);
    }

    [TestMethod]
    public void Rol_PrevenirUsuariosDuplicados()
    {
        rol.AgregarMiembro(usuarios);
        rol.AgregarMiembro(usuarios);
        
        Assert.AreEqual(1, rol.Miembros.Count(m => usuarios.Any(u => u.Id == m.Id)), 
            "El usuario duplicado no fue prevenido correctamente.");
        
        Assert.AreEqual(1, rol.Miembros.Count, 
            "La lista de miembros debería tener exactamente un usuario.");
    }

    [TestMethod]
    public void Rol_QuitarMiembro_UsuarioExistente()
    {
        rol.AgregarMiembro(usuarios);
        bool resultado = rol.QuitarMiembro(1);
        
        Assert.IsTrue(resultado, "Debería retornar true al quitar un miembro existente.");
        Assert.IsFalse(rol.EsMiembroActual(1), "El usuario no debería estar en la lista después de ser removido.");
    }

    [TestMethod]
    public void Rol_QuitarMiembro_UsuarioInexistente()
    {
        bool resultado = rol.QuitarMiembro(999); // ID que no existe
        
        Assert.IsFalse(resultado, "Debería retornar false al intentar quitar un miembro inexistente.");
    }

    [TestMethod]
    public void Rol_EstablecerProjectManager_UsuarioValido()
    {
        Usuario nuevoManager = new Usuario();
        nuevoManager.AgregarId(99);
        nuevoManager.AgregarNombre("Carlos");
        nuevoManager.AgregarApellido("López");
        nuevoManager.AgregarEmail("carlos@example.com");
        nuevoManager.AgregarFechaNacimiento(new DateTime(1985, 5, 15));
        nuevoManager.AgregarContrasena("Manager123@");

        rol.EstablecerProjectManager(nuevoManager);
        
        Assert.AreEqual(nuevoManager, rol.Manager, "El manager no se estableció correctamente.");
        Assert.IsTrue(rol.EsMiembroActual(99), "El manager debería ser agregado automáticamente como miembro.");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Rol_EstablecerProjectManager_UsuarioNulo()
    {
        rol.EstablecerProjectManager(null);
    }

    [TestMethod]
    public void Rol_QuitarMiembros_ListaValida()
    {
        Usuario usuario2 = new Usuario();
        usuario2.AgregarId(2);
        usuario2.AgregarNombre("María");
        usuario2.AgregarApellido("González");
        usuario2.AgregarEmail("maria@example.com");
        usuario2.AgregarFechaNacimiento(new DateTime(1995, 3, 10));
        usuario2.AgregarContrasena("SecurePass@2");

        List<Usuario> nuevosUsuarios = new List<Usuario> { usuario1, usuario2 };
        rol.AgregarMiembro(nuevosUsuarios);
        
        Assert.AreEqual(2, rol.Miembros.Count, "Deberían haberse agregado 2 miembros.");
        
        rol.QuitarMiembros(nuevosUsuarios);
        
        Assert.AreEqual(0, rol.Miembros.Count, "Todos los miembros deberían haber sido removidos.");
    }

    [TestMethod]
    public void Rol_QuitarMiembros_ListaNula()
    {
        rol.AgregarMiembro(usuarios);
        int cantidadInicial = rol.Miembros.Count;
        
        rol.QuitarMiembros(null);
        
        Assert.AreEqual(cantidadInicial, rol.Miembros.Count, "No debería cambiar el número de miembros al pasar null.");
    }

    [TestMethod]
    public void Rol_Constructor_ConManager()
    {
        Roles nuevoRol = new Roles(usuario0);
        
        Assert.AreEqual(usuario0, nuevoRol.Manager, "El manager no se asignó correctamente en el constructor.");
        Assert.IsNotNull(nuevoRol.MiembrosNavegacion, "La lista de miembros debería estar inicializada.");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Rol_Constructor_ConManagerNulo()
    {
        Roles nuevoRol = new Roles(null);
    }

    [TestMethod]
    public void Rol_Constructor_SinParametros()
    {
        Roles nuevoRol = new Roles();
        
        Assert.IsNotNull(nuevoRol.MiembrosNavegacion, "La lista de miembros debería estar inicializada.");
        Assert.AreEqual(0, nuevoRol.Miembros.Count, "La lista de miembros debería estar vacía inicialmente.");
    }
}