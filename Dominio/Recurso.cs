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
    private DateTime _fechaVencimiento;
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

    public DateTime FechaVencimiento
    {
        get => _fechaVencimiento;
        set
        {
            asignarFechaVencimiento(value);
        }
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

    private void asignarFechaVencimiento(DateTime fecha)
    {
        if (fecha > DateTime.Now && fecha != null)
        {
            _fechaVencimiento = fecha;
        }
        else
        {
            throw new ArgumentException("Fecha de vencimiento inválida, o el recurso expiró.");
        }
    }
}

