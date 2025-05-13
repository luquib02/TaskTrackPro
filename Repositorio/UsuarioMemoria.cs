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
                var admin = new Usuario();
                admin.AgregarId(1);
                admin.AgregarNombre("Admin");
                admin.AgregarApellido("Sistema");
                admin.AgregarEmail("admin@sistema.com");
                admin.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
                admin.AgregarContrasena("Admin123@");
                admin.DarAdmin();

                _usuarios.Add(admin);
            }
        }

        public Usuario Agregar(Usuario usuario)
        {
            // Asignamos el siguiente ID
            int nuevoId = _usuarios.Count > 0 
                ? _usuarios.Max(x => x.Id) + 1 
                : 1;
    
            // Creamos una instancia nueva con métodos en lugar del constructor con parámetros
            Usuario nuevoUsuario = new Usuario();
            nuevoUsuario.AgregarId(nuevoId);
            nuevoUsuario.AgregarNombre(usuario.Nombre);
            nuevoUsuario.AgregarApellido(usuario.Apellido);
            nuevoUsuario.AgregarEmail(usuario.Email);
            nuevoUsuario.AgregarFechaNacimiento(usuario.FechaNacimiento);
            nuevoUsuario.AgregarContrasena(usuario.Contrasena);
    
            // Si el usuario original es admin, establecemos el nuevo como admin también
            if (usuario.Admin)
            {
                nuevoUsuario.DarAdmin();
            }
    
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