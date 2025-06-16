using Dominio;
using Repositorio;

namespace Logica
{
    public class ProyectoServicio
    {
        private readonly ProyectoMemoria _proyectoRepo;
        private readonly UsuarioServicio _usuarioServicio;
        private readonly UsuarioMemoria _usuarioRepo;
        
        // Constructor con inyección de dependencias
        public ProyectoServicio(ProyectoMemoria proyectoRepo, UsuarioMemoria usuarioRepo, UsuarioServicio usuarioServicio)
        {
            _proyectoRepo = proyectoRepo ?? throw new ArgumentNullException(nameof(proyectoRepo));
            _usuarioRepo = usuarioRepo ?? throw new ArgumentNullException(nameof(usuarioRepo));
            _usuarioServicio = usuarioServicio ?? throw new ArgumentNullException(nameof(usuarioServicio));
        }
        
        public Proyecto CrearProyecto(string nombre, string descripcion, DateTime fechaInicio,
            DateTime fechaFin, List<Usuario> miembros = null)
        {
            ValidarUsuarioLogueado();
    
            // Obtener usuario manager desde la BD para asegurar que esté rastreado
            var usuarioManager = _usuarioRepo.ObtenerPorId(_usuarioServicio.UsuarioLogueado.Id);
    
            if (usuarioManager == null)
            {
                throw new InvalidOperationException($"El usuario con ID {_usuarioServicio.UsuarioLogueado.Id} no existe en la base de datos.");
            }
    
            var nuevoProyecto = new Proyecto();
            nuevoProyecto.ModificarNombre(nombre);
            nuevoProyecto.ModificarDescripcion(descripcion);
            nuevoProyecto.ModificarFechaInicio(fechaInicio);
            nuevoProyecto.ModificarFechaFin(fechaFin);
    
            // Crear roles con usuario rastreado por EF
            var roles = new Roles(usuarioManager);
    
            if (miembros != null && miembros.Any())
            {
                // Obtener miembros desde la BD para asegurar que estén rastreados
                var miembrosRastreados = new List<Usuario>();
                foreach (var miembro in miembros)
                {
                    var miembroEnBd = _usuarioRepo.ObtenerPorId(miembro.Id);
                    if (miembroEnBd != null && miembroEnBd.Id != usuarioManager.Id) // Evitar duplicar el manager
                    {
                        miembrosRastreados.Add(miembroEnBd);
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
    
            // Obtener los miembros desde la BD para asegurar que estén rastreados
            var miembrosRastreados = new List<Usuario>();
            foreach (var miembro in nuevosmiembros)
            {
                var miembroEnBd = _usuarioRepo.ObtenerPorId(miembro.Id);
                if (miembroEnBd != null)
                {
                    // Verificar que no esté ya en el proyecto
                    if (!proyecto.Roles.MiembrosNavegacion.Any(m => m.Id == miembroEnBd.Id))
                    {
                        miembrosRastreados.Add(miembroEnBd);
                    }
                }
            }
    
            if (miembrosRastreados.Any())
            {
                proyecto.Roles.AgregarMiembro(miembrosRastreados);
                _proyectoRepo.Actualizar(proyecto);
            }
        }
        
        public void QuitarMiembros(int proyectoId, List<Usuario> miembrosAQuitar)
{
    ValidarUsuarioLogueado();
    
    if (miembrosAQuitar == null || !miembrosAQuitar.Any())
        throw new ArgumentException("La lista de miembros a quitar no puede estar vacía.");
    
    // Primero obtenemos el proyecto con permisos
    var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
    
    // Validar que no se intente quitar al manager
    var managerId = proyecto.Roles?.Manager?.Id ?? 0;
    var idsAQuitar = miembrosAQuitar.Select(m => m.Id).ToList();
    
    if (idsAQuitar.Contains(managerId))
    {
        throw new InvalidOperationException("No se puede quitar al manager del proyecto. Debe cambiar el manager primero.");
    }
    
    // Verificar cuáles de los usuarios a quitar realmente son miembros
    var miembrosActuales = proyecto.Roles.MiembrosNavegacion.Select(m => m.Id).ToList();
    var idsValidosAQuitar = idsAQuitar.Where(id => miembrosActuales.Contains(id)).ToList();
    
    if (!idsValidosAQuitar.Any())
    {
        throw new InvalidOperationException("Ninguno de los usuarios especificados es miembro del proyecto.");
    }
    
    // Opción 1: Si el método anterior no funciona, usar este approach
    // que crea una nueva lista sin los miembros a quitar
    var nuevosMiembros = proyecto.Roles.MiembrosNavegacion
        .Where(m => !idsValidosAQuitar.Contains(m.Id))
        .ToList();
    
    proyecto.Roles.MiembrosNavegacion.Clear();
    foreach (var miembro in nuevosMiembros)
    {
        proyecto.Roles.MiembrosNavegacion.Add(miembro);
    }
    
    _proyectoRepo.Actualizar(proyecto);
    
    // Log para debugging
    Console.WriteLine($"✅ Se quitaron {idsValidosAQuitar.Count} miembros del proyecto {proyecto.Nombre}");
    Console.WriteLine($"📊 Miembros restantes: {proyecto.Roles.MiembrosNavegacion.Count}");
}

// Método alternativo para quitar un solo miembro (más simple)
public void QuitarMiembro(int proyectoId, int usuarioId)
{
    ValidarUsuarioLogueado();
    
    var proyecto = ObtenerProyectoConPermiso(proyectoId, true);
    
    if (proyecto.Roles?.Manager?.Id == usuarioId)
    {
        throw new InvalidOperationException("No se puede quitar al manager del proyecto. Debe cambiar el manager primero.");
    }
    
    var miembroAQuitar = proyecto.Roles.MiembrosNavegacion.FirstOrDefault(m => m.Id == usuarioId);
    
    if (miembroAQuitar == null)
    {
        throw new InvalidOperationException("El usuario no es miembro del proyecto.");
    }
    
    proyecto.Roles.MiembrosNavegacion.Remove(miembroAQuitar);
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