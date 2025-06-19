namespace Dominio;
public enum TipoRecurso
{
    HUMANO, SOFTWARE, INFRAESTRUCTURA, OTRO
}
public class Recurso
{
    private string _nombre;
    private string _descripcion;
    private TipoRecurso _tipo;
    private int _cantidad;
    private DateTime? _fechaDisponibleDesde;
    private DateTime? _fechaDisponibleHasta;
    public int IdRecurso { get; set; }
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El nombre del recurso no puede estar vacío");
            }
            _nombre = value;
        }
    }
        
    public string Descripcion
    {
        get => _descripcion;
        set { _descripcion = value; }
    }
        
    public TipoRecurso Tipo
    {
        get => _tipo;
        set { _tipo = value; }
    }

    public int Cantidad
    {
        get => _cantidad;
        set
        {
            asignarCantidad(value);
        }
    }

    public DateTime? FechaDisponibleDesde
    {
        get => _fechaDisponibleDesde;
        set => _fechaDisponibleDesde = value;
    }

    public DateTime? FechaDisponibleHasta
    {
        get => _fechaDisponibleHasta;
        set => _fechaDisponibleHasta = value;
    }

    private void asignarCantidad(int cantidad)
    {
        if (cantidad > 0)
        {
            _cantidad = cantidad;
        }
        else
        {
            throw new ArgumentException("Cantidad de recurso no válida");
        }
    }

    public bool EstaDisponibleEnFecha(DateTime fecha)
    {
        if (!FechaDisponibleDesde.HasValue || !FechaDisponibleHasta.HasValue)
            return true; // Si no tiene fechas definidas, está siempre disponible
            
        return fecha >= FechaDisponibleDesde.Value && fecha <= FechaDisponibleHasta.Value;
    }

    public bool EstaDisponibleEnPeriodo(DateTime fechaInicio, DateTime fechaFin)
    {
        if (!FechaDisponibleDesde.HasValue || !FechaDisponibleHasta.HasValue)
            return true;
            
        return fechaInicio >= FechaDisponibleDesde.Value && fechaFin <= FechaDisponibleHasta.Value;
    }
}