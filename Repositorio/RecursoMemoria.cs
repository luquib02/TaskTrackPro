using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class RecursoMemoria
    {
        private readonly IDbContextFactory<SqlContext> _contextFactory;

        public RecursoMemoria(IDbContextFactory<SqlContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public Recurso Agregar(Recurso recurso)
        {
            using var contexto = _contextFactory.CreateDbContext();
            contexto.Recursos.Add(recurso);
            contexto.SaveChanges();
            return recurso;
        }

        public Recurso? ObtenerPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Recursos.Find(id);
        }

        public List<Recurso> ObtenerTodos()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Recursos.ToList();
        }

        public List<Recurso> ObtenerPorTipo(TipoRecurso tipo)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Recursos
                .Where(r => r.Tipo == tipo)
                .ToList();
        }

        public bool Actualizar(Recurso recursoActualizado)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                contexto.Recursos.Update(recursoActualizado);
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
            var recurso = contexto.Recursos.Find(id);
            if (recurso == null) return false;

            contexto.Recursos.Remove(recurso);
            contexto.SaveChanges();
            return true;
        }

        public List<Recurso> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return new List<Recurso>();

            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Recursos
                .Where(r => r.Nombre.Contains(nombre))
                .ToList();
        }
    }
}