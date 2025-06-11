using Dominio;
using Repositorio;

namespace Logica
{
    public class ProyectoServicio
    {
        private readonly SqlContext _contexto;
        private readonly ProyectoMemoria _proyectoRepo;
        private readonly UsuarioServicio _usuarioServicio;
        
        public ProyectoServicio(SqlContext context, UsuarioServicio usuarioServicio)
        {
            _contexto = context;
            _proyectoRepo = new ProyectoMemoria(context);
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
        }
        
        public Proyecto CrearProyecto(string nombre, string descripcion, DateTime fechaInicio,
            DateTime fechaFin, List<Usuario> miembros = null)
        {
            ValidarUsuarioLogueado();
    
            // ✅ OBTENER USUARIO MANAGER DESDE LA BD
            var usuarioManager = _contexto.Usuarios
                .FirstOrDefault(u => u.Id == _usuarioServicio.UsuarioLogueado.Id);
        
            if (usuarioManager == null)
            {
                throw new InvalidOperationException($"El usuario con ID {_usuarioServicio.UsuarioLogueado.Id} no existe en la base de datos.");
            }
    
            var nuevoProyecto = new Proyecto();
            nuevoProyecto.ModificarNombre(nombre);
            nuevoProyecto.ModificarDescripcion(descripcion);
            nuevoProyecto.ModificarFechaInicio(fechaInicio);
            nuevoProyecto.ModificarFechaFin(fechaFin);
    
            // ✅ CREAR ROLES CON USUARIO RASTREADO POR EF
            var roles = new Roles(usuarioManager);
    
            if (miembros != null && miembros.Any())
            {
                // ✅ OBTENER MIEMBROS DESDE LA BD
                var miembrosRastreados = new List<Usuario>();
                foreach (var miembro in miembros)
                {
                    var miembroEnBD = _contexto.Usuarios.Find(miembro.Id);
                    if (miembroEnBD != null)
                    {
                        miembrosRastreados.Add(miembroEnBD);
                    }
                }
                if (miembrosRastreados.Any())
                {
                    roles.AgregarMiembro(miembrosRastreados);
                }
            }
    
            nuevoProyecto.Roles = roles;
    
            return _proyectoRepo.Agregar(nuevoProyecto);
        }
        
        public void ActualizarProyecto(int proyectoId, string nombre, string descripcion,
            DateTime fechaInicio, DateTime fechaFin)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            proyecto.ModificarNombre(nombre);
            proyecto.ModificarDescripcion(descripcion);
            proyecto.ModificarFechaInicio(fechaInicio);
            proyecto.ModificarFechaFin(fechaFin);
            
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void EliminarProyecto(int proyectoId)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (!_proyectoRepo.Eliminar(proyectoId))
                throw new InvalidOperationException("No se pudo eliminar el proyecto.");
        }
        
        public Proyecto ObtenerProyecto(int proyectoId)
        {
            ValidarUsuarioLogueado();
            return ObtenerProyectoConPermiso(proyectoId, false);
        }
        
        public List<Proyecto> ObtenerProyectosUsuario()
        {
            ValidarUsuarioLogueado();
            
            var usuario = _usuarioServicio.UsuarioLogueado;
            var proyectos = new List<Proyecto>();
            
            proyectos.AddRange(_proyectoRepo.ObtenerPorAdministrador(usuario.Id));
            
            proyectos.AddRange(_proyectoRepo.ObtenerPorMiembro(usuario.Id)
                .Where(p => !proyectos.Any(proj => proj.IdProyecto == p.IdProyecto)));
            
            return proyectos;
        }
        
        public List<Proyecto> ObtenerTodosLosProyectos()
        {
            ValidarUsuarioLogueado();
            
            if (!_usuarioServicio.UsuarioLogueado.Admin)
                throw new InvalidOperationException("Solo los administradores pueden ver todos los proyectos.");
                
            return _proyectoRepo.ObtenerTodos();
        }
        
        public void AgregarMiembros(int proyectoId, List<Usuario> nuevosmiembros)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (nuevosmiembros == null || !nuevosmiembros.Any())
                throw new ArgumentException("La lista de miembros no puede estar vacía.");
                
            proyecto.Roles.AgregarMiembro(nuevosmiembros);
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void QuitarMiembros(int proyectoId, List<Usuario> miembrosAQuitar)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (miembrosAQuitar == null || !miembrosAQuitar.Any())
                throw new ArgumentException("La lista de miembros a quitar no puede estar vacía.");
                
            proyecto.Roles.QuitarMiembros(miembrosAQuitar);
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void CambiarAdministrador(int proyectoId, Usuario nuevoAdministrador)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (nuevoAdministrador == null)
                throw new ArgumentException("El nuevo administrador no puede ser nulo.");
                
            proyecto.Roles.EstablecerProjectManager(nuevoAdministrador);
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void AgregarTarea(int proyectoId, Tarea tarea)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (tarea == null)
                throw new ArgumentException("La tarea no puede ser nula.");
                
            proyecto.agregarTarea(tarea);
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public void QuitarTarea(int proyectoId, Tarea tarea)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
            
            if (tarea == null)
                throw new ArgumentException("La tarea no puede ser nula.");
                
            proyecto.quitarTarea(tarea);
            _proyectoRepo.Actualizar(proyecto);
        }
        
        public List<Tarea> ObtenerTareasProyecto(int proyectoId)
        {
            ValidarUsuarioLogueado();
            
            var proyecto = ObtenerProyectoConPermiso(proyectoId, false);
            return proyecto.Tareas;
        }
        
        // Métodos helper
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioServicio.UsuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para realizar esta operación.");
        }
        
        private Proyecto ObtenerProyectoConPermiso(int proyectoId, bool requierePermisoEscritura)
        {
            var proyecto = _proyectoRepo.ObtenerPorId(proyectoId);
            
            if (proyecto == null)
                throw new InvalidOperationException("Proyecto no encontrado.");
                
            var usuario = _usuarioServicio.UsuarioLogueado;
            
            if (usuario.Admin)
                return proyecto;
                
            if (requierePermisoEscritura)
            {
                if (!proyecto.PuedeModificar(usuario.Id))
                    throw new InvalidOperationException("No tiene permisos para modificar este proyecto.");
            }
            else
            {
                if (!proyecto.PuedeLeer(usuario.Id))
                    throw new InvalidOperationException("No tiene permisos para ver este proyecto.");
            }
            
            return proyecto;
        }
        
    }
}