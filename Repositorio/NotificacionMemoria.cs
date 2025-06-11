using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class NotificacionMemoria
    {
        private readonly SqlContext _contexto;

        public NotificacionMemoria(SqlContext contexto)
        {
            _contexto = contexto;
        }

        public Notificacion Agregar(Notificacion notificacion, int usuarioId)
        {
            notificacion.idUsuario = usuarioId;
            _contexto.Notificaciones.Add(notificacion);
            _contexto.SaveChanges();
            
            return notificacion;
        }

        public Notificacion ObtenerPorId(int id)
        {
            return _contexto.Notificaciones
                .Include(n => n.Usuario)
                .FirstOrDefault(n => n.idNotificacion == id);
        }

        public List<Notificacion> ObtenerPorUsuario(int usuarioId)
        {
            return _contexto.Notificaciones
                .Include(n => n.Usuario)
                .Where(n => n.idUsuario == usuarioId)
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        public List<Notificacion> ObtenerNoLeidasPorUsuario(int usuarioId)
        {
            return _contexto.Notificaciones
                .Include(n => n.Usuario)
                .Where(n => n.idUsuario == usuarioId && !n.Estado)
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        public bool MarcarComoLeida(int notificacionId)
        {
            var notificacion = _contexto.Notificaciones.Find(notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            notificacion.ActualizarEstado();
            _contexto.SaveChanges();
            return true;
        }

        public bool Eliminar(int notificacionId)
        {
            var notificacion = _contexto.Notificaciones.Find(notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            _contexto.Notificaciones.Remove(notificacion);
            _contexto.SaveChanges();
            
            return true;
        }

        public void EliminarTodasPorUsuario(int usuarioId)
        {
            var notificaciones = _contexto.Notificaciones
                .Where(n => n.idUsuario == usuarioId)
                .ToList();
            
            _contexto.Notificaciones.RemoveRange(notificaciones);
            _contexto.SaveChanges();
        }

        public int ContarNoLeidasPorUsuario(int usuarioId)
        {
            return _contexto.Notificaciones
                .Count(n => n.idUsuario == usuarioId && !n.Estado);
        }
    }
}