namespace Dominio;

public class Tarea
{
    
    private string _titulo;
    
    
    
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
    
    
    
}