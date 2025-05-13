using System;
using System.Collections.Generic;
using System.Linq;
using Dominio;

namespace Repositorio
{
    public class UsuarioMemoria
    {
        private List<Usuario> _usuarios;

        public UsuarioMemoria(bool esModoTest = false)
        {
            _usuarios = new List<Usuario>();
            
            if (!esModoTest)
            {
                AgregarUsuarioAdmin();
            }
        }

        private void AgregarUsuarioAdmin()
        {
            if (!ExisteUsuario("admin@sistema.com"))
            {
                // Usar el constructor completo para crear el usuario admin
                var admin = new Usuario(
                    1,
                    true,
                    "Admin",
                    "Sistema",
                    "admin@sistema.com",
                    new DateTime(2000, 1, 1),
                    "Admin123@"
                );
                
                _usuarios.Add(admin);
            }
        }

        public Usuario Agregar(Usuario usuario)
        {
            // Asignamos el siguiente ID
            int nuevoId = _usuarios.Count > 0 
                ? _usuarios.Max(x => x.Id) + 1 
                : 1;
            
            // Creamos una instancia nueva con el ID actualizado
            Usuario nuevoUsuario = new Usuario(
                nuevoId,
                usuario.Admin,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Email,
                usuario.FechaNacimiento,
                usuario.Contrasena
            );
            
            _usuarios.Add(nuevoUsuario);
            return nuevoUsuario;
        }

        public Usuario ObtenerPorEmail(string email)
        {
            return _usuarios.FirstOrDefault(u => u.Email == email);
        }

        public Usuario ObtenerPorId(int id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> ObtenerTodos()
        {
            return _usuarios.ToList();
        }

        public List<Usuario> ObtenerAdministradores()
        {
            return _usuarios.Where(u => u.Admin).ToList();
        }

        public List<Usuario> ObtenerUsuariosNormales()
        {
            return _usuarios.Where(u => !u.Admin).ToList();
        }

        public bool ExisteUsuario(string email)
        {
            return _usuarios.Any(u => u.Email == email);
        }

        public bool ExisteUsuarioPorId(int id)
        {
            return _usuarios.Any(u => u.Id == id);
        }

        public bool Actualizar(Usuario usuarioActualizado)
        {
            var indice = _usuarios.FindIndex(u => u.Id == usuarioActualizado.Id);
            
            if (indice == -1)
            {
                return false;
            }
            
            _usuarios[indice] = usuarioActualizado;
            return true;
        }

        public bool Eliminar(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            
            if (usuario == null)
            {
                return false;
            }
            
            return _usuarios.Remove(usuario);
        }

        public bool CambiarContrasena(int id, string nuevaContrasena)
        {
            var usuario = ObtenerPorId(id);
            
            if (usuario == null)
            {
                return false;
            }
            
            try
            {
                usuario.ModificarContrasena(nuevaContrasena);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public bool ModificarPermisoAdmin(int id, bool esAdmin)
        {
            var usuario = ObtenerPorId(id);
            
            if (usuario == null)
            {
                return false;
            }
            
            usuario.ModificarPermisoAdmin(esAdmin);
            return true;
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return new List<Usuario>();
            }
            
            return _usuarios
                .Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase) ||
                           u.Apellido.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public int ContarUsuarios()
        {
            return _usuarios.Count;
        }

        public int ContarAdministradores()
        {
            return _usuarios.Count(u => u.Admin);
        }

        public void LimpiarTodo()
        {
            _usuarios.Clear();
        }
    }
}