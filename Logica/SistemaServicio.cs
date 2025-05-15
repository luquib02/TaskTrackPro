using Dominio;
using Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Logica
{
    /// <summary>
    /// Servicio principal que coordina todas las operaciones del sistema TaskTrackPro
    /// </summary>
    public class SistemaServicio
    {
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoServicio _proyectoServicio;
        private readonly RecursoServicio _recursoServicio;
        private readonly TareaServicio _tareaServicio;
        private readonly NotificacionServicio _notificacionServicio;
        
        // Repositorios
        private readonly UsuarioMemoria _usuarioRepo;
        private readonly ProyectoMemoria _proyectoRepo;
        private readonly RecursoMemoria _recursoRepo;
        private readonly NotificacionMemoria _notificacionRepo;
        
        public SistemaServicio()
        {
            // Inicializar repositorios
            _usuarioRepo = new UsuarioMemoria();
            _proyectoRepo = new ProyectoMemoria();
            _recursoRepo = new RecursoMemoria();
            _notificacionRepo = new NotificacionMemoria();
            
            // Inicializar servicios
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio, _proyectoRepo);
            _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionServicio, _usuarioServicio, _proyectoRepo);
        }
        
        // Constructor para testing
        public SistemaServicio(UsuarioMemoria usuarioRepo, ProyectoMemoria proyectoRepo,
            RecursoMemoria recursoRepo, NotificacionMemoria notificacionRepo)
        {
            _usuarioRepo = usuarioRepo ?? throw new ArgumentNullException(nameof(usuarioRepo));
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
            _recursoRepo = recursoRepo ?? throw new ArgumentNullException(nameof(recursoRepo));
            _notificacionRepo = notificacionRepo ?? throw new ArgumentNullException(nameof(notificacionRepo));
            
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio, _proyectoRepo);
            _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionServicio, _usuarioServicio, _proyectoRepo);
        }
        
        // Propiedades públicas
        public Usuario UsuarioLogueado => _usuarioServicio.UsuarioLogueado;
        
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
        
        public List<Usuario> BuscarUsuariosPorNombre(string nombre)
        {
            return _usuarioServicio.BuscarUsuariosPorNombre(nombre);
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
            DateTime fechaFin, List<Usuario> miembros = null)
        {
            var proyecto = _proyectoServicio.CrearProyecto(nombre, descripcion, fechaInicio, fechaFin, miembros);
            
            // Notificar a los miembros sobre el nuevo proyecto
            if (miembros != null && miembros.Any())
            {
                foreach (var miembro in miembros)
                {
                    _notificacionServicio.NotificarNuevoMiembroProyecto(proyecto, miembro);
                }
            }
            
            return proyecto;
        }
        
        public void ActualizarProyecto(int proyectoId, string nombre, string descripcion,
            DateTime fechaInicio, DateTime fechaFin)
        {
            var proyectoAntes = _proyectoServicio.ObtenerProyecto(proyectoId);
            var fechaFinAnterior = proyectoAntes.FechaFin;
            
            _proyectoServicio.ActualizarProyecto(proyectoId, nombre, descripcion, fechaInicio, fechaFin);
            
            // Notificar si cambió la fecha de fin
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
            
            // Notificar a los nuevos miembros
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            foreach (var miembro in nuevosmiembros)
            {
                _notificacionServicio.NotificarNuevoMiembroProyecto(proyecto, miembro);
            }
        }
        
        public void QuitarMiembrosProyecto(int proyectoId, List<Usuario> miembrosAQuitar)
        {
            _proyectoServicio.QuitarMiembros(proyectoId, miembrosAQuitar);
        }
        
        public void CambiarAdministradorProyecto(int proyectoId, Usuario nuevoAdministrador)
        {
            _proyectoServicio.CambiarAdministrador(proyectoId, nuevoAdministrador);
        }
        
        #endregion
        
        #region Gestión de Recursos
        
        public Recurso CrearRecurso(string nombre, string descripcion, TipoRecurso tipo)
        {
            return _recursoServicio.CrearRecurso(nombre, descripcion, tipo);
        }
        
        public void ActualizarRecurso(int recursoId, string nombre, string descripcion, TipoRecurso tipo)
        {
            _recursoServicio.ActualizarRecurso(recursoId, nombre, descripcion, tipo);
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
        
        #endregion
        
        #region Gestión de Tareas
        
        public void CrearTarea(int proyectoId, string titulo, string descripcion, int duracion,
            DateTime? fechaInicioEstimada = null)
        {
            _tareaServicio.CrearTarea(proyectoId, titulo, descripcion, duracion, fechaInicioEstimada);
        }
        
        public void ActualizarTarea(int proyectoId, Tarea tareaActualizada)
        {
            _tareaServicio.ActualizarTarea(proyectoId, tareaActualizada);
        }
        
        public void MarcarTareaCompletada(int proyectoId, Tarea tarea, DateTime fechaFinalizacion)
        {
            _tareaServicio.MarcarTareaCompletada(proyectoId, tarea, fechaFinalizacion);
        }
        
        // Método sobrecargado que acepta tipo de dependencia
        public void AgregarDependenciaTarea(int proyectoId, Tarea tarea, Tarea tareaPrevia, Tarea.TipoDependencia tipo)
        {
            _tareaServicio.AgregarDependencia(proyectoId, tarea, tareaPrevia, tipo);
        }
        
        // Método original para mantener compatibilidad (usa FinAInicio por defecto)
        public void AgregarDependenciaTarea(int proyectoId, Tarea tarea, Tarea tareaPrevia)
        {
            _tareaServicio.AgregarDependencia(proyectoId, tarea, tareaPrevia, Tarea.TipoDependencia.FinAInicio);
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
        
        public bool EsTareaCritica(int proyectoId, Tarea tarea)
        {
            var rutaCritica = CalcularRutaCritica(proyectoId);
            return rutaCritica.Contains(tarea);
        }
        
        #endregion
        
        #region Notificaciones
        
        public void CrearNotificacionPersonalizada(Usuario usuario, string mensaje)
        {
            _notificacionServicio.NotificarPersonalizada(usuario, mensaje);
        }
        
        public void NotificarRetrasoTarea(int proyectoId, Tarea tarea, int diasRetraso)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            _notificacionServicio.NotificarRetrasoTarea(proyecto, tarea, diasRetraso);
        }
        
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
                AdministradorId = proyecto.ObtenerAdministradorId()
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
        
        public ReporteProyecto GenerarReporteProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var estadisticas = ObtenerEstadisticasProyecto(proyectoId);
            var rutaCritica = CalcularRutaCritica(proyectoId);
            var tareasConHolgura = ObtenerTareasConHolgura(proyectoId);
            
            return new ReporteProyecto
            {
                Proyecto = proyecto,
                Estadisticas = estadisticas,
                RutaCritica = rutaCritica,
                TareasConHolgura = tareasConHolgura,
                FechaGeneracion = DateTime.Now,
                GeneradoPor = UsuarioLogueado?.ToString() ?? "Sistema"
            };
        }
        
        #endregion
    }
    
    // Clases auxiliares para reportes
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