using Dominio;
using Repositorio;

namespace Logica
{
    public class RecursoServicio
    {
        private readonly RecursoMemoria _recursoRepo;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly ProyectoMemoria _proyectoRepo;
        
        public RecursoServicio(RecursoMemoria recursoRepo, ProyectoMemoria proyectoRepo, UsuarioServicio usuarioServicio)
        {
            _recursoRepo = recursoRepo ?? throw new ArgumentNullException(nameof(recursoRepo));
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
        }
        
        public Recurso CrearRecurso(string nombre, string descripcion, TipoRecurso tipo, 
            int cantidad = 1, DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            ValidarPermisoAdministrador();
            
            var nuevoRecurso = new Recurso
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Tipo = tipo,
                Cantidad = cantidad,
                FechaDisponibleDesde = fechaDesde,
                FechaDisponibleHasta = fechaHasta
            };
            
            return _recursoRepo.Agregar(nuevoRecurso);
        }
        
        public void ActualizarRecurso(int recursoId, string nombre, string descripcion, TipoRecurso tipo,
            int cantidad, DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            ValidarPermisoAdministrador();
            
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                throw new InvalidOperationException("Recurso no encontrado.");
            
            recurso.Nombre = nombre;
            recurso.Descripcion = descripcion;
            recurso.Tipo = tipo;
            recurso.Cantidad = cantidad;
            recurso.FechaDisponibleDesde = fechaDesde;
            recurso.FechaDisponibleHasta = fechaHasta;
            
            _recursoRepo.Actualizar(recurso);
        }
        
        public void EliminarRecurso(int recursoId)
        {
            ValidarPermisoAdministrador();
            
            var recurso = _recursoRepo.ObtenerPorId(recursoId);
            
            if (recurso == null)
                throw new InvalidOperationException("Recurso no encontrado.");
            
            DesasignarRecursoDeTodosLosProyectos(recurso);
            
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
        
        private void DesasignarRecursoDeTodosLosProyectos(Recurso recurso)
        {
            var todosLosProyectos = _proyectoRepo.ObtenerTodos();
            
            foreach (var proyecto in todosLosProyectos)
            {
                bool proyectoModificado = false;
                
                foreach (var tarea in proyecto.Tareas)
                {
                    if (tarea.RecursosAsignados.Contains(recurso))
                    {
                        tarea.DesasignarRecurso(recurso);
                        proyectoModificado = true;
                    }
                }
                
                if (proyectoModificado)
                {
                    _proyectoRepo.Actualizar(proyecto);
                }
            }
        }
        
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