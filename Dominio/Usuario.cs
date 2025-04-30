namespace Dominio;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public Usuario(int id, string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasena)
    {
        Id = id;
        Nombre = nombre;
    }

    public Usuario() { }
}