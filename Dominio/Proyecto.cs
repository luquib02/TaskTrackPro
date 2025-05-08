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
    private int _administradorId;
    private List<int> _miembrosId;
    private List<Tarea> _tareas;

    
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio, DateTime fechaFin, int holgura,
        int administradorId, List<int> miembros, int idProyecto)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
        Holgura = holgura;
        Administrador = administradorId;
        Miembros = miembros;
        IdProyecto = idProyecto;
    }

    public Proyecto()
    {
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
    public int Administrador
    {
        get => _administradorId;
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("El ID del administrador no puede ser menor o igual a 0.");
            }
            _administradorId = value;
        }
    }
    public List<int> Miembros
    {
        get => _miembrosId;
        private set
        {
            if (value == null || value.Count == 0)
            {
                throw new ArgumentException("Debe haber al menos un miembro asignado al proyecto.");
            }
            _miembrosId = value;
        }
    }
    public List<Tarea> Tareas
    {
        get => _tareas;
        private set => _tareas = value ?? throw new ArgumentException("No puede establecerse tareas vacias.");
    }
    
    
    public void agregarTarea(Tarea tarea)
    {
        Tareas.Add(tarea);
    }

    public void quitarTarea(Tarea tarea)
    {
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
    
    public void ModificarAdministrador(int administrador)
    {
        Administrador = administrador;
    }

    public void AgregarMiembros(List<int> miembrosId)
    {
        if (miembrosId.Any())
        {
            foreach (var miembroId in miembrosId)
            {
                if (!Miembros.Contains(miembroId))
                {
                    Miembros.Add(miembroId);
                }
            }
        }
        else
        {
            throw new ArgumentException("La lista no puede estar vacía. No se modificó nada.");
        }
    }

    public void QuitarMiembros(List<int> miembros)
    {
        foreach (var miembro in miembros)
        {
            if (Miembros.Contains(miembro))
            {
                Miembros.Remove(miembro);
            }
        }
    }
    
     
}