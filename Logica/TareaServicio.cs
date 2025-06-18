using Dominio;
using Repositorio;

namespace Logica
{
    public class TareaServicio
    {
        private readonly ProyectoServicio _proyectoServicio;
        private readonly NotificacionServicio _notificacionServicio;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoMemoria _proyectoRepo;
        private readonly GestionRecursoServicio _gestionRecursoServicio;
        private readonly AsignacionRecursoMemoria _asignacionRepo;
        
        private class TareaInfo
        {
            public Tarea Tarea { get; set; }
            public int EarlyStart { get; set; } 
            public int EarlyFinish { get; set; }
            public int LateStart { get; set; }  
            public int LateFinish { get; set; } 
            public int Holgura { get; set; }    
        }
        
        // Buscar el constructor y reemplazarlo por:
        public TareaServicio(ProyectoMemoria proyectoRepo, ProyectoServicio proyectoServicio, 
            NotificacionServicio notificacionServicio, UsuarioServicio usuarioServicio,
            GestionRecursoServicio gestionRecursoServicio, AsignacionRecursoMemoria asignacionRepo)
        {
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
            _proyectoServicio = proyectoServicio ?? throw new ArgumentNullException(nameof(proyectoServicio));
            _notificacionServicio = notificacionServicio ?? throw new ArgumentNullException(nameof(notificacionServicio));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
            _gestionRecursoServicio = gestionRecursoServicio ?? throw new ArgumentNullException(nameof(gestionRecursoServicio));
            _asignacionRepo = asignacionRepo ?? throw new ArgumentNullException(nameof(asignacionRepo));
        }
        
