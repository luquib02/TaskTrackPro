namespace Dominio;

public class Roles
{
    public int Id { get; set; }
    
    public Roles(Usuario manager)
    {
        if (manager == null)
            throw new ArgumentNullException(nameof(manager));
            
        Manager = manager;
        MiembrosNavegacion = new List<Usuario>();
    }

    public Roles()
    { 
        MiembrosNavegacion = new List<Usuario>();
    }
    
    public virtual Usuario Manager { get; set; }
    public virtual Usuario Lider { get; private set; }
    public virtual ICollection<Usuario> MiembrosNavegacion { get; set; } = new List<Usuario>();
    public virtual Proyecto Proyecto { get; set; }
    

    public ICollection<Usuario> Miembros => MiembrosNavegacion;

    public void AgregarLider(Usuario lider)
    {
        if (lider == null)
        {
            throw new ArgumentNullException(nameof(lider));
        }
        Lider = lider;
    }
    
    public void QuitarLider()
    {
        Lider = null;
    }

    // En Roles.cs, actualiza el método AgregarMiembro:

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
        
            // Verificar que no sea el Manager (el Manager siempre debe estar en miembros)
            if (usuario.Id == Manager?.Id)
            {
                // Si es el Manager, solo agregarlo si no está
                if (!MiembrosNavegacion.Any(m => m.Id == usuario.Id))
                {
                    MiembrosNavegacion.Add(usuario);
                }
            }
            else
            {
                // Para otros usuarios, verificar que no estén ya
                if (!MiembrosNavegacion.Any(m => m.Id == usuario.Id))
                {
                    MiembrosNavegacion.Add(usuario);
                }
            }
        }
    }
    
    public Usuario? BuscarMiembroPorId(int id)
    {
        return MiembrosNavegacion.FirstOrDefault(usuario => usuario.Id == id);
    }
    public void QuitarMiembros(List<Usuario> miembros)
    {
        if (miembros == null || !miembros.Any())
            return;
    
        foreach (var miembro in miembros)
        {
            var miembroExistente = MiembrosNavegacion.FirstOrDefault(m => m.Id == miembro.Id);
            if (miembroExistente != null)
            {
                MiembrosNavegacion.Remove(miembroExistente);
            }
        }
    }

    public bool QuitarMiembro(int usuarioId)
    {
        var miembro = MiembrosNavegacion.FirstOrDefault(m => m.Id == usuarioId);
        if (miembro != null)
        {
            MiembrosNavegacion.Remove(miembro);
            return true;
        }
        return false;
    }

    public bool EsMiembroActual(int usuarioId)
    {
        return MiembrosNavegacion.Any(m => m.Id == usuarioId);
    }
    
    public void EstablecerProjectManager(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));
            
        Manager = usuario;
        
        if (!MiembrosNavegacion.Any(m => m.Id == usuario.Id))
        {
            MiembrosNavegacion.Add(usuario);
        }
    }
}