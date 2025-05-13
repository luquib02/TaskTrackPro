using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repositorio
{
    public class NotificacionMemoria
    {
        private List<Notificacion> _notificaciones;
        private Dictionary<int, List<int>> _notificacionesPorUsuario; // usuarioId -> List<notificacionId>

        public NotificacionMemoria()
        {
            _notificaciones = new List<Notificacion>();
            _notificacionesPorUsuario = new Dictionary<int, List<int>>();
        }

        public Notificacion Agregar(Notificacion notificacion, int usuarioId)
        {
            // Asignar ID
            int nuevoId = _notificaciones.Count > 0 
                ? _notificaciones.Max(n => n.idNotificacion) + 1 
                : 1;
            
            notificacion.idNotificacion = nuevoId;
            _notificaciones.Add(notificacion);
            
            // Asociar con usuario
            if (!_notificacionesPorUsuario.ContainsKey(usuarioId))
            {
                _notificacionesPorUsuario[usuarioId] = new List<int>();
            }
            
            _notificacionesPorUsuario[usuarioId].Add(nuevoId);
            
            return notificacion;
        }

        public Notificacion ObtenerPorId(int id)
        {
            return _notificaciones.FirstOrDefault(n => n.idNotificacion == id);
        }

        public List<Notificacion> ObtenerPorUsuario(int usuarioId)
        {
            if (!_notificacionesPorUsuario.ContainsKey(usuarioId))
            {
                return new List<Notificacion>();
            }

            var idsNotificaciones = _notificacionesPorUsuario[usuarioId];
            return _notificaciones
                .Where(n => idsNotificaciones.Contains(n.idNotificacion))
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        public List<Notificacion> ObtenerNoLeidasPorUsuario(int usuarioId)
        {
            return ObtenerPorUsuario(usuarioId)
                .Where(n => !n.Estado)
                .ToList();
        }

        public bool MarcarComoLeida(int notificacionId)
        {
            var notificacion = ObtenerPorId(notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            notificacion.ActualizarEstado();
            return true;
        }

        public bool Eliminar(int notificacionId)
        {
            var notificacion = _notificaciones.FirstOrDefault(n => n.idNotificacion == notificacionId);
            
            if (notificacion == null)
            {
                return false;
            }
            
            // Eliminar de la lista general
            _notificaciones.Remove(notificacion);
            
            // Eliminar de las asociaciones con usuarios
            foreach (var kvp in _notificacionesPorUsuario)
            {
                kvp.Value.Remove(notificacionId);
            }
            
            return true;
        }

        public void EliminarTodasPorUsuario(int usuarioId)
        {
            if (!_notificacionesPorUsuario.ContainsKey(usuarioId))
            {
                return;
            }

            var idsAEliminar = _notificacionesPorUsuario[usuarioId].ToList();
            
            foreach (var id in idsAEliminar)
            {
                Eliminar(id);
            }
            
            _notificacionesPorUsuario.Remove(usuarioId);
        }

        public int ContarNoLeidasPorUsuario(int usuarioId)
        {
            return ObtenerNoLeidasPorUsuario(usuarioId).Count;
        }
    }
}