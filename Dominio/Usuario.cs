namespace Dominio;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; } 
    public string Email { get; private set; }

    public Usuario(int id, string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del Usuario no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido del Usuario puede estar vacío.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El emial del Usuario puede estar vacío.");
        
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        
    }
    
}
