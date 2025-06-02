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
    private int cantidad;
    private DateTime fechaVencimiento;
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
}

