using System.Text.RegularExpressions;

namespace Dominio;

public class Usuario
{
    public int Id { get; private set; }

    public void AgregarId(int id)
    {
        Id = id;
    }
    public string Nombre 
    { 
        get => _nombre;
        private set
        {
            ValidarNombre(value);
            _nombre = value;
        }
    }

    public Usuario()
    {
        Admin = false;
    }
    public string Apellido 
    { 
        get => _apellido;
        private set
        {
            ValidarApellido(value);
            _apellido = value;
        }
    }
    public string Email 
    { 
        get => _email;
        private set
        {
            ValidarEmail(value);
            _email = value;
        }
    }
    public DateTime FechaNacimiento 
    { 
        get => _fechaNacimiento;
        private set
        {
            ValidarFechaNacimiento(value);
            _fechaNacimiento = value;
        }
    }
    public bool Admin { get; private set; }

    public void DarAdmin()
    {
        Admin = true;
    }
    public void QuitarAdmin()
    {
        Admin = false;
    }
    public string Contrasena 
    { 
        get => _contrasena;
        private set
        {
            ValidarLongitudContrasena(value);
            ValidarRequisitoContrasena(value);
            _contrasena = value;
        }
    }

    private string _nombre;
    private string _apellido;
    private string _email;
    private DateTime _fechaNacimiento;
    private string _contrasena;

    private readonly List<Notificacion> _notificaciones = new List<Notificacion>();

    public void AgregarNombre(string nombre)
    {
        Nombre = nombre;
    }

    public void AgregarApellido(string apellido)
    {
        Apellido = apellido;
    }

    public void AgregarEmail(string email)
    {
        Email = email;
    }

    public void AgregarFechaNacimiento(DateTime fechaNacimiento)
    {
        FechaNacimiento = fechaNacimiento;
    }

    public void AgregarContrasena(string contrasena)
    {
        Contrasena = contrasena;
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
