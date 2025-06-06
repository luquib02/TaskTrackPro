using System.Runtime.InteropServices.JavaScript;

namespace Dominio;

public class Notificacion
{
    public int idNotificacion { get; set; }
    public int idUsuario { get; set; }
    private string? _mensaje;
    private bool _estado;     //false = no leido
    private DateTime _fecha;

    public Notificacion()
    {
        _estado = false;
    }
    public Notificacion(string mensaje, DateTime fecha)
    {
        EstablecerMensaje(mensaje);
        Estado = false;
        EstablecerFecha(fecha);
    }
    public virtual Usuario Usuario { get; set; } // carga usuario cuando lo necesita la EF
    public string Mensaje
    {
        get => _mensaje;
        private set
        {   
            _mensaje = value;
        }
    }

    public void EstablecerMensaje(string mensaje)
    {
        if (!string.IsNullOrEmpty(mensaje))
        {
            Mensaje = mensaje;
        }
        else
        {
            throw new ArgumentException("El mensaje no puede ser vacio.");
        }
    }
    public bool Estado
    {
        get => _estado;
        private set => _estado = value;
    }
    public void ActualizarEstado()
    {
        Estado = true;
    }
    public DateTime Fecha
    {
        get => _fecha;
        private set => _fecha = value;
    }

    public DateTime EstablecerFecha(DateTime fecha)
    {
        if (fecha == default || fecha == null || fecha > DateTime.Now.AddSeconds(1))
        {
            throw new ArgumentException("La notificación tiene una fecha inválida.");
        }
        return Fecha = fecha;
    }
}


