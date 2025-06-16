using Dominio;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Repositorio
{
    public class UsuarioMemoria
    {
        private readonly IDbContextFactory<SqlContext> _contextFactory;

        public UsuarioMemoria(IDbContextFactory<SqlContext> contextFactory)
        {
            _contextFactory = contextFactory;
            AgregarUsuarioAdmin();
        }

        private void AgregarUsuarioAdmin()
        {
            using var contexto = _contextFactory.CreateDbContext();
            
            // ✅ VERIFICAR SI YA EXISTE
            if (!contexto.Usuarios.Any(u => u.Email == "admin@sistema.com"))
            {
                Usuario admin = new Usuario();
                admin.AgregarNombre("Admin");
                admin.AgregarApellido("Sistema");
                admin.AgregarEmail("admin@sistema.com");
                admin.AgregarContrasena("Admin123@");
                admin.AgregarFechaNacimiento(new DateTime(2000, 1, 1));
                admin.DarAdmin();
        
                contexto.Usuarios.Add(admin);
                contexto.SaveChanges();
        
                Console.WriteLine("✅ Usuario admin creado exitosamente");
            }
            else
            {
                Console.WriteLine("✅ Usuario admin ya existe");
            }
        }
        
        public Usuario Agregar(Usuario usuario)
        {
            using var contexto = _contextFactory.CreateDbContext();
            contexto.Usuarios.Add(usuario);
            contexto.SaveChanges();
            return usuario;
        }

        public Usuario? ObtenerPorEmail(string email)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Include(u => u.Notificaciones).FirstOrDefault(u => u.Email == email);
        }

        public Usuario? ObtenerPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Include(u => u.Notificaciones).FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> Usuarios()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.ToList();
        }
        
        public List<Usuario> ObtenerTodos()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Include(u => u.Notificaciones).ToList();
        }

        public List<Usuario> ObtenerAdministradores()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Where(u => u.Admin).ToList();
        }

        public List<Usuario> ObtenerUsuariosNormales()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Where(u => !u.Admin).ToList();
        }

        public bool ExisteUsuario(string email)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Any(u => u.Email == email);
        }

        public bool ExisteUsuarioPorId(int id)
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Any(u => u.Id == id);
        }

        public bool Actualizar(Usuario usuarioActualizado)
        {
            try
            {
                using var contexto = _contextFactory.CreateDbContext();
                contexto.Usuarios.Update(usuarioActualizado);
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
            var usuario = contexto.Usuarios.Find(id);
            if (usuario == null) return false;

            contexto.Usuarios.Remove(usuario);
            contexto.SaveChanges();
            return true;
        }

        public bool CambiarContrasena(int id, string nuevaContrasena)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var usuario = contexto.Usuarios.Find(id);
            if (usuario == null) return false;

            try
            {
                usuario.ModificarContrasena(nuevaContrasena);
                contexto.SaveChanges();
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public bool ModificarPermisoAdmin(int id, bool esAdmin)
        {
            using var contexto = _contextFactory.CreateDbContext();
            var usuario = contexto.Usuarios.Find(id);
            
            if (usuario == null)
            {
                return false;
            }
            
            usuario.ModificarPermisoAdmin(esAdmin);
            contexto.SaveChanges();
            return true;
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return new List<Usuario>();

            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios
                .Where(u => u.Nombre.Contains(nombre) || u.Apellido.Contains(nombre))
                .ToList();
        }

        public int ContarUsuarios()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Count();
        }

        public int ContarAdministradores()
        {
            using var contexto = _contextFactory.CreateDbContext();
            return contexto.Usuarios.Count(u => u.Admin);
        }
    }
}