namespace Dominio;

public class Proyecto
{
    public int IdProyecto { get; set; }
    private string _nombre;
    private string _descripcion;
    private DateTime _fechaInicio;
    private DateTime _fechaFin;
    private int _holgura;
    private int _administrador;
    private int[] _miemebros;
    private List<Tarea> _tareas = new List<Tarea>();
    public IReadOnlyCollection<Tarea> Tareas => _tareas.AsReadOnly(); // especificamente para leer las tareas desde las demas clases
    public Proyecto()
    {
    }

    public string Descripcion
    {
        get => _descripcion;
        set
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
        set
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
        set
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
        set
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
        get => _administrador;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("El ID del administrador no puede ser menor o igual a 0.");
            }
            _administrador = value;
        }
    }
    public int[] Miembros
    {
        get => _miemebros;
        set
        {
            if (value == null || value.Length == 0)
            {
                throw new ArgumentException("Debe haber al menos un miembro asignado al proyecto.");
            }
            _miemebros = value;
        }
    }
    
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("No se ha establecido el nombre del proyecto.");
            }
            _nombre = value;
        } 
    }
    public void AgregarTarea(Tarea tarea)
    {
        if (tarea == null)
            throw new ArgumentNullException(nameof(tarea));
        // Vincular la tarea con este proyecto
        _tareas.Add(tarea);
    }
}