using Dominio;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class UsuarioMemoria
    {
        private readonly SqlContext _contexto;

        public UsuarioMemoria(SqlContext contexto)
        {
            _contexto = contexto;
            AgregarUsuarioAdmin();
        }

        private void AgregarUsuarioAdmin()
        {
            // ✅ VERIFICAR SI YA EXISTE
            if (!_contexto.Usuarios.Any(u => u.Email == "admin@sistema.com"))
            {
                Usuario admin = new Usuario();
                admin.AgregarNombre("Admin");
                admin.AgregarApellido("Sistema");
                admin.AgregarEmail("admin@sistema.com");
                admin.AgregarContrasena("Admin123@");
                admin.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
                admin.DarAdmin();
        
                _contexto.Usuarios.Add(admin);
                _contexto.SaveChanges();
        
                Console.WriteLine("✅ Usuario admin creado exitosamente");
            }
            else
            {
                Console.WriteLine("✅ Usuario admin ya existe");
            }
        }
        public Usuario Agregar(Usuario usuario)
        {
            _contexto.Usuarios.Add(usuario);
            _contexto.SaveChanges();
            return usuario;
        }

        public Usuario? ObtenerPorEmail(string email)
        {
            return _contexto.Usuarios.Include(u => u.Notificaciones).FirstOrDefault(u => u.Email == email);
        }

        public Usuario? ObtenerPorId(int id)
        {
            return _contexto.Usuarios.Include(u => u.Notificaciones).FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> Usuarios()
        {
            return _contexto.Usuarios.ToList();
        }
        
        public List<Usuario> ObtenerTodos()
        {
            return _contexto.Usuarios.Include(u => u.Notificaciones).ToList();
        }

        public List<Usuario> ObtenerAdministradores()
        {
            return _contexto.Usuarios.Where(u => u.Admin).ToList();
        }

        public List<Usuario> ObtenerUsuariosNormales()
        {
            return _contexto.Usuarios.Where(u => !u.Admin).ToList();
        }

        public bool ExisteUsuario(string email)
        {
            return _contexto.Usuarios.Any(u => u.Email == email);
        }

        public bool ExisteUsuarioPorId(int id)
        {
            return _contexto.Usuarios.Any(u => u.Id == id);
        }

        public bool Actualizar(Usuario usuarioActualizado)
        {
            try
            {
                _contexto.Usuarios.Update(usuarioActualizado);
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
            var usuario = _contexto.Usuarios.Find(id);
            if (usuario == null) return false;

            _contexto.Usuarios.Remove(usuario);
            _contexto.SaveChanges();
            return true;
        }

        public bool CambiarContrasena(int id, string nuevaContrasena)
        {
            var usuario = _contexto.Usuarios.Find(id);
            if (usuario == null) return false;

            try
            {
                usuario.ModificarContrasena(nuevaContrasena);
                _contexto.SaveChanges();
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
                return new List<Usuario>();

            return _contexto.Usuarios
                .Where(u => u.Nombre.Contains(nombre) || u.Apellido.Contains(nombre))
                .ToList();
        }

        public int ContarUsuarios()
        {
            return _contexto.Usuarios.Count();
        }

        public int ContarAdministradores()
        {
            return _contexto.Usuarios.Count(u => u.Admin);
        }

        // public void LimpiarTodo() // utilizado por RepositorioTests, intentanr quitar, porque es para sacar lo hecho
        // {
        //     _usuarios.Clear();
        // }
    }
}