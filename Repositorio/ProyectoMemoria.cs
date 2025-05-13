using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repositorio
{
    public class ProyectoMemoria
    {
        private List<Proyecto> _proyectos;

        public ProyectoMemoria()
        {
            _proyectos = new List<Proyecto>();
        }

        public Proyecto Agregar(Proyecto proyecto)
        {
            // Asignamos el siguiente ID
            int nuevoId = _proyectos.Count > 0 
                ? _proyectos.Max(p => p.IdProyecto) + 1 
                : 1;
            
            proyecto.IdProyecto = nuevoId;
            _proyectos.Add(proyecto);
            
            return proyecto;
        }

        public Proyecto ObtenerPorId(int id)
        {
            return _proyectos.FirstOrDefault(p => p.IdProyecto == id);
        }

        public List<Proyecto> ObtenerTodos()
        {
            return _proyectos.ToList();
        }

        public List<Proyecto> ObtenerPorAdministrador(int administradorId)
        {
            return _proyectos.Where(p => p.Roles.Manager.Id == administradorId).ToList();
        }

        public List<Proyecto> ObtenerPorMiembro(int miembroId)
        {
            return _proyectos.Where(p => p.Roles.Miembros.Any(miembro => miembro.Id == miembroId)).ToList();
        }

        public bool Actualizar(Proyecto proyectoActualizado)
        {
            var indice = _proyectos.FindIndex(p => p.IdProyecto == proyectoActualizado.IdProyecto);
            
            if (indice == -1)
            {
                return false;
            }
            
            _proyectos[indice] = proyectoActualizado;
            return true;
        }

        public bool Eliminar(int id)
        {
            var proyecto = _proyectos.FirstOrDefault(p => p.IdProyecto == id);
            
            if (proyecto == null)
            {
                return false;
            }
            
            return _proyectos.Remove(proyecto);
        }

        public bool AgregarTareaAProyecto(int proyectoId, Tarea tarea)
        {
            var proyecto = ObtenerPorId(proyectoId);
            
            if (proyecto == null)
            {
                return false;
            }
            
            proyecto.agregarTarea(tarea);
            return true;
        }

        public bool QuitarTareaDeProyecto(int proyectoId, Tarea tarea)
        {
            var proyecto = ObtenerPorId(proyectoId);
            
            if (proyecto == null)
            {
                return false;
            }
            
            proyecto.quitarTarea(tarea);
            return true;
        }

        public bool ExisteProyecto(int id)
        {
            return _proyectos.Any(p => p.IdProyecto == id);
        }
    }
}