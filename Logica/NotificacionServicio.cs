using Dominio;
using Repositorio;

namespace Logica
{
    public class NotificacionServicio
    {
        private readonly NotificacionMemoria _notificacionRepo;
        private readonly UsuarioServicio _usuarioServicio;
        
        public NotificacionServicio(NotificacionMemoria notificacionRepo, UsuarioServicio usuarioServicio)
        {
            _notificacionRepo = notificacionRepo ?? throw new ArgumentNullException(nameof(notificacionRepo));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
        }
        
        #region Creación de Notificaciones
        
        public void NotificarCambioTareaCritica(Proyecto proyecto, Tarea tarea, string tipoModificacion)
        {
            if (proyecto == null) throw new ArgumentNullException(nameof(proyecto));
            if (tarea == null) throw new ArgumentNullException(nameof(tarea));
            if (string.IsNullOrWhiteSpace(tipoModificacion)) 
                throw new ArgumentException("El tipo de modificación no puede estar vacío.");
            
            string mensaje = $"La tarea crítica '{tarea.Titulo}' en el proyecto '{proyecto.Nombre}' " +
                           $"ha sido {tipoModificacion}. Esto puede afectar la fecha de entrega del proyecto.";
                           
            CrearNotificacionesParaProyecto(proyecto, mensaje);
        }
        
        public void NotificarRetrasoTarea(Proyecto proyecto, Tarea tarea, int diasRetraso)
        {
            if (proyecto == null) throw new ArgumentNullException(nameof(proyecto));
            if (tarea == null) throw new ArgumentNullException(nameof(tarea));
            if (diasRetraso <= 0) throw new ArgumentException("Los días de retraso deben ser mayor a cero.");
            
            string mensaje = $"La tarea '{tarea.Titulo}' en el proyecto '{proyecto.Nombre}' " +
                           $"tiene un retraso de {diasRetraso} días.";
                           
            CrearNotificacionesParaProyecto(proyecto, mensaje);
        }
        
        public void NotificarCambioFechaProyecto(Proyecto proyecto, DateTime nuevaFecha, DateTime fechaAnterior)
        {
            if (proyecto == null) throw new ArgumentNullException(nameof(proyecto));
            
            var diferenciaDias = (nuevaFecha - fechaAnterior).Days;
            string tipoImpacto = diferenciaDias > 0 ? "retrasada" : "adelantada";
            
            string mensaje = $"La fecha de finalización del proyecto '{proyecto.Nombre}' ha sido {tipoImpacto} " +
                           $"en {Math.Abs(diferenciaDias)} días. Nueva fecha: {nuevaFecha:dd/MM/yyyy}";
                           
            CrearNotificacionesParaProyecto(proyecto, mensaje);
        }
        
        public void NotificarNuevoMiembroProyecto(Proyecto proyecto, Usuario nuevoMiembro)
        {
            if (proyecto == null) throw new ArgumentNullException(nameof(proyecto));
            if (nuevoMiembro == null) throw new ArgumentNullException(nameof(nuevoMiembro));
            
            string mensaje = $"{nuevoMiembro.Nombre} {nuevoMiembro.Apellido} ha sido agregado al proyecto '{proyecto.Nombre}'.";
            
            CrearNotificacionesParaProyecto(proyecto, mensaje);
        }
        
