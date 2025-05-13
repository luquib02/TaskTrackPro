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

    // Constructor principal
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
        Contrasena = contrasena;
        Admin = esAdmin;
    }

    // Constructor sin parámetros para compatibilidad
    public Usuario()
    {
        Admin = false;
    }

    // Métodos para establecer propiedades (mantener compatibilidad)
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
        Contrasena = contrasena;
    }

    public void DarAdmin()
    {
        Admin = true;
    }

    public void QuitarAdmin()
    {
        Admin = false;
    }

    // Métodos de modificación
    public void ModificarContrasena(string nuevaContrasena)
    {
        ValidarLongitudContrasena(nuevaContrasena);
        ValidarRequisitoContrasena(nuevaContrasena);
        Contrasena = nuevaContrasena;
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

    // Métodos de notificaciones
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

    public List<Notificacion> ObtenerNotificacionesNoLeidas()
    {
        return _notificaciones.Where(n => !n.Estado).ToList();
    }

    public void MarcarNotificacionComoLeida(int idNotificacion)
    {
        var notificacion = _notificaciones.FirstOrDefault(n => n.idNotificacion == idNotificacion);
        notificacion?.ActualizarEstado();
    }

    // Métodos de utilidad
    public bool VerificarContrasena(string contrasena)
    {
        // En producción, aquí se compararía el hash
        return Contrasena == contrasena;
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

    // Métodos de validación privados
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
