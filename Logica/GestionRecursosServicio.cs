using Dominio;
using Repositorio;

namespace Logica
{
    public class GestionRecursoServicio
    {
        private readonly AsignacionRecursoMemoria _asignacionRepo;
        private readonly RecursoMemoria _recursoRepo;
        private readonly ProyectoMemoria _proyectoRepo;
        private readonly NotificacionServicio _notificacionServicio;
        private readonly UsuarioServicio _usuarioServicio;
        
        public GestionRecursoServicio(
            AsignacionRecursoMemoria asignacionRepo,
            RecursoMemoria recursoRepo,
            ProyectoMemoria proyectoRepo,
            NotificacionServicio notificacionServicio,
            UsuarioServicio usuarioServicio)
        {
            _asignacionRepo = asignacionRepo ?? throw new ArgumentNullException(nameof(asignacionRepo));
            _recursoRepo = recursoRepo ?? throw new ArgumentNullException(nameof(recursoRepo));
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
            _notificacionServicio = notificacionServicio ?? throw new ArgumentNullException(nameof(notificacionServicio));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
        }
        
        public AsignacionRecurso AsignarRecursoATarea(int proyectoId, int tareaId, int recursoId, 
            int cantidadRequerida, DateTime fechaInicio, DateTime fechaFin)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId);
            var tarea = proyecto.Tareas.FirstOrDefault(t => t.Id == tareaId);
            if (tarea == null)
                throw new InvalidOperationException("La tarea no existe en el proyecto.");
                
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            if (recurso == null)
                throw new InvalidOperationException("El recurso no existe.");
            
            // Verificar disponibilidad del recurso en el período
            var conflictos = VerificarDisponibilidadRecurso(recursoId, cantidadRequerida, fechaInicio, fechaFin);
            if (conflictos.Any())
            {
                var primerConflicto = conflictos.First();
                throw new InvalidOperationException(
                    $"El recurso {recurso.Nombre} no tiene suficiente disponibilidad. " +
                    $"Se requieren {cantidadRequerida} unidades pero solo hay {primerConflicto.CantidadDisponible} disponibles.");
            }
            
            // Verificar que el recurso esté disponible en las fechas especificadas
            if (!recurso.EstaDisponibleEnPeriodo(fechaInicio, fechaFin))
            {
                throw new InvalidOperationException(
                    $"El recurso {recurso.Nombre} no está disponible en el período solicitado.");
            }
            
            // Crear la asignación
            var asignacion = new AsignacionRecurso(recurso, tarea, proyecto, cantidadRequerida, fechaInicio, fechaFin);
            
