using System.Text.RegularExpressions;
using BCrypt.Net;

namespace Dominio;

public class Usuario
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Email { get; private set; }
    public DateTime FechaNacimiento { get; private set; }
    public bool Admin { get; private set; }
    public string Contrasena { get; private set; } // Ahora almacenará el hash, no el texto plano
    
    private List<Notificacion> _notificaciones = new List<Notificacion>();
    
    public Usuario(int id, bool esAdmin, string nombre, string apellido, string email, 
                   DateTime fechaNacimiento, string contrasena)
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
        // Hashear la contraseña antes de almacenarla
        Contrasena = HashearContrasena(contrasena);
        Admin = esAdmin;
    }
    
    public Usuario()
    {
        Admin = false;
    }
    
    public void AgregarId(int id)
    {
        Id = id;
    }

    public void AgregarNombre(string nombre)
    {
        ValidarNombre(nombre);
        Nombre = nombre;
    }

    public void AgregarApellido(string apellido)
    {
        ValidarApellido(apellido);
        Apellido = apellido;
    }

    public void AgregarEmail(string email)
    {
        ValidarEmail(email);
        Email = email;
    }

    public void AgregarFechaNacimiento(DateTime fechaNacimiento)
    {
        ValidarFechaNacimiento(fechaNacimiento);
        FechaNacimiento = fechaNacimiento;
    }

    public void AgregarContrasena(string contrasena)
    {
        ValidarLongitudContrasena(contrasena);
        ValidarRequisitoContrasena(contrasena);
        // Hashear la contraseña antes de almacenarla
        Contrasena = HashearContrasena(contrasena);
    }

    public void DarAdmin()
    {
        Admin = true;
    }

    public void QuitarAdmin()
    {
        Admin = false;
    }
    
    public void ModificarContrasena(string nuevaContrasena)
    {
        ValidarLongitudContrasena(nuevaContrasena);
        ValidarRequisitoContrasena(nuevaContrasena);
        // Hashear la nueva contraseña antes de almacenarla
        Contrasena = HashearContrasena(nuevaContrasena);
    }

    public void ModificarNombre(string nuevoNombre)
    {
        ValidarNombre(nuevoNombre);
        Nombre = nuevoNombre;
    }

    public void ModificarApellido(string nuevoApellido)
    {
        ValidarApellido(nuevoApellido);
        Apellido = nuevoApellido;
    }

    public void ModificarEmail(string nuevoEmail)
    {
        ValidarEmail(nuevoEmail);
        Email = nuevoEmail;
    }

    public void ModificarPermisoAdmin(bool esAdmin)
    {
        Admin = esAdmin;
    }
    
    public void AgregarNotificacion(Notificacion notificacion)
    {
        if (notificacion == null)
            throw new ArgumentException("La notificación no puede ser nula.");
        
        _notificaciones.Add(notificacion);
    }

    public List<Notificacion> ObtenerNotificaciones()
    {
        return _notificaciones.ToList();
    }

    public List<Notificacion> Notificaciones
    {
        get { return _notificaciones; }
        set { _notificaciones = value; }
    }

    public List<Notificacion> ObtenerNotificacionesNoLeidas()
    {
        return _notificaciones.Where(n => !n.Estado).ToList();
    }

    public void MarcarNotificacionComoLeida(int idNotificacion)
    {
        var notificacion = _notificaciones.FirstOrDefault(n => n.idNotificacion == idNotificacion);
        notificacion?.ActualizarEstado();
    }
    
    /// <summary>
    /// Verifica si la contraseña proporcionada coincide con la contraseña hasheada almacenada
    /// </summary>
    public bool VerificarContrasena(string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena))
            return false;
            
        try
        {
            // BCrypt verifica el texto plano contra el hash almacenado
            return BCrypt.Net.BCrypt.Verify(contrasena, Contrasena);
        }
        catch
        {
            // Si hay algún error (por ejemplo, si el hash está corrupto), retornar false
            return false;
        }
    }
    
    /// <summary>
    /// Hashea una contraseña usando BCrypt
    /// </summary>
    private string HashearContrasena(string contrasena)
    {
        // El segundo parámetro es el "work factor" o costo
        // 12 es un buen balance entre seguridad y rendimiento
        // Puedes aumentarlo para mayor seguridad (pero será más lento)
        return BCrypt.Net.BCrypt.HashPassword(contrasena, 12);
    }
    
    /// <summary>
    /// Método auxiliar para establecer directamente un hash de contraseña
    /// Útil para migraciones o casos especiales
    /// </summary>
    internal void EstablecerHashContrasena(string hashContrasena)
    {
        if (string.IsNullOrWhiteSpace(hashContrasena))
            throw new ArgumentException("El hash de contraseña no puede estar vacío.");
            
        Contrasena = hashContrasena;
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        Usuario otroUsuario = (Usuario)obj;
        return Id == otroUsuario.Id && Email == otroUsuario.Email;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Email);
    }

    public override string ToString()
    {
        return $"{Nombre} {Apellido} ({Email})";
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