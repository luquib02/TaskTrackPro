namespace Dominio;

public class Tarea
{
    
    private string _titulo;
    private string _descripcion;
    private int _duracion;
    private DateTime _fechaInicioEstimada;
    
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
    
    
}
    
    public enum EstadoTarea
    {
    PENDIENTE,
    EN_PROGRESO,
    COMPLETADA,
    RETRASADA,
    CANCELADA
    }