            return _asignacionRepo.Agregar(asignacion);
        }
        
        public List<ConflictoRecurso> VerificarDisponibilidadRecurso(int recursoId, int cantidadRequerida, 
            DateTime fechaInicio, DateTime fechaFin)
        {
            var conflictos = new List<ConflictoRecurso>();
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                return conflictos;
            
            // Obtener todas las asignaciones en el período
            var asignacionesEnPeriodo = _asignacionRepo.ObtenerPorRecursoEnPeriodo(recursoId, fechaInicio, fechaFin);
            
            // Verificar día por día si hay conflictos
            for (var fecha = fechaInicio.Date; fecha <= fechaFin.Date; fecha = fecha.AddDays(1))
            {
                var asignacionesDelDia = asignacionesEnPeriodo
                    .Where(a => a.FechaInicio.Date <= fecha && a.FechaFin.Date >= fecha)
                    .ToList();
                
                var cantidadAsignada = asignacionesDelDia.Sum(a => a.CantidadAsignada);
                var cantidadDisponible = recurso.Cantidad - cantidadAsignada;
                
                if (cantidadDisponible < cantidadRequerida)
                {
                    conflictos.Add(new ConflictoRecurso
                    {
                        Recurso = recurso,
                        AsignacionesEnConflicto = asignacionesDelDia,
                        FechaInicio = fecha,
                        FechaFin = fecha,
                        CantidadRequerida = cantidadRequerida,
                        CantidadDisponible = Math.Max(0, cantidadDisponible),
                        Descripcion = $"Conflicto en {fecha:dd/MM/yyyy}: se requieren {cantidadRequerida} unidades " +
                                    $"pero solo hay {cantidadDisponible} disponibles."
                    });
                }
            }
            
            return conflictos;
        }
        
        public DateTime? CalcularProximaFechaDisponible(int recursoId, int cantidadRequerida, 
            DateTime fechaInicioDeseada, int duracionDias)
        {
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            if (recurso == null || cantidadRequerida > recurso.Cantidad)
                return null;
            
            var fechaBusqueda = fechaInicioDeseada.Date;
            var intentos = 0;
            const int maxIntentos = 365; // Buscar hasta un año en el futuro
            
            while (intentos < maxIntentos)
            {
                var fechaFin = fechaBusqueda.AddDays(duracionDias - 1);
                var conflictos = VerificarDisponibilidadRecurso(recursoId, cantidadRequerida, fechaBusqueda, fechaFin);
                
                if (!conflictos.Any() && recurso.EstaDisponibleEnPeriodo(fechaBusqueda, fechaFin))
                {
                    return fechaBusqueda;
                }
                
                fechaBusqueda = fechaBusqueda.AddDays(1);
                intentos++;
            }
            
            return null;
        }
        
        public List<AsignacionRecurso> ObtenerAsignacionesProyecto(int proyectoId)
        {
            ValidarUsuarioLogueado();
            var proyecto = ObtenerProyectoConPermiso(proyectoId);
            return _asignacionRepo.ObtenerPorProyecto(proyectoId);
        }
        
        public Dictionary<DateTime, Dictionary<int, int>> ObtenerDisponibilidadRecursosProyecto(int proyectoId)
        {
            ValidarUsuarioLogueado();
            var proyecto = ObtenerProyectoConPermiso(proyectoId);
            
            var disponibilidad = new Dictionary<DateTime, Dictionary<int, int>>();
            var asignaciones = _asignacionRepo.ObtenerPorProyecto(proyectoId);
            var recursos = asignaciones.Select(a => a.Recurso).Distinct().ToList();
            
            if (!asignaciones.Any())
                return disponibilidad;
            
            var fechaInicio = asignaciones.Min(a => a.FechaInicio).Date;
            var fechaFin = asignaciones.Max(a => a.FechaFin).Date;
            
            for (var fecha = fechaInicio; fecha <= fechaFin; fecha = fecha.AddDays(1))
            {
                var disponibilidadDia = new Dictionary<int, int>();
                
                foreach (var recurso in recursos)
                {
                    var asignacionesDelDia = asignaciones
                        .Where(a => a.RecursoId == recurso.IdRecurso && 
                                   a.FechaInicio.Date <= fecha && 
                                   a.FechaFin.Date >= fecha)
                        .ToList();
                    
                    var cantidadAsignada = asignacionesDelDia.Sum(a => a.CantidadAsignada);
                    var cantidadDisponible = recurso.Cantidad - cantidadAsignada;
                    
                    disponibilidadDia[recurso.IdRecurso] = cantidadDisponible;
                }
                
                disponibilidad[fecha] = disponibilidadDia;
            }
            
            return disponibilidad;
        }
        
        public void ReasignarRecursosPorConflicto(int proyectoId, int tareaId)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId);
            var tarea = proyecto.Tareas.FirstOrDefault(t => t.Id == tareaId);
            if (tarea == null)
                throw new InvalidOperationException("La tarea no existe en el proyecto.");
            
            var asignacionesTarea = _asignacionRepo.ObtenerPorTarea(tareaId);
            var conflictosEncontrados = false;
            
            foreach (var asignacion in asignacionesTarea)
            {
                var conflictos = VerificarDisponibilidadRecurso(
                    asignacion.RecursoId, 
                    asignacion.CantidadAsignada, 
                    asignacion.FechaInicio, 
                    asignacion.FechaFin);
                
                if (conflictos.Any())
                {
                    conflictosEncontrados = true;
                    
                    // Buscar recursos alternativos del mismo tipo
                    var recursoOriginal = asignacion.Recurso;
                    var recursosAlternativos = _recursoRepo.ObtenerPorTipo(recursoOriginal.Tipo)
                        .Where(r => r.IdRecurso != recursoOriginal.IdRecurso)
                        .ToList();
                    
                    bool reasignado = false;
                    foreach (var recursoAlt in recursosAlternativos)
                    {
                        var conflictosAlt = VerificarDisponibilidadRecurso(
                            recursoAlt.IdRecurso, 
                            asignacion.CantidadAsignada, 
                            asignacion.FechaInicio, 
                            asignacion.FechaFin);
                        
                        if (!conflictosAlt.Any() && recursoAlt.EstaDisponibleEnPeriodo(asignacion.FechaInicio, asignacion.FechaFin))
                        {
                            // Reasignar al recurso alternativo
                            asignacion.Recurso = recursoAlt;
                            asignacion.RecursoId = recursoAlt.IdRecurso;
                            _asignacionRepo.Actualizar(asignacion);
                            
                            _notificacionServicio.NotificarPersonalizada(
                                proyecto.Roles.Manager,
                                $"El recurso '{recursoOriginal.Nombre}' de la tarea '{tarea.Titulo}' " +
                                $"ha sido reasignado a '{recursoAlt.Nombre}' por conflicto de disponibilidad.");
                            
                            reasignado = true;
                            break;
                        }
                    }
                    
                    if (!reasignado)
                    {
                        // No se encontró recurso alternativo, notificar el conflicto
                        _notificacionServicio.NotificarPersonalizada(
                            proyecto.Roles.Manager,
                            $"CONFLICTO: No se pudo reasignar el recurso '{recursoOriginal.Nombre}' " +
                            $"de la tarea '{tarea.Titulo}'. Se requiere intervención manual.");
                    }
                }
            }
            
            if (conflictosEncontrados)
            {
                // Notificar a todos los miembros del proyecto sobre los conflictos
                var mensaje = $"Se detectaron conflictos de recursos en la tarea '{tarea.Titulo}' del proyecto '{proyecto.Nombre}'.";
                foreach (var miembro in proyecto.Roles.Miembros)
                {
                    _notificacionServicio.NotificarPersonalizada(miembro, mensaje);
                }
            }
        }
        
        public void LiberarRecursosDeTarea(int proyectoId, int tareaId)
        {
            ValidarUsuarioLogueado();
            var proyecto = ObtenerProyectoConPermiso(proyectoId);
            
            _asignacionRepo.EliminarPorTarea(tareaId);
        }
        
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
        
        private Proyecto ObtenerProyectoConPermiso(int proyectoId)
        {
            var proyecto = _proyectoRepo.ObtenerPorId(proyectoId);
            
            if (proyecto == null)
                throw new InvalidOperationException("Proyecto no encontrado.");
                
            var usuario = _usuarioServicio.UsuarioLogueado;
            
            if (!usuario.Admin && !proyecto.PuedeModificarTareas(usuario.Id))
                throw new InvalidOperationException("No tiene permisos para gestionar recursos en este proyecto.");
            
            return proyecto;
        }
    }
}