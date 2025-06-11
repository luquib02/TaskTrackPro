using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class ProyectoMemoria
    {
        private SqlContext _contexto;

        public ProyectoMemoria(SqlContext contexto)
        {
            _contexto = contexto;
        }

        public Proyecto Agregar(Proyecto proyecto)
        {
            // EF se encarga automáticamente de asignar el ID
            _contexto.Proyectos.Add(proyecto);
            _contexto.SaveChanges();
            
            return proyecto;
        }

        public Proyecto ObtenerPorId(int id)
        {
            return _contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Miembros)
                .Include(p => p.Tareas)
                    .ThenInclude(t => t.RecursosAsignados)
                .Include(p => p.Tareas)
                    .ThenInclude(t => t.Dependencias)
                .FirstOrDefault(p => p.IdProyecto == id);
        }

        public List<Proyecto> ObtenerTodos()
        {
            return _contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Miembros)
                .Include(p => p.Tareas)
                .ToList();
        }

        public List<Proyecto> ObtenerPorAdministrador(int administradorId)
        {
            return _contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Miembros)
                .Include(p => p.Tareas)
                .Where(p => p.Roles.Manager.Id == administradorId)
                .ToList();
        }

        public List<Proyecto> ObtenerPorMiembro(int miembroId)
        {
            return _contexto.Proyectos
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Manager)
                .Include(p => p.Roles)
                    .ThenInclude(r => r.Miembros)
                .Include(p => p.Tareas)
                .Where(p => p.Roles.Miembros.Any(miembro => miembro.Id == miembroId))
                .ToList();
        }

        public bool Actualizar(Proyecto proyectoActualizado)
        {
            try
            {
                var proyectoExistente = _contexto.Proyectos
                    .Include(p => p.Roles)
                        .ThenInclude(r => r.Manager)
                    .Include(p => p.Roles)
                        .ThenInclude(r => r.Miembros)
                    .Include(p => p.Tareas)
                    .FirstOrDefault(p => p.IdProyecto == proyectoActualizado.IdProyecto);
                
                if (proyectoExistente == null)
                {
                    return false;
                }
                
                // Actualizar propiedades del proyecto
                _contexto.Entry(proyectoExistente).CurrentValues.SetValues(proyectoActualizado);
                
                // Actualizar roles si es necesario
                if (proyectoActualizado.Roles != null)
                {
                    if (proyectoExistente.Roles == null)
                    {
                        proyectoExistente.Roles = proyectoActualizado.Roles;
                    }
                    else
                    {
                        // Actualizar manager
                        proyectoExistente.Roles.Manager = proyectoActualizado.Roles.Manager;
                        
                        // Actualizar miembros
                        proyectoExistente.Roles.Miembros.Clear();
                        foreach (var miembro in proyectoActualizado.Roles.Miembros)
                        {
                            proyectoExistente.Roles.Miembros.Add(miembro);
                        }
                    }
                }
                
                // Actualizar tareas si es necesario
                if (proyectoActualizado.Tareas != null)
                {
                    proyectoExistente.Tareas.Clear();
                    foreach (var tarea in proyectoActualizado.Tareas)
                    {
                        proyectoExistente.Tareas.Add(tarea);
                    }
                }
                
                _contexto.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                var proyecto = _contexto.Proyectos
                    .Include(p => p.Roles)
                    .Include(p => p.Tareas)
                        .ThenInclude(t => t.RecursosAsignados)
                    .FirstOrDefault(p => p.IdProyecto == id);
                
                if (proyecto == null)
                {
                    return false;
                }
                
                // EF se encarga de eliminar las entidades relacionadas en cascada
                _contexto.Proyectos.Remove(proyecto);
                _contexto.SaveChanges();
                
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
                var proyecto = ObtenerPorId(proyectoId);
                
                if (proyecto == null)
                {
                    return false;
                }
                
                proyecto.agregarTarea(tarea);
                _contexto.SaveChanges();
                
                return true;
            }
            catch
            {
                return false;
            }
        }
        
    }
}