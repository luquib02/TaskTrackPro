using Dominio;

namespace Repositorio
{
    public class RecursoMemoria
    {
        private readonly SqlContext _contexto;

        public RecursoMemoria(SqlContext contexto)
        {
            _contexto = contexto;
        }

        public Recurso Agregar(Recurso recurso)
        {
           _contexto.Recursos.Add(recurso);
           _contexto.SaveChanges();
           return recurso;
        }

        public Recurso ObtenerPorId(int id)
        {
            return _contexto.Recursos.Find(id);
        }

        public List<Recurso> ObtenerTodos()
        {
            return _contexto.Recursos.ToList();
        }

        public List<Recurso> ObtenerPorTipo(TipoRecurso tipo)
        {
            return _contexto.Recursos
                .Where(r => r.Tipo == tipo)
                .ToList();
        }

        public bool Actualizar(Recurso recursoActualizado)
        {
            try
            {
                _contexto.Recursos.Update(recursoActualizado);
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
            var recurso = _contexto.Recursos.Find(id);
            if (recurso == null) return false;

            _contexto.Recursos.Remove(recurso);
            _contexto.SaveChanges();
            return true;
        }

        public List<Recurso> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return new List<Recurso>();

            return _contexto.Recursos
                .Where(r => r.Nombre.Contains(nombre))
                .ToList();
        }
    }
}