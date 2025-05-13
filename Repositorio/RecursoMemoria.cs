using Dominio;

using System.Collections.Generic;
using System.Linq;

namespace Repositorio
{
    public class RecursoMemoria
    {
        private List<Recurso> _recursos;

        public RecursoMemoria()
        {
            _recursos = new List<Recurso>();
        }

        public Recurso Agregar(Recurso recurso)
        {
            // Asignamos el siguiente ID
            int nuevoId = _recursos.Count > 0 
                ? _recursos.Max(r => r.IdRecurso) + 1 
                : 1;
            
            recurso.IdRecurso = nuevoId;
            _recursos.Add(recurso);
            
            return recurso;
        }

        public Recurso ObtenerPorId(int id)
        {
            return _recursos.FirstOrDefault(r => r.IdRecurso == id);
        }

        public List<Recurso> ObtenerTodos()
        {
            return _recursos.ToList();
        }

        public List<Recurso> ObtenerPorTipo(TipoRecurso tipo)
        {
            return _recursos.Where(r => r.Tipo == tipo).ToList();
        }

        public bool Actualizar(Recurso recursoActualizado)
        {
            var indice = _recursos.FindIndex(r => r.IdRecurso == recursoActualizado.IdRecurso);
            
            if (indice == -1)
            {
                return false;
            }
            
            _recursos[indice] = recursoActualizado;
            return true;
        }

        public bool Eliminar(int id)
        {
            var recurso = _recursos.FirstOrDefault(r => r.IdRecurso == id);
            
            if (recurso == null)
            {
                return false;
            }
            
            return _recursos.Remove(recurso);
        }

        public bool ExisteRecurso(int id)
        {
            return _recursos.Any(r => r.IdRecurso == id);
        }

        public List<Recurso> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return new List<Recurso>();
            }

            return _recursos
                .Where(r => r.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}