        public Tarea CrearTarea(int proyectoId, string titulo, string descripcion, int duracion, 
            DateTime? fechaInicioEstimada = null)
        {
            ValidarUsuarioLogueado();
    
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            if (!proyecto.PuedeModificarTareas(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para crear tareas en este proyecto.");
    
            var tarea = new Tarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Duracion = duracion,
                FechaInicioEstimada = fechaInicioEstimada ?? DateTime.Today,
                ProyectoId = proyectoId
            };
            
            var tareaConId = _proyectoServicio.AgregarTarea(proyectoId, tarea);
            RecalcularFechasProyecto(proyectoId);
    
            return tareaConId;
        }
        
        public void ActualizarTarea(int proyectoId, Tarea tareaActualizada)
        {
            ValidarUsuarioLogueado();
            
            if (tareaActualizada == null)
                throw new ArgumentNullException(nameof(tareaActualizada));
                
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            var tareaOriginal = proyecto.Tareas.FirstOrDefault(t => t.Id == tareaActualizada.Id);
            if (tareaOriginal == null)
                throw new InvalidOperationException("La tarea no existe en este proyecto.");
                
            int duracionAnterior = tareaOriginal.Duracion;
            
            var rutaCriticaAntes = CalcularRutaCritica(proyecto);
            bool esTareaCritica = rutaCriticaAntes.Contains(tareaOriginal);
            
            if (esTareaCritica && duracionAnterior != tareaActualizada.Duracion)
            {
                var fechaFinAntes = CalcularFechaFinalizacionProyecto(proyecto);
                proyecto.quitarTarea(tareaOriginal);
                proyecto.agregarTarea(tareaActualizada);
                proyecto.agregarTarea(tareaActualizada);
                _proyectoRepo.Actualizar(proyecto);
                RecalcularFechasProyecto(proyectoId);
                
                var fechaFinDespues = CalcularFechaFinalizacionProyecto(proyecto);
                
                string tipoModificacion = GenerarMensajeModificacionTareaCritica(
                    tareaActualizada, duracionAnterior, fechaFinAntes, fechaFinDespues);
                
                _notificacionServicio.NotificarCambioTareaCritica(proyecto, tareaActualizada, tipoModificacion);
            }
            else
            {
                proyecto.quitarTarea(tareaOriginal);
                proyecto.agregarTarea(tareaActualizada);
                _proyectoRepo.Actualizar(proyecto);
                RecalcularFechasProyecto(proyectoId);
            }
        }
        
        public void MarcarTareaCompletada(int proyectoId, Tarea tarea, DateTime fechaFinalizacion)
        {
            ValidarUsuarioLogueado();

            if (tarea == null)
            {
                throw new ArgumentNullException(nameof(tarea));
            }

            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);

            if (!proyecto.PuedeLeer(_usuarioServicio.UsuarioLogueado.Id))
            {
                throw new InvalidOperationException("No tiene permisos en este proyecto.");
            }

            var rutaCritica = CalcularRutaCritica(proyecto);
            bool esTareaCritica = rutaCritica.Contains(tarea);
            
            var fechaEstimadaFin = tarea.FechaInicioEstimada.AddDays(tarea.Duracion);
            bool hayRetraso = fechaFinalizacion > fechaEstimadaFin;
            int diasRetraso = hayRetraso ? (int)(fechaFinalizacion - fechaEstimadaFin).TotalDays : 0;
            
            tarea.actualizarEstado(Tarea.EstadoTarea.COMPLETADA);
            proyecto.quitarTarea(tarea);
            proyecto.agregarTarea(tarea);
            _proyectoRepo.Actualizar(proyecto);
            
            if (esTareaCritica && hayRetraso)
            {
                _notificacionServicio.NotificarRetrasoTarea(proyecto, tarea, diasRetraso);
            }
            
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void AgregarDependencia(int proyectoId, Tarea tarea, Tarea tareaPrevia, Tarea.TipoDependencia tipo)
        {
            ValidarUsuarioLogueado();
    
            if (tarea == null || tareaPrevia == null)
                throw new ArgumentNullException("Las tareas no pueden ser nulas.");
        
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
    
            if (_usuarioServicio.UsuarioLogueado != null && !proyecto.PuedeModificarTareas(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para modificar tareas en este proyecto.");
    
            if (CreaDependenciaCircular(tarea, tareaPrevia))
                throw new InvalidOperationException("Se detectó una dependencia circular.");
            
            var tareaEnProyecto = proyecto.Tareas.FirstOrDefault(t => t.Id == tarea.Id);
            var tareaPreviaEnProyecto = proyecto.Tareas.FirstOrDefault(t => t.Id == tareaPrevia.Id);
    
            if (tareaEnProyecto == null || tareaPreviaEnProyecto == null)
                throw new InvalidOperationException("Una o ambas tareas no existen en el proyecto.");
            
            tareaEnProyecto.AgregarDependencia(tareaPreviaEnProyecto, tipo);
            
            _proyectoRepo.Actualizar(proyecto);
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void AsignarRecursos(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            ValidarUsuarioLogueado();
    
            if (tarea == null)
                throw new ArgumentNullException(nameof(tarea));
        
            if (recursos == null || recursos.Count == 0)
                throw new ArgumentException("La lista de recursos no puede estar vacía.");
        
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
    
            if (_usuarioServicio.UsuarioLogueado != null && !proyecto.PuedeModificarTareas(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para asignar recursos en este proyecto.");
            
            var tareaEnProyecto = proyecto.Tareas.FirstOrDefault(t => t.Id == tarea.Id);
            if (tareaEnProyecto == null)
                throw new InvalidOperationException("La tarea no existe en el proyecto.");
        
            foreach (var recurso in recursos)
            {
                tareaEnProyecto.AsignarRecurso(recurso);
            }
    
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void DesasignarRecursos(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            ValidarUsuarioLogueado();
    
            if (tarea == null)
                throw new ArgumentNullException(nameof(tarea));
        
            if (recursos == null || recursos.Count == 0)
                throw new ArgumentException("La lista de recursos no puede estar vacía.");
        
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
    
            if (_usuarioServicio.UsuarioLogueado != null && !proyecto.PuedeModificarTareas(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para desasignar recursos en este proyecto.");
            
            var tareaEnProyecto = proyecto.Tareas.FirstOrDefault(t => t.Id == tarea.Id);
            if (tareaEnProyecto == null)
                throw new InvalidOperationException("La tarea no existe en el proyecto.");
        
            foreach (var recurso in recursos)
            {
                tareaEnProyecto.DesasignarRecurso(recurso);
            }
    
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public List<Tarea> CalcularRutaCritica(Proyecto proyecto)
        {
            if (proyecto == null || !proyecto.Tareas.Any())
                return new List<Tarea>();
                
            var tareasInfo = CalcularInfoTareas(proyecto);
            
            return tareasInfo.Values
                           .Where(t => t.Holgura == 0)
                           .Select(t => t.Tarea)
                           .ToList();
        }
        
        public int CalcularHolguraTarea(Proyecto proyecto, Tarea tarea)
        {
            if (proyecto == null || tarea == null || !proyecto.Tareas.Contains(tarea))
                return 0;
                
            var tareasInfo = CalcularInfoTareas(proyecto);
            var tareaInfo = tareasInfo.ContainsKey(tarea) ? tareasInfo[tarea] : null;
            
            return tareaInfo?.Holgura ?? 0;
        }
        
        public DateTime CalcularFechaFinalizacionProyecto(Proyecto proyecto)
        {
            if (proyecto == null || !proyecto.Tareas.Any())
                return proyecto?.FechaInicio ?? DateTime.Today;
                
            var tareasInfo = CalcularInfoTareas(proyecto);
            int duracionTotal = tareasInfo.Values.Max(t => t.EarlyFinish);
            
            return proyecto.FechaInicio.AddDays(duracionTotal);
        }
        
        // Buscar el método CalcularInfoTareas y reemplazarlo completo por:
        private Dictionary<Tarea, TareaInfo> CalcularInfoTareas(Proyecto proyecto)
        {
            var tareasInfo = new Dictionary<Tarea, TareaInfo>();
    
            foreach (var tarea in proyecto.Tareas)
            {
                tareasInfo[tarea] = new TareaInfo { Tarea = tarea };
            }
    
            // Primero calcular sin considerar recursos
            CalcularTiemposMasTempranos(proyecto, tareasInfo);
            CalcularTiemposMasTardios(proyecto, tareasInfo);
    
            // Luego ajustar por disponibilidad de recursos
            AjustarPorDisponibilidadRecursos(proyecto, tareasInfo);
    
            // Recalcular tiempos tardíos después del ajuste
            CalcularTiemposMasTardios(proyecto, tareasInfo);
    
            foreach (var info in tareasInfo.Values)
            {
                info.Holgura = info.LateStart - info.EarlyStart;
            }
    
            return tareasInfo;
        }
        
        // Agregar estos métodos después de CalcularTiemposMasTardios:
private void AjustarPorDisponibilidadRecursos(Proyecto proyecto, Dictionary<Tarea, TareaInfo> tareasInfo)
{
    // Obtener todas las asignaciones del proyecto
    var asignaciones = _asignacionRepo.ObtenerPorProyecto(proyecto.IdProyecto);
    
    foreach (var tareaInfo in tareasInfo.Values.OrderBy(t => t.EarlyStart))
    {
        var tarea = tareaInfo.Tarea;
        var asignacionesTarea = asignaciones.Where(a => a.TareaId == tarea.Id).ToList();
        
        if (!asignacionesTarea.Any())
            continue;
        
        // Calcular fecha de inicio considerando recursos
        var fechaInicioOriginal = proyecto.FechaInicio.AddDays(tareaInfo.EarlyStart);
        var fechaFinOriginal = fechaInicioOriginal.AddDays(tarea.Duracion - 1);
        var fechaInicioAjustada = fechaInicioOriginal;
        
        foreach (var asignacion in asignacionesTarea)
        {
            var conflictos = _gestionRecursoServicio.VerificarDisponibilidadRecurso(
                asignacion.RecursoId,
                asignacion.CantidadAsignada,
                fechaInicioOriginal,
                fechaFinOriginal);
            
            if (conflictos.Any())
            {
                // Buscar próxima fecha disponible
                var proximaFecha = _gestionRecursoServicio.CalcularProximaFechaDisponible(
                    asignacion.RecursoId,
                    asignacion.CantidadAsignada,
                    fechaInicioOriginal,
                    tarea.Duracion);
                
                if (proximaFecha.HasValue && proximaFecha.Value > fechaInicioAjustada)
                {
                    fechaInicioAjustada = proximaFecha.Value;
                }
            }
        }
        
        // Si hubo ajuste, actualizar los tiempos
        if (fechaInicioAjustada > fechaInicioOriginal)
        {
            var diasRetraso = (fechaInicioAjustada - fechaInicioOriginal).Days;
            tareaInfo.EarlyStart += diasRetraso;
            tareaInfo.EarlyFinish += diasRetraso;
            
            // Propagar el retraso a las tareas sucesoras
            PropagaRetrasoASucesores(proyecto, tareasInfo, tarea, diasRetraso);
            
            // Notificar si es tarea crítica
            var rutaCritica = CalcularRutaCritica(proyecto);
            if (rutaCritica.Contains(tarea))
            {
                _notificacionServicio.NotificarPersonalizada(
                    proyecto.Roles.Manager,
                    $"La tarea crítica '{tarea.Titulo}' se retrasará {diasRetraso} días " +
                    $"debido a la disponibilidad de recursos.");
            }
        }
    }
}

private void PropagaRetrasoASucesores(Proyecto proyecto, Dictionary<Tarea, TareaInfo> tareasInfo, 
    Tarea tareaRetrasada, int diasRetraso)
{
    var sucesores = proyecto.Tareas
        .Where(t => t.Dependencias.Contains(tareaRetrasada))
        .ToList();
    
    foreach (var sucesor in sucesores)
    {
        var infoSucesor = tareasInfo[sucesor];
        infoSucesor.EarlyStart += diasRetraso;
        infoSucesor.EarlyFinish += diasRetraso;
        
        // Recursivamente propagar a sus sucesores
        PropagaRetrasoASucesores(proyecto, tareasInfo, sucesor, diasRetraso);
    }
}
        
        private void CalcularTiemposMasTempranos(Proyecto proyecto, Dictionary<Tarea, TareaInfo> tareasInfo)
        {
            foreach (var tarea in proyecto.Tareas.Where(t => !t.Dependencias.Any()))
            {
                tareasInfo[tarea].EarlyStart = 0;
                tareasInfo[tarea].EarlyFinish = tarea.Duracion;
            }
            
            var procesadas = new HashSet<Tarea>();
            bool cambio = true;
            
            while (cambio)
            {
                cambio = false;
                foreach (var tarea in proyecto.Tareas.Where(t => !procesadas.Contains(t)))
                {
                    if (tarea.Dependencias.All(d => procesadas.Contains(d)))
                    {
                        int earlyStart = 0;
                        
                        foreach (var dependencia in tarea.Dependencias)
                        {
                            var tipoDependencia = tarea.ObtenerTipoDependencia(dependencia);
                            
                            if (tipoDependencia == Tarea.TipoDependencia.FinAInicio)
                            {
                                earlyStart = Math.Max(earlyStart, tareasInfo[dependencia].EarlyFinish);
                            }
                            else if (tipoDependencia == Tarea.TipoDependencia.InicioAInicio)
                            {
                                earlyStart = Math.Max(earlyStart, tareasInfo[dependencia].EarlyStart);
                            }
                        }
                        
                        tareasInfo[tarea].EarlyStart = earlyStart;
                        tareasInfo[tarea].EarlyFinish = earlyStart + tarea.Duracion;
                        
                        procesadas.Add(tarea);
                        cambio = true;
                    }
                }
            }
        }
        
        private void CalcularTiemposMasTardios(Proyecto proyecto, Dictionary<Tarea, TareaInfo> tareasInfo)
        {
            int tiempoFinalizacionProyecto = tareasInfo.Values.Max(t => t.EarlyFinish);
            
            var tareasSinSucesores = proyecto.Tareas
                .Where(t => !proyecto.Tareas.Any(t2 => t2.Dependencias.Contains(t)))
                .ToList();
                
            foreach (var tarea in tareasSinSucesores)
            {
                tareasInfo[tarea].LateFinish = tiempoFinalizacionProyecto;
                tareasInfo[tarea].LateStart = tiempoFinalizacionProyecto - tarea.Duracion;
            }
            var procesadas = new HashSet<Tarea>();
            bool cambio = true;
            
            while (cambio)
            {
                cambio = false;
                foreach (var tarea in proyecto.Tareas.Where(t => !procesadas.Contains(t)))
                {
                    var sucesores = proyecto.Tareas
                        .Where(t => t.Dependencias.Contains(tarea))
                        .ToList();
                    
                    if (sucesores.All(s => procesadas.Contains(s)) || !sucesores.Any())
                    {
                        if (sucesores.Any())
                        {
                            int lateFinish = tiempoFinalizacionProyecto;
                            
                            foreach (var sucesor in sucesores)
                            {
                                var tipoDependencia = sucesor.ObtenerTipoDependencia(tarea);
                                
                                if (tipoDependencia == Tarea.TipoDependencia.FinAInicio)
                                {
                                    lateFinish = Math.Min(lateFinish, tareasInfo[sucesor].LateStart);
                                }
                                else if (tipoDependencia == Tarea.TipoDependencia.InicioAInicio)
                                {
                                    lateFinish = Math.Min(lateFinish, tareasInfo[sucesor].LateStart + tarea.Duracion);
                                }
                            }
                            
                            tareasInfo[tarea].LateFinish = lateFinish;
                        }
                        else if (!tareasSinSucesores.Contains(tarea))
                        {
                            tareasInfo[tarea].LateFinish = tiempoFinalizacionProyecto;
                        }
                        
                        tareasInfo[tarea].LateStart = tareasInfo[tarea].LateFinish - tarea.Duracion;
                        
                        procesadas.Add(tarea);
                        cambio = true;
                    }
                }
            }
        }
        
        private string GenerarMensajeModificacionTareaCritica(Tarea tarea, int duracionAnterior, 
            DateTime fechaFinAntes, DateTime fechaFinDespues)
        {
            string mensaje = $"modificada. Duración cambió de {duracionAnterior} a {tarea.Duracion} días";
            
            if (fechaFinAntes != fechaFinDespues)
            {
                var diferencia = (fechaFinDespues - fechaFinAntes).Days;
                if (diferencia > 0)
                {
                    mensaje += $", retrasando la fecha de entrega en {diferencia} días";
                }
                else
                {
                    mensaje += $", adelantando la fecha de entrega en {Math.Abs(diferencia)} días";
                }
            }
            
            return mensaje;
        }
        
        private void RecalcularFechasProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var fechaFinalizacion = CalcularFechaFinalizacionProyecto(proyecto);
            var fechaFinAnterior = proyecto.FechaFin;
            
            if (fechaFinalizacion != fechaFinAnterior)
            {
                proyecto.ModificarFechaFin(fechaFinalizacion);
                _proyectoRepo.Actualizar(proyecto);
                
                if (Math.Abs((fechaFinalizacion - fechaFinAnterior).Days) > 0 && !_notificandoTareaCritica)
                {
                    _notificacionServicio.NotificarCambioFechaProyecto(proyecto, fechaFinalizacion, fechaFinAnterior);
                }
            }
        }
        
        private bool _notificandoTareaCritica = false;
        
        private bool CreaDependenciaCircular(Tarea tarea, Tarea posibleDependencia)
        {
            var visitadas = new HashSet<Tarea>();
            return TieneCaminoHacia(posibleDependencia, tarea, visitadas);
        }
        
        private bool TieneCaminoHacia(Tarea desde, Tarea hasta, HashSet<Tarea> visitadas)
        {
            if (desde == hasta)
                return true;
                
            if (visitadas.Contains(desde))
                return false;
                
            visitadas.Add(desde);
            
            foreach (var dependencia in desde.Dependencias)
            {
                if (TieneCaminoHacia(dependencia, hasta, visitadas))
                    return true;
            }
            
            return false;
        }
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
    }
}