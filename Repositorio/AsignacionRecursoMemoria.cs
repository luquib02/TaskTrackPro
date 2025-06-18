using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class AsignacionRecursoMemoria
    {
        private readonly IDbContextFactory<SqlContext> _contextFactory;

        public AsignacionRecursoMemoria(IDbContextFactory<SqlContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public AsignacionRecurso Agregar(AsignacionRecurso asignacion)
        {
            using var contexto = _contextFactory.CreateDbContext();
            contexto.AsignacionesRecursos.Add(asignacion);
            contexto.SaveChanges();
            return asignacion;
        }

        public AsignacionRecurso? ObtenerPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.AsignacionesRecursos
                .Include(a => a.Recurso)
                .Include(a => a.Tarea)
                .Include(a => a.Proyecto)
                .FirstOrDefault(a => a.Id == id);
        }

        public List<AsignacionRecurso> ObtenerPorRecurso(int recursoId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.AsignacionesRecursos
                .Include(a => a.Recurso)
                .Include(a => a.Tarea)
                .Include(a => a.Proyecto)
                .Where(a => a.RecursoId == recursoId)
                .OrderBy(a => a.FechaInicio)
                .ToList();
        }

        public List<AsignacionRecurso> ObtenerPorProyecto(int proyectoId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.AsignacionesRecursos
                .Include(a => a.Recurso)
                .Include(a => a.Tarea)
                .Include(a => a.Proyecto)
                .Where(a => a.ProyectoId == proyectoId)
                .OrderBy(a => a.FechaInicio)
                .ToList();
        }

        public List<AsignacionRecurso> ObtenerPorTarea(int tareaId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.AsignacionesRecursos
                .Include(a => a.Recurso)
                .Include(a => a.Tarea)
                .Include(a => a.Proyecto)
                .Where(a => a.TareaId == tareaId)
                .ToList();
        }

        public List<AsignacionRecurso> ObtenerPorRecursoEnPeriodo(int recursoId, DateTime fechaInicio, DateTime fechaFin)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.AsignacionesRecursos
                .Include(a => a.Recurso)
                .Include(a => a.Tarea)
                .Include(a => a.Proyecto)
                .Where(a => a.RecursoId == recursoId && 
                           a.FechaInicio < fechaFin && 
                           a.FechaFin > fechaInicio)
                .OrderBy(a => a.FechaInicio)
                .ToList();
        }

        public bool Actualizar(AsignacionRecurso asignacion)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                contexto.AsignacionesRecursos.Update(asignacion);
                contexto.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var asignacion = contexto.AsignacionesRecursos.Find(id);
            if (asignacion == null) return false;

            contexto.AsignacionesRecursos.Remove(asignacion);
            contexto.SaveChanges();
            return true;
        }

        public void EliminarPorTarea(int tareaId)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var asignaciones = contexto.AsignacionesRecursos
                .Where(a => a.TareaId == tareaId)
                .ToList();
            
            contexto.AsignacionesRecursos.RemoveRange(asignaciones);
            contexto.SaveChanges();
        }

        public int ObtenerCantidadAsignadaEnPeriodo(int recursoId, DateTime fechaInicio, DateTime fechaFin)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var asignaciones = contexto.AsignacionesRecursos
                .Where(a => a.RecursoId == recursoId && 
                           a.FechaInicio < fechaFin && 
                           a.FechaFin > fechaInicio)
                .ToList();
            
            return asignaciones.Any() ? asignaciones.Max(a => a.CantidadAsignada) : 0;
        }
    }
}