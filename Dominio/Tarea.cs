namespace Dominio;

public class Tarea
{
    
    private string _titulo;
    private string _descripcion;
    
    
    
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
    
    
}