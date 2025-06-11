using System.Runtime.InteropServices.ComTypes;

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
    
    public enum TipoDependencia
    {
        FinAInicio = 0,    // FS - La tarea B no puede empezar hasta que termine la tarea A (por defecto)
        InicioAInicio = 1  // SS - La tarea B puede empezar cuando empiece la tarea A
    }

    private int _id;
    public int ProyectoId { get; set; }
    private string _titulo;
    private string _descripcion;
    private int _duracion;
    private DateTime _fechaInicioEstimada;
    private readonly Dictionary<Tarea, TipoDependencia> _tiposDependencias = new Dictionary<Tarea, TipoDependencia>();
    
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

    // Propiedades de navegación para EF Core
    public virtual ICollection<Recurso> RecursosAsignadosNavegacion { get; set; } = new List<Recurso>();
    public virtual ICollection<Tarea> DependenciasNavegacion { get; set; } = new List<Tarea>();
    public virtual Proyecto Proyecto { get; set; }
    
    public int Id
    {
        get => _id;
        set => _id = value;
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
    
    // Propiedad sincronizada para Dependencias
    public IReadOnlyCollection<Tarea> Dependencias
    {
        get
        {
            // Sincronizar con la colección de navegación de EF si existe
            if (DependenciasNavegacion?.Any() == true)
            {
                return DependenciasNavegacion.ToList().AsReadOnly();
            }
            return new List<Tarea>().AsReadOnly();
        }
    }
    
    // Propiedad sincronizada para RecursosAsignados
    public List<Recurso> RecursosAsignados
    {
        get
        {
            // Sincronizar con la colección de navegación de EF si existe
            if (RecursosAsignadosNavegacion?.Any() == true)
            {
                return RecursosAsignadosNavegacion.ToList();
            }
            return new List<Recurso>();
        }
    }
    
    public void AgregarDependencia(Tarea tareaPrevia, TipoDependencia tipo = TipoDependencia.FinAInicio)
    {
        if (tareaPrevia == null)
        {
            throw new ArgumentException("La tarea dependiente no puede ser nula");
        }
        
        if (!DependenciasNavegacion.Contains(tareaPrevia))
        {
            DependenciasNavegacion.Add(tareaPrevia);
            _tiposDependencias[tareaPrevia] = tipo;
        }
        else
        {
            // Si ya existe, actualizar el tipo
            _tiposDependencias[tareaPrevia] = tipo;
        }
    }
    
    public TipoDependencia ObtenerTipoDependencia(Tarea tareaPrevia)
    {
        return _tiposDependencias.ContainsKey(tareaPrevia) 
            ? _tiposDependencias[tareaPrevia] 
            : TipoDependencia.FinAInicio;
    }
    
    public void QuitarDependencia(Tarea tareaPrevia)
    {
        if (tareaPrevia == null)
        {
            throw new ArgumentException("La tarea dependiente no puede ser nula");
        }
        
        if (DependenciasNavegacion.Contains(tareaPrevia))
        {
            DependenciasNavegacion.Remove(tareaPrevia);
            _tiposDependencias.Remove(tareaPrevia);
        }
    }
    
    public void actualizarEstado(EstadoTarea nuevoEstado)
    {
        Estado = nuevoEstado;
    }

    public void AsignarRecurso(Recurso recurso)
    {
        if (recurso == null)
        {
            throw new ArgumentException("El recurso no puede ser nulo");
        }
            
        if (!RecursosAsignadosNavegacion.Contains(recurso))
        {
            RecursosAsignadosNavegacion.Add(recurso);
        }
    }
    
    public void DesasignarRecurso(Recurso recurso)
    {
        if (recurso == null)
        {
            throw new ArgumentException("El recurso no puede ser nulo");
        }
            
        if (RecursosAsignadosNavegacion.Contains(recurso))
        {
            RecursosAsignadosNavegacion.Remove(recurso);
        }
    }
}