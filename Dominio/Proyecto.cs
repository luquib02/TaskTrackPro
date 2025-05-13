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
    private Roles _miembros;
    private List<Tarea> _tareas = new List<Tarea>();
    
    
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

    public Roles Roles
    {
        get => _miembros;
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
}