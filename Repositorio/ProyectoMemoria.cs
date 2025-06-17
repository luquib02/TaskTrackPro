using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class ProyectoMemoria
    {
        private readonly IDbContextFactory<SqlContext> _contextFactory;

        public ProyectoMemoria(IDbContextFactory<SqlContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

       public Proyecto Agregar(Proyecto proyecto)
       {
            using var contexto = _contextFactory.CreateDbContext();
            
            
            if (proyecto == null)
                throw new ArgumentNullException(nameof(proyecto));
            
            if (proyecto.Roles?.Manager == null)
                throw new InvalidOperationException("El proyecto debe tener un manager asignado.");
            
        
            var managerRastreado = contexto.Usuarios.Find(proyecto.Roles.Manager.Id);
            if (managerRastreado == null)
                throw new InvalidOperationException($"El usuario manager con ID {proyecto.Roles.Manager.Id} no existe.");
            
            proyecto.Roles.Manager = managerRastreado;
            
            // Rastrar el líder si existe
            if (proyecto.Roles.Lider != null)
            {
                var liderRastreado = contexto.Usuarios.Find(proyecto.Roles.Lider.Id);
                if (liderRastreado == null)
                    throw new InvalidOperationException($"El usuario líder con ID {proyecto.Roles.Lider.Id} no existe.");
                
                proyecto.Roles.AgregarLider(liderRastreado);
            }
            
            if (proyecto.Roles.MiembrosNavegacion?.Any() == true)
            {
                var miembrosRastreados = new List<Usuario>();
                foreach (var miembro in proyecto.Roles.MiembrosNavegacion.ToList())
                {
                    var miembroRastreado = contexto.Usuarios.Find(miembro.Id);
                    if (miembroRastreado != null)
                    {
                        miembrosRastreados.Add(miembroRastreado);
                    }
                }
                
                proyecto.Roles.MiembrosNavegacion.Clear();
                foreach (var miembro in miembrosRastreados)
                {
                    proyecto.Roles.MiembrosNavegacion.Add(miembro);
                }
            }
            
            contexto.Proyectos.Add(proyecto);
            
            contexto.SaveChanges();
            
            Console.WriteLine($"✅ Proyecto '{proyecto.Nombre}' creado exitosamente con ID: {proyecto.IdProyecto}");
            return proyecto;
        }

        // Agregar este método en ProyectoMemoria si no existe
        public Usuario? MiembroEnBd(Usuario usuario)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Find(usuario.Id);
        }
        
        // Agregar este método en ProyectoMemoria para un approach más directo
        public bool QuitarMiembrosDirecto(int proyectoId, List<int> idsUsuariosAQuitar)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
        
                // Obtener el proyecto con sus relaciones
                var proyecto = contexto.Proyectos
                    .Include(p => p.Roles)
                    .ThenInclude(r => r.MiembrosNavegacion)
                    .FirstOrDefault(p => p.IdProyecto == proyectoId);
        
                if (proyecto?.Roles == null)
                    return false;
        
                // Encontrar los miembros a quitar
                var miembrosARemover = proyecto.Roles.MiembrosNavegacion
                    .Where(m => idsUsuariosAQuitar.Contains(m.Id))
                    .ToList();
        
                // Remover cada miembro
                foreach (var miembro in miembrosARemover)
                {
                    proyecto.Roles.MiembrosNavegacion.Remove(miembro);
                }
        
                contexto.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error quitando miembros: {ex.Message}");
                return false;
            }
        }
        
        public Proyecto? ObtenerPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Proyectos
                .Include(p => p.Roles)
                .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                .ThenInclude(r => r.Lider)
                .Include(p => p.Roles)
                .ThenInclude(r => r.MiembrosNavegacion)
                .Include(p => p.Tareas)
                .ThenInclude(t => t.RecursosAsignadosNavegacion)
                .Include(p => p.Tareas)
                .ThenInclude(t => t.DependenciasNavegacion)
                .FirstOrDefault(p => p.IdProyecto == id);
        }

        public List<Proyecto> ObtenerTodos()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Lider)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.MiembrosNavegacion)
                .Include(p => p.Tareas)
                .ToList();
        }

        
        
        public List<Proyecto> ObtenerPorAdministrador(int administradorId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Lider)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.MiembrosNavegacion)
                .Include(p => p.Tareas)
                .Where(p => p.Roles.Manager.Id == administradorId)
                .ToList();
        }
        
        public List<Proyecto> ObtenerPorMiembro(int miembroId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Lider)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.MiembrosNavegacion)
                .Include(p => p.Tareas)
                .Where(p => p.Roles.MiembrosNavegacion.Any(miembro => miembro.Id == miembroId))
                .ToList();
        }
        
        public List<Proyecto> ObtenerPorLider(int liderId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Lider)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.MiembrosNavegacion)
                .Include(p => p.Tareas)
                .Where(p => p.Roles.Lider != null && p.Roles.Lider.Id == liderId)
                .ToList();
        }

        public bool Actualizar(Proyecto proyectoActualizado)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                
                // Obtener el proyecto existente con todas sus relaciones
                var proyectoExistente = contexto.Proyectos
                    .Include(p => p.Roles)
                        .ThenInclude(r => r.Manager)
                    .Include(p => p.Roles)
                        .ThenInclude(r => r.Lider)
                    .Include(p => p.Roles)
                        .ThenInclude(r => r.MiembrosNavegacion)
                    .Include(p => p.Tareas)
                        .ThenInclude(t => t.RecursosAsignadosNavegacion)
                    .Include(p => p.Tareas)
                        .ThenInclude(t => t.DependenciasNavegacion)
                    .FirstOrDefault(p => p.IdProyecto == proyectoActualizado.IdProyecto);
                
                if (proyectoExistente == null)
                {
                    return false;
                }
                
                // Actualizar propiedades escalares del proyecto
                contexto.Entry(proyectoExistente).CurrentValues.SetValues(proyectoActualizado);
                
                // Actualizar Roles si existe
                if (proyectoActualizado.Roles != null && proyectoExistente.Roles != null)
                {
                    // Actualizar el Manager si cambió
                    if (proyectoActualizado.Roles.Manager != null)
                    {
                        var nuevoManager = contexto.Usuarios.Find(proyectoActualizado.Roles.Manager.Id);
                        if (nuevoManager != null)
                        {
                            proyectoExistente.Roles.Manager = nuevoManager;
                        }
                    }
                    
                    // Actualizar el Líder
                    if (proyectoActualizado.Roles.Lider != null)
                    {
                        var nuevoLider = contexto.Usuarios.Find(proyectoActualizado.Roles.Lider.Id);
                        if (nuevoLider != null)
                        {
                            proyectoExistente.Roles.AgregarLider(nuevoLider);
                        }
                    }
                    else
                    {
                        proyectoExistente.Roles.AgregarLider(null);
                    }
                    
                    // Actualizar la colección de miembros
                    if (proyectoActualizado.Roles.MiembrosNavegacion != null)
                    {
                        // Limpiar la colección existente
                        proyectoExistente.Roles.MiembrosNavegacion.Clear();
                        
                        // Agregar los nuevos miembros
                        foreach (var miembro in proyectoActualizado.Roles.MiembrosNavegacion)
                        {
                            var miembroRastreado = contexto.Usuarios.Find(miembro.Id);
                            if (miembroRastreado != null)
                            {
                                proyectoExistente.Roles.MiembrosNavegacion.Add(miembroRastreado);
                            }
                        }
                    }
                }
                
                // Actualizar Tareas
                if (proyectoActualizado.Tareas != null)
                {
                    // Eliminar tareas que ya no están
                    var tareasAEliminar = proyectoExistente.Tareas
                        .Where(t => !proyectoActualizado.Tareas.Any(ta => ta.Id == t.Id))
                        .ToList();
                    
                    foreach (var tarea in tareasAEliminar)
                    {
                        proyectoExistente.Tareas.Remove(tarea);
                    }
                    
                    // Actualizar o agregar tareas
                    foreach (var tareaActualizada in proyectoActualizado.Tareas)
                    {
                        var tareaExistente = proyectoExistente.Tareas
                            .FirstOrDefault(t => t.Id == tareaActualizada.Id);
                        
                        if (tareaExistente != null)
                        {
                            // Actualizar propiedades de la tarea existente
                            contexto.Entry(tareaExistente).CurrentValues.SetValues(tareaActualizada);
                            
                            // Actualizar recursos asignados
                            tareaExistente.RecursosAsignadosNavegacion.Clear();
                            foreach (var recurso in tareaActualizada.RecursosAsignadosNavegacion)
                            {
                                var recursoRastreado = contexto.Recursos.Find(recurso.IdRecurso);
                                if (recursoRastreado != null)
                                {
                                    tareaExistente.RecursosAsignadosNavegacion.Add(recursoRastreado);
                                }
                            }
                            
                            // Actualizar dependencias
                            tareaExistente.DependenciasNavegacion.Clear();
                            foreach (var dependencia in tareaActualizada.DependenciasNavegacion)
                            {
                                var dependenciaRastreada = proyectoExistente.Tareas
                                    .FirstOrDefault(t => t.Id == dependencia.Id);
                                if (dependenciaRastreada != null)
                                {
                                    tareaExistente.DependenciasNavegacion.Add(dependenciaRastreada);
                                }
                            }
                        }
                        else if (tareaActualizada.Id == 0)
                        {
                            // Es una tarea nueva
                            tareaActualizada.ProyectoId = proyectoExistente.IdProyecto;
                            proyectoExistente.Tareas.Add(tareaActualizada);
                        }
                    }
                }
                
                contexto.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error actualizando proyecto: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }
        
        public bool Eliminar(int id)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                var proyecto = contexto.Proyectos
                    .Include(p => p.Roles)
                    .Include(p => p.Tareas)
                        .ThenInclude(t => t.RecursosAsignadosNavegacion)
                    .FirstOrDefault(p => p.IdProyecto == id);
                
                if (proyecto == null)
                {
                    return false;
                }
                
                // EF se encarga de eliminar las entidades relacionadas en cascada
                contexto.Proyectos.Remove(proyecto);
                contexto.SaveChanges();
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AgregarTareaAProyecto(int proyectoId, Tarea tarea)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                var proyecto = contexto.Proyectos
                    .Include(p => p.Tareas)
                    .FirstOrDefault(p => p.IdProyecto == proyectoId);
                
                if (proyecto == null)
                {
                    return false;
                }
                
                proyecto.agregarTarea(tarea);
                contexto.SaveChanges();
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}