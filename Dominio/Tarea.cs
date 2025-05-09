namespace Dominio;

public class Tarea
{
    public enum EstadoTarea
    {
        PENDIENTE,
        EN_PROGRESO,
        COMPLETADA,
        RETRASADA,
        CANCELADA
    }
    private string _titulo;
    private string _descripcion;
    private int _duracion;
    private DateTime _fechaInicioEstimada;
    private readonly List<Recurso> _recursosAsignados = new List<Recurso>();
    private readonly List<Tarea> _dependencias = new List<Tarea>();
    public string Titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El título no puede estar vacío");
            }
            _titulo = value;
        }
    }
    public string Descripcion
    {
        get => _descripcion;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("La descripción no puede estar vacía");
            }
            _descripcion = value;
        }
    }
    public int Duracion
    {
        get => _duracion;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("La duración no puede ser negativa");
            }
            _duracion = value;
        }
    }
    public EstadoTarea Estado { get; private set; }
    
    public DateTime FechaInicioEstimada
    {
        get => _fechaInicioEstimada;
        set { _fechaInicioEstimada = value; }
    }
    
    public IReadOnlyCollection<Tarea> Dependencias => _dependencias.AsReadOnly();
        
    public void AgregarDependencia(Tarea tareaPrevia)
    {
        if (tareaPrevia == null)
        {
            throw new ArgumentException("La tarea dependiente no puede ser nula");
        }
            
        if (!_dependencias.Contains(tareaPrevia))
        {
            _dependencias.Add(tareaPrevia);
        }
    }
    public void actualizarEstado(EstadoTarea nuevoEstado)
    {
        Estado = nuevoEstado;
    }

    public List<Recurso> RecursosAsignados
    {
        get => _recursosAsignados;
    }

    public void AsignarRecurso(Recurso recurso)
    {
        if (recurso == null)
        {
            throw new ArgumentException("El recurso no puede ser nulo");
        }
            
        if (!_recursosAsignados.Contains(recurso))
        {
            _recursosAsignados.Add(recurso);
        }
    }
    public void DesasignarRecurso(Recurso recurso)
    {
        if (recurso == null)
        {
            throw new ArgumentException("El recurso no puede ser nulo");
        }
            
        if (_recursosAsignados.Contains(recurso))
        {
            _recursosAsignados.Remove(recurso);
        }
    }
}
    
    