// Repositorio/UsuarioMemoria.cs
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

        public List<Usuario> ObtenerTodos()
        {
            return _usuarios.ToList();
        }

        public bool ExisteUsuario(string email)
        {
            return _usuarios.Any(u => u.Email == email);
        }
    }
}