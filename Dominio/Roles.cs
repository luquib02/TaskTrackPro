namespace Dominio;

public class Roles
{
    public int Id { get; set; }
    private List<Usuario> _miembros;
    private Usuario _manager;
    
    public Roles(Usuario manager)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _miembros = new List<Usuario>();
    }

    public Roles()
    { 
        _miembros = new List<Usuario>();
    }
    
    // Propiedades de navegación para EF Core
    public virtual Usuario Manager { get; set; }
    public virtual ICollection<Usuario> MiembrosNavegacion { get; set; } = new List<Usuario>();
    public virtual Proyecto Proyecto { get; set; }
    
    // Propiedades para lógica de negocio (sincronizadas con EF)
    public List<Usuario> Miembros
    {
        get 
        { 
            // Sincronizar con la colección de EF si existe
            if (MiembrosNavegacion?.Any() == true)
            {
                _miembros = MiembrosNavegacion.ToList();
            }
            return _miembros; 
        }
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
                MiembrosNavegacion.Add(usuario); // Sincronizar con EF
            }
        }
    }
    
    public Usuario? BuscarMiembroPorId(int id)
    {
        return Miembros.FirstOrDefault(usuario => usuario.Id == id);
    }
    
    public void QuitarMiembros(List<Usuario> miembros)
    {
        foreach (var miembro in miembros)
        {
            if (Miembros.Contains(miembro))
            {
                Miembros.Remove(miembro);
                MiembrosNavegacion.Remove(miembro); // Sincronizar con EF
            }
        }
    }
    
    public void EstablecerProjectManager(Usuario usuario)
    {
        _manager = usuario ?? throw new ArgumentNullException(nameof(usuario));
        Manager = usuario; // Sincronizar con EF
        
        // Asegurar que el PM también esté en la lista de miembros
        if (!Miembros.Exists(m => m.Id == usuario.Id))
        {
            AgregarMiembro(new List<Usuario> { usuario });
        }
    }
}