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
    private List<Tarea> _tareasAsignadas;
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
        
    public IReadOnlyCollection<Tarea> TareasAsignadas => _tareasAsignadas.AsReadOnly();

    // Métodos
    public void AsignarTarea(Tarea tarea)
    {
        if (tarea == null)
        {
            throw new ArgumentException("La tarea no puede ser nula");
        }
            
        if (!_tareasAsignadas.Contains(tarea))
        {
            _tareasAsignadas.Add(tarea);
            tarea.AsignarRecurso(this);
        }
    }
        
    public void DesasignarTarea(Tarea tarea)
    {
        if (tarea != null && _tareasAsignadas.Contains(tarea))
        {
            _tareasAsignadas.Remove(tarea);
            tarea.DesasignarRecurso(this);
        }
    }
}

