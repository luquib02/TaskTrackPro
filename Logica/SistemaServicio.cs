using Dominio;
using Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logica
{
    public class SistemaServicio
    {
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoServicio _proyectoServicio;
        private readonly RecursoServicio _recursoServicio;
        private readonly TareaServicio _tareaServicio;
        private readonly NotificacionServicio _notificacionServicio;
        private readonly GestionRecursoServicio _gestionRecursoServicio;
        
        // Buscar el constructor y agregar el nuevo parámetro:
        public SistemaServicio(
            UsuarioServicio usuarioServicio,
            ProyectoServicio proyectoServicio,
            RecursoServicio recursoServicio,
            TareaServicio tareaServicio,
            NotificacionServicio notificacionServicio,
            GestionRecursoServicio gestionRecursoServicio)  // <- Agregar este parámetro
        {
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
            _proyectoServicio = proyectoServicio ?? throw new ArgumentNullException(nameof(proyectoServicio));
            _recursoServicio = recursoServicio ?? throw new ArgumentNullException(nameof(recursoServicio));
            _tareaServicio = tareaServicio ?? throw new ArgumentNullException(nameof(tareaServicio));
            _notificacionServicio = notificacionServicio ?? throw new ArgumentNullException(nameof(notificacionServicio));
            _gestionRecursoServicio = gestionRecursoServicio ?? throw new ArgumentNullException(nameof(gestionRecursoServicio));  // <- Agregar esta línea
        }
        
        public Usuario? UsuarioLogueado => _usuarioServicio.UsuarioLogueado;
        
        #region Gestión de Sesión
        
        public Usuario Login(string email, string contrasena)
        {
            return _usuarioServicio.Login(email, contrasena);
        }
        
        public void Logout()
        {
            _usuarioServicio.Logout();
        }
        
        #endregion
        
        #region Gestión de Usuarios
        
        public Usuario CrearUsuario(string nombre, string apellido, string email,
            DateTime fechaNacimiento, string contrasena, bool esAdmin = false)
        {
            return _usuarioServicio.CrearUsuario(nombre, apellido, email, fechaNacimiento, contrasena, esAdmin);
        }
        
        public void ActualizarUsuario(int id, string nombre, string apellido, string email)
        {
            _usuarioServicio.ActualizarUsuario(id, nombre, apellido, email);
        }
        
        public void EliminarUsuario(int id)
        {
            _usuarioServicio.EliminarUsuario(id);
        }
        
        public void ModificarPermisoAdmin(int id, bool esAdmin)
        {
            _usuarioServicio.ModificarPermisoAdmin(id, esAdmin);
        }
        
        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            return _usuarioServicio.ObtenerTodosLosUsuarios();
        }
        
        public Usuario ObtenerUsuarioPorId(int id)
        {
            return _usuarioServicio.ObtenerUsuarioPorId(id);
        }
        
        public void CambiarContrasena(int id, string nuevaContrasena)
        {
            _usuarioServicio.CambiarContrasena(id, nuevaContrasena);
        }
        
        public void ActualizarPerfilPropio(string nombre, string apellido, string email)
        {
            _usuarioServicio.ActualizarPerfilPropio(nombre, apellido, email);
        }

        public void CambiarContrasenaPropia(string nuevaContrasena)
        {
            _usuarioServicio.CambiarContrasenaPropia(nuevaContrasena);
        }

        public Usuario ObtenerPerfilPropio()
        {
            return _usuarioServicio.ObtenerPerfilPropio();
        }
        
        public string GenerarContrasenaAleatoria()
        {
            return _usuarioServicio.GenerarContrasenaAleatoria();
        }

        public string ReiniciarContrasena(int usuarioId)
        {
            return _usuarioServicio.ReiniciarContrasena(usuarioId);
        }
        
        #endregion
        
        #region Gestión de Proyectos
        
        public Proyecto CrearProyecto(string nombre, string descripcion, DateTime fechaInicio,
            DateTime fechaFin, List<Usuario> miembros = null, Usuario lider = null)
        {
            var proyecto = _proyectoServicio.CrearProyecto(nombre, descripcion, fechaInicio, fechaFin, miembros, lider);
            
            if (miembros != null && miembros.Any())
            {
                foreach (var miembro in miembros)
                {
                    _notificacionServicio.NotificarNuevoMiembroProyecto(proyecto, miembro);
                }
            }
            
            if (lider != null && lider.Id != UsuarioLogueado.Id)
            {
                _notificacionServicio.NotificarPersonalizada(lider, 
                    $"Has sido asignado como líder del proyecto '{proyecto.Nombre}'.");
            }
            
            return proyecto;
        }
        
        public void ActualizarProyecto(int proyectoId, string nombre, string descripcion,
            DateTime fechaInicio, DateTime fechaFin)
        {
            var proyectoAntes = _proyectoServicio.ObtenerProyecto(proyectoId);
            var fechaFinAnterior = proyectoAntes.FechaFin;
            
            _proyectoServicio.ActualizarProyecto(proyectoId, nombre, descripcion, fechaInicio, fechaFin);
            
            if (fechaFin != fechaFinAnterior)
            {
                var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
                _notificacionServicio.NotificarCambioFechaProyecto(proyecto, fechaFin, fechaFinAnterior);
            }
        }
        
        public void EliminarProyecto(int proyectoId)
        {
            _proyectoServicio.EliminarProyecto(proyectoId);
        }
        
        public Proyecto ObtenerProyecto(int proyectoId)
        {
            return _proyectoServicio.ObtenerProyecto(proyectoId);
        }
        
        public List<Proyecto> ObtenerProyectosUsuario()
        {
            return _proyectoServicio.ObtenerProyectosUsuario();
        }
        
        public List<Proyecto> ObtenerTodosLosProyectos()
        {
            return _proyectoServicio.ObtenerTodosLosProyectos();
        }
        
        public void AgregarMiembrosProyecto(int proyectoId, List<Usuario> nuevosmiembros)
        {
            _proyectoServicio.AgregarMiembros(proyectoId, nuevosmiembros);
            
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            foreach (var miembro in nuevosmiembros)
            {
                _notificacionServicio.NotificarNuevoMiembroProyecto(proyecto, miembro);
            }
        }
        
        public void QuitarMiembrosProyecto(int proyectoId, List<Usuario> miembrosAQuitar)
        {
            try
            {
                _proyectoServicio.QuitarMiembros(proyectoId, miembrosAQuitar);
                
                var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
                foreach (var miembro in miembrosAQuitar)
                {
                    var mensaje = $"Has sido removido del proyecto '{proyecto.Nombre}'.";
                    _notificacionServicio.NotificarPersonalizada(miembro, mensaje);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al quitar miembros del proyecto: {ex.Message}", ex);
            }
        }
        
        public void QuitarMiembroProyecto(int proyectoId, int usuarioId)
        {
            var usuario = _usuarioServicio.ObtenerUsuarioPorId(usuarioId);
            QuitarMiembrosProyecto(proyectoId, new List<Usuario> { usuario });
        }
        
        public void CambiarAdministradorProyecto(int proyectoId, Usuario nuevoAdministrador)
        {
            _proyectoServicio.CambiarAdministrador(proyectoId, nuevoAdministrador);
        }

        public void AsignarLiderProyecto(int proyectoId, Usuario nuevoLider)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var liderAnterior = proyecto.Roles.Lider;
            
            _proyectoServicio.AsignarLider(proyectoId, nuevoLider);
            
            if (nuevoLider.Id != UsuarioLogueado.Id)
            {
                _notificacionServicio.NotificarPersonalizada(nuevoLider,
                    $"Has sido asignado como líder del proyecto '{proyecto.Nombre}'.");
            }
            
            if (liderAnterior != null && liderAnterior.Id != nuevoLider.Id)
            {
                _notificacionServicio.NotificarPersonalizada(liderAnterior,
                    $"Ya no eres el líder del proyecto '{proyecto.Nombre}'.");
            }
        }
        
        public void QuitarLiderProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var liderAnterior = proyecto.Roles.Lider;
            
            _proyectoServicio.QuitarLider(proyectoId);
            
            if (liderAnterior != null && liderAnterior.Id != UsuarioLogueado.Id)
            {
                _notificacionServicio.NotificarPersonalizada(liderAnterior,
                    $"Has sido removido como líder del proyecto '{proyecto.Nombre}'.");
            }
        }
        
        #endregion
        
        #region Gestión de Recursos
        
        // Buscar estos métodos y reemplazarlos:
        public Recurso CrearRecurso(string nombre, string descripcion, TipoRecurso tipo,
            int cantidad = 1, DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            return _recursoServicio.CrearRecurso(nombre, descripcion, tipo, cantidad, fechaDesde, fechaHasta);
        }

        public void ActualizarRecurso(int recursoId, string nombre, string descripcion, TipoRecurso tipo,
            int cantidad, DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            _recursoServicio.ActualizarRecurso(recursoId, nombre, descripcion, tipo, cantidad, fechaDesde, fechaHasta);
        }
        
        public void EliminarRecurso(int recursoId)
        {
            _recursoServicio.EliminarRecurso(recursoId);
        }
        
        public Recurso ObtenerRecurso(int recursoId)
        {
            return _recursoServicio.ObtenerRecurso(recursoId);
        }
        
        public List<Recurso> ObtenerTodosLosRecursos()
        {
            return _recursoServicio.ObtenerTodosLosRecursos();
        }
        
        public List<Recurso> ObtenerRecursosPorTipo(TipoRecurso tipo)
        {
            return _recursoServicio.ObtenerRecursosPorTipo(tipo);
        }
        
        public List<Recurso> BuscarRecursosPorNombre(string nombre)
        {
            return _recursoServicio.BuscarRecursosPorNombre(nombre);
        }
        
        // Agregar después del método DesasignarRecursosTarea:
        public AsignacionRecurso AsignarRecursoATareaConFechas(int proyectoId, int tareaId, int recursoId,
            int cantidadRequerida, DateTime fechaInicio, DateTime fechaFin)
        {
            return _gestionRecursoServicio.AsignarRecursoATarea(proyectoId, tareaId, recursoId,
                cantidadRequerida, fechaInicio, fechaFin);
        }

        public List<ConflictoRecurso> VerificarDisponibilidadRecurso(int recursoId, int cantidadRequerida,
            DateTime fechaInicio, DateTime fechaFin)
        {
            return _gestionRecursoServicio.VerificarDisponibilidadRecurso(recursoId, cantidadRequerida,
                fechaInicio, fechaFin);
        }

        public DateTime? CalcularProximaFechaDisponibleRecurso(int recursoId, int cantidadRequerida,
            DateTime fechaInicioDeseada, int duracionDias)
        {
            return _gestionRecursoServicio.CalcularProximaFechaDisponible(recursoId, cantidadRequerida,
                fechaInicioDeseada, duracionDias);
        }

        public List<AsignacionRecurso> ObtenerAsignacionesRecursosProyecto(int proyectoId)
        {
            return _gestionRecursoServicio.ObtenerAsignacionesProyecto(proyectoId);
        }

        public Dictionary<DateTime, Dictionary<int, int>> ObtenerDisponibilidadRecursosProyecto(int proyectoId)
        {
            return _gestionRecursoServicio.ObtenerDisponibilidadRecursosProyecto(proyectoId);
        }

        public void ReasignarRecursosPorConflicto(int proyectoId, int tareaId)
        {
            _gestionRecursoServicio.ReasignarRecursosPorConflicto(proyectoId, tareaId);
        }

        public void LiberarRecursosDeTarea(int proyectoId, int tareaId)
        {
            _gestionRecursoServicio.LiberarRecursosDeTarea(proyectoId, tareaId);
        }
        
        #endregion
        
        #region Gestión de Tareas
        
        public Tarea CrearTarea(int proyectoId, string titulo, string descripcion, int duracion,
            DateTime? fechaInicioEstimada = null)
        {
            return _tareaServicio.CrearTarea(proyectoId, titulo, descripcion, duracion, fechaInicioEstimada);
        }
        
        public void ActualizarTarea(int proyectoId, Tarea tareaActualizada)
        {
            _tareaServicio.ActualizarTarea(proyectoId, tareaActualizada);
        }
        
        public void MarcarTareaCompletada(int proyectoId, Tarea tarea, DateTime fechaFinalizacion)
        {
            _tareaServicio.MarcarTareaCompletada(proyectoId, tarea, fechaFinalizacion);
        }
        
        public void AgregarDependenciaTarea(int proyectoId, Tarea tarea, Tarea tareaPrevia, Tarea.TipoDependencia tipo)
        {
            _tareaServicio.AgregarDependencia(proyectoId, tarea, tareaPrevia, tipo);
        }
        
        public void AsignarRecursosTarea(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            _tareaServicio.AsignarRecursos(proyectoId, tarea, recursos);
        }
        
        public void DesasignarRecursosTarea(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            _tareaServicio.DesasignarRecursos(proyectoId, tarea, recursos);
        }
        
        public List<Tarea> ObtenerTareasProyecto(int proyectoId)
        {
            return _proyectoServicio.ObtenerTareasProyecto(proyectoId);
        }
        
        #endregion
        
        #region Ruta Crítica y Cálculos
        
        public List<Tarea> CalcularRutaCritica(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            return _tareaServicio.CalcularRutaCritica(proyecto);
        }
        
        public DateTime CalcularFechaFinalizacionProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            return _tareaServicio.CalcularFechaFinalizacionProyecto(proyecto);
        }
        
        public int CalcularHolguraTarea(int proyectoId, Tarea tarea)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            return _tareaServicio.CalcularHolguraTarea(proyecto, tarea);
        }
        
        #endregion
        
        #region Notificaciones
        
        public List<Notificacion> ObtenerNotificacionesUsuario(int usuarioId)
        {
            return _notificacionServicio.ObtenerNotificacionesUsuario(usuarioId);
        }
        
        public List<Notificacion> ObtenerNotificacionesNoLeidas(int usuarioId)
        {
            return _notificacionServicio.ObtenerNotificacionesNoLeidas(usuarioId);
        }
        
        public void MarcarNotificacionComoLeida(int notificacionId)
        {
            _notificacionServicio.MarcarNotificacionComoLeida(notificacionId);
        }
        
        public void MarcarTodasNotificacionesComoLeidas(int usuarioId)
        {
            _notificacionServicio.MarcarTodasComoLeidas(usuarioId);
        }
        
        public void EliminarNotificacion(int notificacionId)
        {
            _notificacionServicio.EliminarNotificacion(notificacionId);
        }
        
        public void EliminarTodasLasNotificaciones(int usuarioId)
        {
            _notificacionServicio.EliminarTodasLasNotificaciones(usuarioId);
        }
        
        public int ObtenerCantidadNotificacionesNoLeidas(int usuarioId)
        {
            return _notificacionServicio.ObtenerCantidadNotificacionesNoLeidas(usuarioId);
        }
        
        #endregion
        
        #region Consultas y Reportes
        
        public EstadisticasProyecto ObtenerEstadisticasProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var rutaCritica = CalcularRutaCritica(proyectoId);
            var fechaFinalizacion = CalcularFechaFinalizacionProyecto(proyectoId);
            
            return new EstadisticasProyecto
            {
                ProyectoId = proyecto.IdProyecto,
                NombreProyecto = proyecto.Nombre,
                TotalTareas = proyecto.Tareas.Count,
                TareasCriticas = rutaCritica.Count,
                FechaFinalizacionEstimada = fechaFinalizacion,
                DiasRestantes = (int)(fechaFinalizacion - DateTime.Today).TotalDays,
                Holgura = proyecto.Holgura,
                TareasCompletadas = proyecto.Tareas.Count(t => t.Estado == Tarea.EstadoTarea.COMPLETADA),
                TareasPendientes = proyecto.Tareas.Count(t => t.Estado == Tarea.EstadoTarea.PENDIENTE),
                TareasEnProgreso = proyecto.Tareas.Count(t => t.Estado == Tarea.EstadoTarea.EN_PROGRESO),
                TareasRetrasadas = proyecto.Tareas.Count(t => t.Estado == Tarea.EstadoTarea.RETRASADA),
                CantidadMiembros = proyecto.Roles.Miembros.Count,
                AdministradorId = proyecto.ObtenerAdministradorId(),
                LiderId = proyecto.ObtenerLiderId()
            };
        }
        
        public List<TareaConHolgura> ObtenerTareasConHolgura(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var rutaCritica = CalcularRutaCritica(proyectoId);
            var tareasConHolgura = new List<TareaConHolgura>();
            
            foreach (var tarea in proyecto.Tareas)
            {
                if (!rutaCritica.Contains(tarea))
                {
                    tareasConHolgura.Add(new TareaConHolgura
                    {
                        Tarea = tarea,
                        Holgura = CalcularHolguraTarea(proyectoId, tarea)
                    });
                }
            }
            
            return tareasConHolgura.OrderByDescending(t => t.Holgura).ToList();
        }
        
        #endregion
    }
    
    public class EstadisticasProyecto
    {
        public int ProyectoId { get; set; }
        public string NombreProyecto { get; set; }
        public int TotalTareas { get; set; }
        public int TareasCriticas { get; set; }
        public int TareasCompletadas { get; set; }
        public int TareasPendientes { get; set; }
        public int TareasEnProgreso { get; set; }
        public int TareasRetrasadas { get; set; }
        public DateTime FechaFinalizacionEstimada { get; set; }
        public int DiasRestantes { get; set; }
        public int Holgura { get; set; }
        public int CantidadMiembros { get; set; }
        public int AdministradorId { get; set; }
        public int LiderId { get; set; }
    }
    
    public class TareaConHolgura
    {
        public Tarea Tarea { get; set; }
        public int Holgura { get; set; }
    }
    
    public class ReporteProyecto
    {
        public Proyecto Proyecto { get; set; }
        public EstadisticasProyecto Estadisticas { get; set; }
        public List<Tarea> RutaCritica { get; set; }
        public List<TareaConHolgura> TareasConHolgura { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public string GeneradoPor { get; set; }
    }
}