        public void NotificarPersonalizada(Usuario usuario, string mensaje)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));
            if (string.IsNullOrWhiteSpace(mensaje)) 
                throw new ArgumentException("El mensaje no puede estar vacío.");
                
            var notificacion = new Notificacion(mensaje, DateTime.Now);
            _notificacionRepo.Agregar(notificacion, usuario.Id);
        }
        
        #endregion
        
        #region Gestión de Notificaciones
        
        public List<Notificacion> ObtenerNotificacionesUsuario(int usuarioId)
        {
            ValidarPermisoVista(usuarioId);
            return _notificacionRepo.ObtenerPorUsuario(usuarioId);
        }
        
        public List<Notificacion> ObtenerNotificacionesNoLeidas(int usuarioId)
        {
            ValidarPermisoVista(usuarioId);
            return _notificacionRepo.ObtenerNoLeidasPorUsuario(usuarioId);
        }
        
        public int ObtenerCantidadNotificacionesNoLeidas(int usuarioId)
        {
            ValidarPermisoVista(usuarioId);
            return _notificacionRepo.ContarNoLeidasPorUsuario(usuarioId);
        }
        
        public void MarcarNotificacionComoLeida(int notificacionId)
        {
            ValidarUsuarioLogueado();
            
            var notificacion = _notificacionRepo.ObtenerPorId(notificacionId);
            if (notificacion == null)
                throw new InvalidOperationException("Notificación no encontrada.");
                
            // Verificar que la notificación pertenece al usuario
            var notificacionesUsuario = _notificacionRepo.ObtenerPorUsuario(_usuarioServicio.UsuarioLogueado.Id);
            if (!notificacionesUsuario.Any(n => n.idNotificacion == notificacionId))
                throw new InvalidOperationException("No tiene permisos para esta notificación.");
                
            _notificacionRepo.MarcarComoLeida(notificacionId);
        }
        
        public void MarcarTodasComoLeidas(int usuarioId)
        {
            ValidarPermisoVista(usuarioId);
            
            var notificacionesNoLeidas = _notificacionRepo.ObtenerNoLeidasPorUsuario(usuarioId);
            foreach (var notificacion in notificacionesNoLeidas)
            {
                _notificacionRepo.MarcarComoLeida(notificacion.idNotificacion);
            }
        }
        
        public void EliminarNotificacion(int notificacionId)
        {
            ValidarUsuarioLogueado();
            
            var notificacion = _notificacionRepo.ObtenerPorId(notificacionId);
            if (notificacion == null)
                throw new InvalidOperationException("Notificación no encontrada.");
                
            // Verificar permisos
            var notificacionesUsuario = _notificacionRepo.ObtenerPorUsuario(_usuarioServicio.UsuarioLogueado.Id);
            if (!notificacionesUsuario.Any(n => n.idNotificacion == notificacionId) && 
                !_usuarioServicio.UsuarioLogueado.Admin)
                throw new InvalidOperationException("No tiene permisos para eliminar esta notificación.");
                
            _notificacionRepo.Eliminar(notificacionId);
        }
        
        public void EliminarTodasLasNotificaciones(int usuarioId)
        {
            ValidarPermisoVista(usuarioId);
            _notificacionRepo.EliminarTodasPorUsuario(usuarioId);
        }
        
        #endregion
        
        #region Métodos Helper
        
        private void CrearNotificacionesParaProyecto(Proyecto proyecto, string mensaje)
        {
            // Notificar al administrador del proyecto
            var notificacionAdmin = new Notificacion(mensaje, DateTime.Now);
            _notificacionRepo.Agregar(notificacionAdmin, proyecto.Roles.Manager.Id);
            
            // Notificar a todos los miembros (evitando duplicar al administrador)
            foreach (var miembro in proyecto.Roles.Miembros)
            {
                if (miembro.Id != proyecto.Roles.Manager.Id)
                {
                    var notificacionMiembro = new Notificacion(mensaje, DateTime.Now);
                    _notificacionRepo.Agregar(notificacionMiembro, miembro.Id);
                }
            }
        }
        
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
        
        private void ValidarPermisoVista(int usuarioId)
        {
            ValidarUsuarioLogueado();
            
            // Un usuario solo puede ver sus propias notificaciones, a menos que sea admin
            if (_usuarioServicio.UsuarioLogueado.Id != usuarioId && !_usuarioServicio.UsuarioLogueado.Admin)
                throw new InvalidOperationException("No tiene permisos para ver estas notificaciones.");
        }
        
        #endregion
    }
}