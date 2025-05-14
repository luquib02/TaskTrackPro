using Dominio;
using Repositorio;

namespace Logica
{
    public class RecursoServicio
    {
        private readonly RecursoMemoria _recursoRepo;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoMemoria _proyectoRepo;
        
        public RecursoServicio(RecursoMemoria recursoRepo, UsuarioServicio usuarioServicio, ProyectoMemoria proyectoRepo)
        {
            _recursoRepo = recursoRepo ?? throw new ArgumentNullException(nameof(recursoRepo));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
        }
        
        public Recurso CrearRecurso(string nombre, string descripcion, TipoRecurso tipo)
        {
            ValidarPermisoAdministrador();
            
            var nuevoRecurso = new Recurso
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Tipo = tipo
            };
            
            return _recursoRepo.Agregar(nuevoRecurso);
        }
        
        public void ActualizarRecurso(int recursoId, string nombre, string descripcion, TipoRecurso tipo)
        {
            ValidarPermisoAdministrador();
            
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                throw new InvalidOperationException("Recurso no encontrado.");
            
            recurso.Nombre = nombre;
            recurso.Descripcion = descripcion;
            recurso.Tipo = tipo;
            
            _recursoRepo.Actualizar(recurso);
        }
        
        public void EliminarRecurso(int recursoId)
        {
            ValidarPermisoAdministrador();
            
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                throw new InvalidOperationException("Recurso no encontrado.");
            
            // Desasignar el recurso de todas las tareas antes de eliminarlo
            DesasignarRecursoDeTodosLosProyectos(recurso);
            
            // Ahora sí eliminar el recurso
            if (!_recursoRepo.Eliminar(recursoId))
                throw new InvalidOperationException("No se pudo eliminar el recurso.");
        }
        
        public Recurso ObtenerRecurso(int recursoId)
        {
            ValidarUsuarioLogueado();
            
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                throw new InvalidOperationException("Recurso no encontrado.");
                
            return recurso;
        }
        
        public List<Recurso> ObtenerTodosLosRecursos()
        {
            ValidarUsuarioLogueado();
            return _recursoRepo.ObtenerTodos();
        }
        
        public List<Recurso> ObtenerRecursosPorTipo(TipoRecurso tipo)
        {
            ValidarUsuarioLogueado();
            return _recursoRepo.ObtenerPorTipo(tipo);
        }
        
        public List<Recurso> BuscarRecursosPorNombre(string nombre)
        {
            ValidarUsuarioLogueado();
            return _recursoRepo.BuscarPorNombre(nombre);
        }
        
        // Método para desasignar un recurso de todos los proyectos y tareas
        private void DesasignarRecursoDeTodosLosProyectos(Recurso recurso)
        {
            // Obtener todos los proyectos
            var todosLosProyectos = _proyectoRepo.ObtenerTodos();
            
            foreach (var proyecto in todosLosProyectos)
            {
                bool proyectoModificado = false;
                
                // Revisar todas las tareas del proyecto
                foreach (var tarea in proyecto.Tareas)
                {
                    // Si la tarea tiene asignado este recurso, desasignarlo
                    if (tarea.RecursosAsignados.Contains(recurso))
                    {
                        tarea.DesasignarRecurso(recurso);
                        proyectoModificado = true;
                    }
                }
                
                // Si se modificó alguna tarea del proyecto, actualizar el proyecto
                if (proyectoModificado)
                {
                    _proyectoRepo.Actualizar(proyecto);
                }
            }
        }
        
        // Métodos helper
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
        
        private void ValidarPermisoAdministrador()
        {
            ValidarUsuarioLogueado();
            
            if (!_usuarioServicio.UsuarioLogueado.Admin)
                throw new InvalidOperationException("Debe ser administrador para realizar esta operación.");
        }
    }
}