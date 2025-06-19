using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class NotificacionMemoria
    {
        private readonly IDbContextFactory<SqlContext> _contextFactory;

        public NotificacionMemoria(IDbContextFactory<SqlContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public Notificacion Agregar(Notificacion notificacion, int usuarioId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            notificacion.idUsuario = usuarioId;
            contexto.Notificaciones.Add(notificacion);
            contexto.SaveChanges();
            
            return notificacion;
        }

        public Notificacion? ObtenerPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Notificaciones
                .Include(n => n.Usuario)
                .FirstOrDefault(n => n.idNotificacion == id);
        }

        public List<Notificacion> ObtenerPorUsuario(int usuarioId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Notificaciones
                .Include(n => n.Usuario)
                .Where(n => n.idUsuario == usuarioId)
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        public List<Notificacion> ObtenerNoLeidasPorUsuario(int usuarioId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Notificaciones
                .Include(n => n.Usuario)
                .Where(n => n.idUsuario == usuarioId && !n.Estado)
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        public bool MarcarComoLeida(int notificacionId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var notificacion = contexto.Notificaciones.Find(notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            notificacion.ActualizarEstado();
            contexto.SaveChanges();
            return true;
        }

        public bool Eliminar(int notificacionId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var notificacion = contexto.Notificaciones.Find(notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            contexto.Notificaciones.Remove(notificacion);
            contexto.SaveChanges();
            
            return true;
        }

        public void EliminarTodasPorUsuario(int usuarioId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var notificaciones = contexto.Notificaciones
                .Where(n => n.idUsuario == usuarioId)
                .ToList();
            
            contexto.Notificaciones.RemoveRange(notificaciones);
            contexto.SaveChanges();
        }

        public int ContarNoLeidasPorUsuario(int usuarioId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Notificaciones
                .Count(n => n.idUsuario == usuarioId && !n.Estado);
        }
    }
}