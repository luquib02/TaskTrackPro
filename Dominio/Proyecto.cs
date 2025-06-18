using Microsoft.VisualBasic;

namespace Dominio;

public class Proyecto
{
    public int IdProyecto { get; set; }
    private string _nombre;
    private string _descripcion;
    private DateTime _fechaInicio;
    private DateTime _fechaFin;
    private int _holgura;
    private Roles _roles;
    private List<Tarea> _tareas = new List<Tarea>();
    
    public virtual Roles Roles 
    { 
        get => _roles; 
        set => _roles = value ?? throw new ArgumentException("Los roles no pueden ser nulos.");
    }
    
    public string Nombre
    {
        get => _nombre;
        private set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("No se ha establecido el nombre del proyecto.");
            }
            _nombre = value;
        } 
    }
    
    public string Descripcion
    {
        get => _descripcion;
        private set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("No se ha establecido la descripción del proyecto.");
            }
            if (value.Length > 400)
            {
                throw new ArgumentException("La descripción no puede exceder los 400 caracteres.");
            }
            _descripcion = value;
        }
    }
    
    public DateTime FechaInicio
    {
        get => _fechaInicio;
        private set
        {
            if (value == default)
            {
                throw new ArgumentException("La fecha de inicio no es válida.");
            }
            if (value.Date < DateTime.Today)
            {
                throw new ArgumentException("La fecha de inicio no puede ser anterior a la fecha actual.");
            }
            _fechaInicio = value;
        }
    }
    
    public DateTime FechaFin
    {
        get => _fechaFin;
        private set
        {
            if (value == default)
            {
                throw new ArgumentException("La fecha de fin no es válida.");
            }
            if (_fechaInicio != default && value < _fechaInicio)
            {
                throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.");
            }
            _fechaFin = value;
        }
    }
    
    public int Holgura
    {
        get => _holgura;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("La holgura no puede ser un valor negativo.");
            }
            _holgura = value;
        }
    }

    public List<Tarea> Tareas
    {
        get => _tareas;
        private set => _tareas = value ?? throw new ArgumentException("No puede establecerse tareas vacias.");
    }
    
    public void agregarTarea(Tarea tarea)
    {
        if (tarea == null)
        {
            throw new ArgumentException("La tarea no puede ser nula.");
        }
        Tareas.Add(tarea);
    }

    public void quitarTarea(Tarea tarea)
    {
        if (tarea == null)
        {
            throw new ArgumentException("La tarea no puede ser nula.");
        }
        Tareas.Remove(tarea);
    }
    
    public void ModificarNombre(string nombre)
    {
        Nombre = nombre;
    }

    public void ModificarDescripcion(string descripcion)
    {
        Descripcion = descripcion;
    }
    
    public void ModificarFechaInicio(DateTime fechaInicio)
    {
        FechaInicio = fechaInicio;
    }
    
    public void ModificarFechaFin(DateTime fechaFin)
    {
        FechaFin = fechaFin;
    }
    
    public void AgregarHolgura(int holgura)
    {
        Holgura += holgura;
    }
    
    public int ObtenerAdministradorId()
    {
        return Roles?.Manager?.Id ?? 0;
    }

    public bool EsAdministrador(int usuarioId)
    {
        return Roles?.Manager?.Id == usuarioId;
    }
    
    public int ObtenerLiderId()
    {
        return Roles?.Lider?.Id ?? 0;
    }
    
    public bool EsLider(int usuarioId)
    {
        return Roles?.Lider?.Id == usuarioId;
    }

    public bool PuedeModificar(int usuarioId)
    {
        return EsAdministrador(usuarioId);
    }
    
    public bool PuedeModificarTareas(int usuarioId)
    {
        return EsAdministrador(usuarioId) || EsLider(usuarioId);
    }

    public bool PuedeLeer(int usuarioId)
    {
        return EsAdministrador(usuarioId) || EsMiembro(usuarioId);
    }
    public List<Usuario> ObtenerTodosLosMiembros()
    {
        var todosLosMiembros = new List<Usuario>();
        
        if (Roles?.Manager != null)
        {
            todosLosMiembros.Add(Roles.Manager);
        }
        
        if (Roles?.MiembrosNavegacion != null)
        {
            var managerId = Roles.Manager?.Id ?? 0;
            var miembrosAdicionales = Roles.MiembrosNavegacion.Where(m => m.Id != managerId);
            todosLosMiembros.AddRange(miembrosAdicionales);
        }
        
        return todosLosMiembros;
    }
    
    public bool EsMiembro(int usuarioId)
    {
        if (Roles?.Manager?.Id == usuarioId)
        {
            return true;
        }
        
        if (Roles?.MiembrosNavegacion != null)
        {
            return Roles.MiembrosNavegacion.Any(m => m.Id == usuarioId);
        }
        
        return false;
    }
}