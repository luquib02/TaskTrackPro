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
        
        // Clases auxiliares para el cálculo de la ruta crítica
        private class TareaInfo
        {
            public Tarea Tarea { get; set; }
            public int EarlyStart { get; set; }  // Tiempo de inicio más temprano
            public int EarlyFinish { get; set; } // Tiempo de fin más temprano
            public int LateStart { get; set; }   // Tiempo de inicio más tardío
            public int LateFinish { get; set; }  // Tiempo de fin más tardío
            public int Holgura { get; set; }     // Holgura = LateStart - EarlyStart
        }
        
        public TareaServicio(ProyectoServicio proyectoServicio, NotificacionServicio notificacionServicio, 
            UsuarioServicio usuarioServicio, ProyectoMemoria proyectoRepo)
        {
            _proyectoServicio = proyectoServicio ?? throw new ArgumentNullException(nameof(proyectoServicio));
            _notificacionServicio = notificacionServicio ?? throw new ArgumentNullException(nameof(notificacionServicio));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
        }
        
        public void CrearTarea(int proyectoId, string titulo, string descripcion, int duracion, 
            DateTime? fechaInicioEstimada = null)
        {
            ValidarUsuarioLogueado();
            
            var tarea = new Tarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Duracion = duracion,
                FechaInicioEstimada = fechaInicioEstimada ?? DateTime.Today
            };
            
            // Estado se inicializa automáticamente en PENDIENTE en el constructor de Tarea
            
            _proyectoServicio.AgregarTarea(proyectoId, tarea);
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void ActualizarTarea(int proyectoId, Tarea tareaActualizada)
        {
            ValidarUsuarioLogueado();
            
            if (tareaActualizada == null)
                throw new ArgumentNullException(nameof(tareaActualizada));
                
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            // Obtener la tarea original para comparar duraciones
            var tareaOriginal = proyecto.Tareas.FirstOrDefault(t => t == tareaActualizada);
            if (tareaOriginal == null)
                throw new InvalidOperationException("La tarea no existe en este proyecto.");
                
            int duracionAnterior = tareaOriginal.Duracion;
            
            // Verificar si es tarea crítica
            var rutaCriticaAntes = CalcularRutaCritica(proyecto);
            bool esTareaCritica = rutaCriticaAntes.Contains(tareaOriginal);
            
            // Si es crítica y cambió la duración, verificar impacto
            if (esTareaCritica && duracionAnterior != tareaActualizada.Duracion)
            {
                var fechaFinAntes = CalcularFechaFinalizacionProyecto(proyecto);
                
                // Actualizar la tarea
                _proyectoRepo.Actualizar(proyecto);
                RecalcularFechasProyecto(proyectoId);
                
                var fechaFinDespues = CalcularFechaFinalizacionProyecto(proyecto);
                
                // Notificar el cambio con el impacto
                string tipoModificacion = GenerarMensajeModificacionTareaCritica(
                    tareaActualizada, duracionAnterior, fechaFinAntes, fechaFinDespues);
                
                _notificacionServicio.NotificarCambioTareaCritica(proyecto, tareaActualizada, tipoModificacion);
            }
            else
            {
                _proyectoRepo.Actualizar(proyecto);
                RecalcularFechasProyecto(proyectoId);
            }
        }
        
        public void MarcarTareaCompletada(int proyectoId, Tarea tarea, DateTime fechaFinalizacion)
        {
            ValidarUsuarioLogueado();
            
            if (tarea == null)
                throw new ArgumentNullException(nameof(tarea));
                
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            // Verificar permisos (miembro puede marcar tareas)
            if (!proyecto.PuedeLeer(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos en este proyecto.");
                
            // Verificar si es tarea crítica ANTES de cambiar el estado
            var rutaCritica = CalcularRutaCritica(proyecto);
            bool esTareaCritica = rutaCritica.Contains(tarea);
            
            // Calcular si hubo retraso
            var fechaEstimadaFin = tarea.FechaInicioEstimada.AddDays(tarea.Duracion);
            bool hayRetraso = fechaFinalizacion > fechaEstimadaFin;
            int diasRetraso = hayRetraso ? (int)(fechaFinalizacion - fechaEstimadaFin).TotalDays : 0;
            
            // Marcar como completada
            tarea.actualizarEstado(Tarea.EstadoTarea.COMPLETADA);
            _proyectoRepo.Actualizar(proyecto);
            
            // Solo notificar si es crítica y tiene retraso
            if (esTareaCritica && hayRetraso)
            {
                _notificacionServicio.NotificarRetrasoTarea(proyecto, tarea, diasRetraso);
            }
            
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void AgregarDependencia(int proyectoId, Tarea tarea, Tarea tareaPrevia, Tarea.TipoDependencia tipo = Tarea.TipoDependencia.FinAInicio)
        {
            ValidarUsuarioLogueado();
            
            if (tarea == null || tareaPrevia == null)
                throw new ArgumentNullException("Las tareas no pueden ser nulas.");
                
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            if (!proyecto.PuedeModificar(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para modificar este proyecto.");
                
            // Verificar que no se cree una dependencia circular
            if (CreaDependenciaCircular(tarea, tareaPrevia))
                throw new InvalidOperationException("Se detectó una dependencia circular.");
                
            tarea.AgregarDependencia(tareaPrevia, tipo);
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
            
            if (!proyecto.PuedeModificar(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para asignar recursos en este proyecto.");
                
            foreach (var recurso in recursos)
            {
                tarea.AsignarRecurso(recurso);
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
            
            if (!proyecto.PuedeModificar(_usuarioServicio.UsuarioLogueado.Id))
                throw new InvalidOperationException("No tiene permisos para desasignar recursos en este proyecto.");
                
            foreach (var recurso in recursos)
            {
                tarea.DesasignarRecurso(recurso);
            }
            
            _proyectoRepo.Actualizar(proyecto);
        }
        
        // Cálculo de la Ruta Crítica (CPM) - Implementación corregida
        public List<Tarea> CalcularRutaCritica(Proyecto proyecto)
        {
            if (proyecto == null || !proyecto.Tareas.Any())
                return new List<Tarea>();
                
            var tareasInfo = CalcularInfoTareas(proyecto);
            
            // Las tareas críticas son aquellas con holgura = 0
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
        
        private Dictionary<Tarea, TareaInfo> CalcularInfoTareas(Proyecto proyecto)
        {
            var tareasInfo = new Dictionary<Tarea, TareaInfo>();
            
            foreach (var tarea in proyecto.Tareas)
            {
                tareasInfo[tarea] = new TareaInfo { Tarea = tarea };
            }
            
            // Forward Pass - Calcular tiempos más tempranos
            CalcularTiemposMasTempranos(proyecto, tareasInfo);
            
            // Backward Pass - Calcular tiempos más tardíos
            CalcularTiemposMasTardios(proyecto, tareasInfo);
            
            // Calcular holgura para cada tarea
            foreach (var info in tareasInfo.Values)
            {
                info.Holgura = info.LateStart - info.EarlyStart;
            }
            
            return tareasInfo;
        }
        
        private void CalcularTiemposMasTempranos(Proyecto proyecto, Dictionary<Tarea, TareaInfo> tareasInfo)
        {
            // Inicializar tareas sin dependencias
            foreach (var tarea in proyecto.Tareas.Where(t => !t.Dependencias.Any()))
            {
                tareasInfo[tarea].EarlyStart = 0;
                tareasInfo[tarea].EarlyFinish = tarea.Duracion;
            }
            
            // Procesar las tareas restantes en orden topológico
            var procesadas = new HashSet<Tarea>();
            bool cambio = true;
            
            while (cambio)
            {
                cambio = false;
                foreach (var tarea in proyecto.Tareas.Where(t => !procesadas.Contains(t)))
                {
                    // Verificar si todas las dependencias ya fueron procesadas
                    if (tarea.Dependencias.All(d => procesadas.Contains(d)))
                    {
                        int earlyStart = 0;
                        
                        foreach (var dependencia in tarea.Dependencias)
                        {
                            var tipoDependencia = tarea.ObtenerTipoDependencia(dependencia);
                            
                            if (tipoDependencia == Tarea.TipoDependencia.FinAInicio)
                            {
                                // FS: El inicio de esta tarea es después del fin de la dependencia
                                earlyStart = Math.Max(earlyStart, tareasInfo[dependencia].EarlyFinish);
                            }
                            else if (tipoDependencia == Tarea.TipoDependencia.InicioAInicio)
                            {
                                // SS: El inicio de esta tarea puede ser simultáneo con el inicio de la dependencia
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
            // El tiempo más tardío de finalización del proyecto es el máximo EarlyFinish
            int tiempoFinalizacionProyecto = tareasInfo.Values.Max(t => t.EarlyFinish);
            
            // Inicializar tareas sin sucesores
            var tareasSinSucesores = proyecto.Tareas
                .Where(t => !proyecto.Tareas.Any(t2 => t2.Dependencias.Contains(t)))
                .ToList();
                
            foreach (var tarea in tareasSinSucesores)
            {
                tareasInfo[tarea].LateFinish = tiempoFinalizacionProyecto;
                tareasInfo[tarea].LateStart = tiempoFinalizacionProyecto - tarea.Duracion;
            }
            
            // Procesar las tareas restantes en orden topológico inverso
            var procesadas = new HashSet<Tarea>();
            bool cambio = true;
            
            while (cambio)
            {
                cambio = false;
                foreach (var tarea in proyecto.Tareas.Where(t => !procesadas.Contains(t)))
                {
                    // Encontrar sucesores (tareas que dependen de esta)
                    var sucesores = proyecto.Tareas
                        .Where(t => t.Dependencias.Contains(tarea))
                        .ToList();
                        
                    // Si todos los sucesores ya fueron procesados o no tiene sucesores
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
                                    // FS: El fin de esta tarea debe ser antes del inicio del sucesor
                                    lateFinish = Math.Min(lateFinish, tareasInfo[sucesor].LateStart);
                                }
                                else if (tipoDependencia == Tarea.TipoDependencia.InicioAInicio)
                                {
                                    // SS: El inicio de esta tarea debe ser antes o al mismo tiempo que el inicio del sucesor
                                    // Por lo tanto, el fin tardío es el inicio tardío del sucesor + duración de esta tarea
                                    lateFinish = Math.Min(lateFinish, tareasInfo[sucesor].LateStart + tarea.Duracion);
                                }
                            }
                            
                            tareasInfo[tarea].LateFinish = lateFinish;
                        }
                        else if (!tareasSinSucesores.Contains(tarea))
                        {
                            // Si no tiene sucesores y no fue inicializada, usar el tiempo de finalización
                            tareasInfo[tarea].LateFinish = tiempoFinalizacionProyecto;
                        }
                        
                        tareasInfo[tarea].LateStart = tareasInfo[tarea].LateFinish - tarea.Duracion;
                        
                        procesadas.Add(tarea);
                        cambio = true;
                    }
                }
            }
        }
        
        // Métodos auxiliares
        private List<Tarea> OrdenarTareasTopologicamente(List<Tarea> tareas)
        {
            var resultado = new List<Tarea>();
            var visitadas = new HashSet<Tarea>();
            var enProceso = new HashSet<Tarea>();
            
            foreach (var tarea in tareas)
            {
                if (!visitadas.Contains(tarea))
                {
                    VisitarTarea(tarea, visitadas, enProceso, resultado);
                }
            }
            
            return resultado;
        }
        
        private void VisitarTarea(Tarea tarea, HashSet<Tarea> visitadas, 
            HashSet<Tarea> enProceso, List<Tarea> resultado)
        {
            if (enProceso.Contains(tarea))
                throw new InvalidOperationException("Se detectó una dependencia circular.");
                
            if (visitadas.Contains(tarea))
                return;
                
            enProceso.Add(tarea);
            
            foreach (var dependencia in tarea.Dependencias)
            {
                VisitarTarea(dependencia, visitadas, enProceso, resultado);
            }
            
            enProceso.Remove(tarea);
            visitadas.Add(tarea);
            resultado.Add(tarea);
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
                
                // Notificar el cambio de fecha si es significativo (solo si no estamos ya notificando por tarea crítica)
                if (Math.Abs((fechaFinalizacion - fechaFinAnterior).Days) > 0 && !_notificandoTareaCritica)
                {
                    _notificacionServicio.NotificarCambioFechaProyecto(proyecto, fechaFinalizacion, fechaFinAnterior);
                }
            }
        }
        
        private bool _notificandoTareaCritica = false;
        
        private void NotificarCambioEnRutaCritica(Proyecto proyecto, DateTime fechaFinAntes, DateTime fechaFinDespues)
        {
            _notificandoTareaCritica = true;
            
            if (fechaFinAntes != fechaFinDespues)
            {
                _notificacionServicio.NotificarCambioFechaProyecto(proyecto, fechaFinDespues, fechaFinAntes);
            }
            
            _notificandoTareaCritica = false;
        }
        
        private bool CreaDependenciaCircular(Tarea tarea, Tarea posibleDependencia)
        {
            // Verificar si agregar posibleDependencia como dependencia de tarea crearía un ciclo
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