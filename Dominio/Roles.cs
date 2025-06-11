namespace Dominio;

public class Roles
{
    public int Id { get; set; }
    
    // ✅ REMOVER CAMPOS PRIVADOS - Solo usar propiedades de EF
    
    public Roles(Usuario manager)
    {
        if (manager == null)
            throw new ArgumentNullException(nameof(manager));
            
        // ✅ USAR SOLO LA PROPIEDAD DE NAVEGACIÓN
        Manager = manager;
        MiembrosNavegacion = new List<Usuario>();
    }

    public Roles()
    { 
        MiembrosNavegacion = new List<Usuario>();
    }
    
    // ✅ PROPIEDADES DE NAVEGACIÓN PARA EF CORE
    public virtual Usuario Manager { get; set; }
    public virtual ICollection<Usuario> MiembrosNavegacion { get; set; } = new List<Usuario>();
    public virtual Proyecto Proyecto { get; set; }
    
    // ✅ PROPIEDAD SINCRONIZADA CON EF
    public ICollection<Usuario> Miembros
    {
        get 
        { 
            // Sincronizar con la colección de EF si existe
            if (MiembrosNavegacion?.Any() == true)
            {
                MiembrosNavegacion = MiembrosNavegacion.ToList();
            }
            return MiembrosNavegacion; 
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
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));
            
        // ✅ USAR SOLO LA PROPIEDAD DE NAVEGACIÓN
        Manager = usuario;
        
        // Asegurar que el PM también esté en la lista de miembros
        if (!Miembros.Any(m => m.Id == usuario.Id))
        {
            AgregarMiembro(new List<Usuario> { usuario });
        }
    }
}