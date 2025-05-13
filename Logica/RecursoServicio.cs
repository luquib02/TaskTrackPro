using Dominio;
using Repositorio;

namespace Logica
{
    public class RecursoServicio
    {
        private readonly RecursoMemoria _recursoRepo;
        private readonly UsuarioServicio _usuarioServicio;
        
        public RecursoServicio(RecursoMemoria recursoRepo, UsuarioServicio usuarioServicio)
        {
            _recursoRepo = recursoRepo ?? throw new ArgumentNullException(nameof(recursoRepo));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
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