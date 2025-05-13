using Dominio;
using Repositorio;

namespace Logica
{
    public class TareaServicio
    {
        private readonly ProyectoServicio _proyectoServicio;
        private readonly NotificacionMemoria _notificacionRepo;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoMemoria _proyectoRepo;
        
        public TareaServicio(ProyectoServicio proyectoServicio, NotificacionMemoria notificacionRepo, 
            UsuarioServicio usuarioServicio, ProyectoMemoria proyectoRepo)
        {
            _proyectoServicio = proyectoServicio ?? throw new ArgumentNullException(nameof(proyectoServicio));
            _notificacionRepo = notificacionRepo ?? throw new ArgumentNullException(nameof(notificacionRepo));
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
            
            _proyectoServicio.AgregarTarea(proyectoId, tarea);
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void ActualizarTarea(int proyectoId, Tarea tareaActualizada)
        {
            ValidarUsuarioLogueado();
            
            if (tareaActualizada == null)
                throw new ArgumentNullException(nameof(tareaActualizada));
                
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            
            // Verificar si es tarea crítica y notificar si hay cambios
            var rutaCritica = CalcularRutaCritica(proyecto);
            bool esTareaCritica = rutaCritica.Any(t => t.Titulo == tareaActualizada.Titulo);
            
            if (esTareaCritica)
            {
                NotificarCambioTareaCritica(proyecto, tareaActualizada);
            }
            
            RecalcularFechasProyecto(proyectoId);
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
                
            tarea.actualizarEstado(Tarea.EstadoTarea.COMPLETADA);
            
            // Recalcular fechas de tareas dependientes
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void AgregarDependencia(int proyectoId, Tarea tarea, Tarea tareaPrevia)
        {
            ValidarUsuarioLogueado();
            
            if (tarea == null || tareaPrevia == null)
                throw new ArgumentNullException("Las tareas no pueden ser nulas.");
                
            tarea.AgregarDependencia(tareaPrevia);
            RecalcularFechasProyecto(proyectoId);
        }
        
        public void AsignarRecursos(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            ValidarUsuarioLogueado();
            
            if (tarea == null)
                throw new ArgumentNullException(nameof(tarea));
                
            if (recursos == null || recursos.Count == 0)
                throw new ArgumentException("La lista de recursos no puede estar vacía.");
                
            foreach (var recurso in recursos)
            {
                tarea.AsignarRecurso(recurso);
            }
            
            _proyectoRepo.Actualizar(_proyectoServicio.ObtenerProyecto(proyectoId));
        }
        
        public void DesasignarRecursos(int proyectoId, Tarea tarea, List<Recurso> recursos)
        {
            ValidarUsuarioLogueado();
            
            if (tarea == null)
                throw new ArgumentNullException(nameof(tarea));
                
            if (recursos == null || recursos.Count == 0)
                throw new ArgumentException("La lista de recursos no puede estar vacía.");
                
            foreach (var recurso in recursos)
            {
                tarea.DesasignarRecurso(recurso);
            }
            
            _proyectoRepo.Actualizar(_proyectoServicio.ObtenerProyecto(proyectoId));
        }
        
        // Cálculo de la Ruta Crítica (CPM)
        public List<Tarea> CalcularRutaCritica(Proyecto proyecto)
        {
            if (proyecto.Tareas.Count == 0)
                return new List<Tarea>();
                
            var tareas = proyecto.Tareas;
            var tiemposMasTemprano = new Dictionary<Tarea, DateTime>();
            var tiemposMasTarde = new Dictionary<Tarea, DateTime>();
            var holguras = new Dictionary<Tarea, int>();
            
            // 1. Calcular tiempos más tempranos (forward pass)
            var tareasOrdenadas = OrdenarTareasTopologicamente(tareas);
            
            foreach (var tarea in tareasOrdenadas)
            {
                DateTime inicioMasTemprano;
                
                if (tarea.Dependencias.Count == 0)
                {
                    inicioMasTemprano = tarea.FechaInicioEstimada;
                }
                else
                {
                    inicioMasTemprano = tarea.Dependencias
                        .Select(dep => tiemposMasTemprano[dep].AddDays(dep.Duracion))
                        .Max();
                }
                
                tiemposMasTemprano[tarea] = inicioMasTemprano;
            }
            
            // 2. Encontrar la fecha de finalización del proyecto
            DateTime fechaFinalProyecto = tiemposMasTemprano
                .Select(kvp => kvp.Value.AddDays(kvp.Key.Duracion))
                .Max();
                
            // 3. Calcular tiempos más tarde (backward pass)
            var tareasReversas = new List<Tarea>(tareasOrdenadas);
            tareasReversas.Reverse();
            
            foreach (var tarea in tareasReversas)
            {
                DateTime finMasTarde;
                
                // Buscar tareas que dependen de la actual
                var tareasDependientes = tareas
                    .Where(t => t.Dependencias.Contains(tarea))
                    .ToList();
                    
                if (tareasDependientes.Count == 0)
                {
                    finMasTarde = fechaFinalProyecto;
                }
                else
                {
                    finMasTarde = tareasDependientes
                        .Select(dep => tiemposMasTarde[dep])
                        .Min();
                }
                
                tiemposMasTarde[tarea] = finMasTarde.AddDays(-tarea.Duracion);
            }
            
            // 4. Calcular holguras
            var rutaCritica = new List<Tarea>();
            
            foreach (var tarea in tareas)
            {
                var holgura = (int)(tiemposMasTarde[tarea] - tiemposMasTemprano[tarea]).TotalDays;
                holguras[tarea] = holgura;
                
                if (holgura == 0)
                {
                    rutaCritica.Add(tarea);
                }
            }
            
            return rutaCritica;
        }
        
        public DateTime CalcularFechaFinalizacionProyecto(Proyecto proyecto)
        {
            if (proyecto.Tareas.Count == 0)
                return proyecto.FechaInicio;
                
            var tareas = proyecto.Tareas;
            var fechasFinalizacion = new Dictionary<Tarea, DateTime>();
            var tareasOrdenadas = OrdenarTareasTopologicamente(tareas);
            
            foreach (var tarea in tareasOrdenadas)
            {
                DateTime inicioTarea;
                
                if (tarea.Dependencias.Count == 0)
                {
                    inicioTarea = proyecto.FechaInicio;
                }
                else
                {
                    inicioTarea = tarea.Dependencias
                        .Select(dep => fechasFinalizacion[dep])
                        .Max();
                }
                
                fechasFinalizacion[tarea] = inicioTarea.AddDays(tarea.Duracion);
            }
            
            return fechasFinalizacion.Values.Max();
        }
        
        public int CalcularHolguraTarea(Proyecto proyecto, Tarea tarea)
        {
            var rutaCritica = CalcularRutaCritica(proyecto);
            
            if (rutaCritica.Contains(tarea))
                return 0;
                
            // Implementar cálculo de holgura para tareas no críticas
            var tiemposMasTemprano = new Dictionary<Tarea, DateTime>();
            var tiemposMasTarde = new Dictionary<Tarea, DateTime>();
            
            // Similar al cálculo de ruta crítica pero solo para esta tarea
            // Por simplicidad, retornamos un valor de ejemplo
            return 5; // días de holgura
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
        
        private void RecalcularFechasProyecto(int proyectoId)
        {
            var proyecto = _proyectoServicio.ObtenerProyecto(proyectoId);
            var fechaFinalizacion = CalcularFechaFinalizacionProyecto(proyecto);
            
            if (fechaFinalizacion != proyecto.FechaFin)
            {
                proyecto.ModificarFechaFin(fechaFinalizacion);
                _proyectoRepo.Actualizar(proyecto);
            }
        }
        
        private void NotificarCambioTareaCritica(Proyecto proyecto, Tarea tarea)
        {
            string mensaje = $"La tarea crítica '{tarea.Titulo}' en el proyecto '{proyecto.Nombre}' " +
                           $"ha sido modificada. Esto puede afectar la fecha de entrega del proyecto.";
                           
            var notificacion = new Notificacion(mensaje, DateTime.Now);
            
            // Notificar al administrador del proyecto
            _notificacionRepo.Agregar(notificacion, proyecto.Roles.Manager.Id);
            
            // Notificar a todos los miembros
            foreach (var miembro in proyecto.Roles.Miembros)
            {
                var notifMiembro = new Notificacion(mensaje, DateTime.Now);
                _notificacionRepo.Agregar(notifMiembro, miembro.Id);
            }
        }
        
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
    }
}