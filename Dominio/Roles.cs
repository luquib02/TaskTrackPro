namespace Dominio;

public class Roles
{
    public int Id { get; set; }
    private List<Usuario> _miembros;
    private Usuario _projectManager;
    
    public Roles(Usuario manager)
    {
        _projectManager = manager;
        _miembros = new List<Usuario>();
    }

    public Roles()
    { 
        _miembros = new List<Usuario>();
    }
    
    public virtual Usuario ManagerNavegacion { get; set; }
    public virtual ICollection<Usuario> MiembrosNavegacion { get; set; } = new List<Usuario>();
    public virtual Proyecto Proyecto { get; set; }
    
    public Usuario Manager
    {
        get => _projectManager;
        private set => _projectManager = value;
    }
    public List<Usuario> Miembros
    {
        get => _miembros;
    }
    // Métodos para gestionar miembros
    public void AgregarMiembro(List<Usuario> usuarios)
    {
        if (usuarios == null)
        { 
            throw new ArgumentNullException("La lista es invalida");
        }
        foreach (var usuario in usuarios)
{
    if (usuario == null)
    {
        throw new ArgumentNullException(nameof(usuario), "Un usuario en la lista no puede ser nulo.");
    }
    if (!Miembros.Contains(usuario))
    {
        Miembros.Add(usuario);
    }
}
    }
    
    public Usuario? BuscarMiembroPorId(int id)
    {
        return Miembros.FirstOrDefault(usuario => usuario.Id == id); // no encuentra = 0
    }
    
    
    
    public void QuitarMiembros(List<Usuario> miembros)
    {
        foreach (var miembro in miembros)
        {
            if (Miembros.Contains(miembro))
            {
                Miembros.Remove(miembro);
            }
        }
    }
    
    public void EstablecerProjectManager(Usuario usuario)
    {
        Manager = usuario;
        // Asegurar que el PM también esté en la lista de miembros
        if (!Miembros.Exists(id => id.Id == usuario.Id))
        {
            Miembros.Add(usuario);
        }
    }
}

