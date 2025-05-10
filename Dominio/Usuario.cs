using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Apellido { get; private set; } 
    public string Email { get; private set; }
    public DateTime FechaNacimiento { get; private set; }
    public bool Admin { get; private set; }
    public string Contrasena { get; private set; }
    private readonly List<Notificacion> _notificaciones = new List<Notificacion>();

    public Usuario(int id, bool esAdmin, string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasena)
    {
        ValidarNombre(nombre);
        ValidarApellido(apellido);
        ValidarEmail(email);
        ValidarFechaNacimiento(fechaNacimiento);
        ValidarLongitudContrasena(contrasena);
        ValidarRequisitoContrasena(contrasena);
        
        
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        FechaNacimiento = fechaNacimiento;
        Contrasena = contrasena;
        Admin = esAdmin;
    }

    private void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del Usuario no puede estar vacío.");
    }

    private void ValidarApellido(string apellido)
    {
        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido del Usuario no puede estar vacío.");
    }

    private void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email del Usuario no puede estar vacío.");
        
        string patronEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, patronEmail))
            throw new ArgumentException("El formato del email es inválido.");
    }
    
    private void ValidarFechaNacimiento(DateTime fechaNacimiento)
    {
        if (fechaNacimiento > DateTime.Today)
            throw new ArgumentException("La fecha de nacimiento no puede ser futura.");
    }

    private void ValidarLongitudContrasena(string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
    }

    private void ValidarRequisitoContrasena(string contrasena)
    {
        string patronContrasena = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!.,%*?&])[A-Za-z\d@$!.,%*?&]{8,}$";
        if (!Regex.IsMatch(contrasena, patronContrasena))
            throw new ArgumentException("La contraseña no cumple con los requisitos de seguridad.");
    }
     
}
