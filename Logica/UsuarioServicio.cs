using Dominio;
using Repositorio;
using System.Text;

namespace Logica
{
    public class UsuarioServicio
    {
        private readonly UsuarioMemoria _usuarioRepo;
        private readonly NotificacionMemoria _notificacionRepo;
        
        // Para implementar el singleton del usuario logueado
        private static Usuario _usuarioLogueado;
        
        public UsuarioServicio(UsuarioMemoria usuarioRepo, NotificacionMemoria notificacionRepo)
        {
            _usuarioRepo = usuarioRepo ?? throw new ArgumentNullException(nameof(usuarioRepo));
            _notificacionRepo = notificacionRepo ?? throw new ArgumentNullException(nameof(notificacionRepo));
        }
        
        public Usuario UsuarioLogueado => _usuarioLogueado;
        
        public Usuario Login(string email, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.");
                
            if (string.IsNullOrWhiteSpace(contrasena))
                throw new ArgumentException("La contraseña no puede estar vacía.");
                
            var usuario = _usuarioRepo.ObtenerPorEmail(email);
            
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
                
            if (!usuario.VerificarContrasena(contrasena))
                throw new InvalidOperationException("Contraseña incorrecta.");
                
            _usuarioLogueado = usuario;
            return usuario;
        }
        
        public void Logout()
        {
            _usuarioLogueado = null;
        }
        
        public Usuario CrearUsuario(string nombre, string apellido, string email, 
            DateTime fechaNacimiento, string contrasena, bool esAdmin = false)
        {
            ValidarPermisoAdministrador();
            
            if (_usuarioRepo.ExisteUsuario(email))
                throw new InvalidOperationException($"Ya existe un usuario con el email {email}.");
                
            var nuevoUsuario = new Usuario(0, esAdmin, nombre, apellido, email, 
                fechaNacimiento, contrasena);
                
            return _usuarioRepo.Agregar(nuevoUsuario);
        }
        
        public void ActualizarUsuario(int id, string nombre, string apellido, string email)
        {
            ValidarPermisoAdministrador();
            
            var usuario = _usuarioRepo.ObtenerPorId(id);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
                
            usuario.ModificarNombre(nombre);
            usuario.ModificarApellido(apellido);
            usuario.ModificarEmail(email);
            
            _usuarioRepo.Actualizar(usuario);
        }
        
        public void EliminarUsuario(int id)
        {
            ValidarPermisoAdministrador();
            
            if (_usuarioLogueado?.Id == id)
                throw new InvalidOperationException("No puede eliminar el usuario logueado.");
                
            if (!_usuarioRepo.Eliminar(id))
                throw new InvalidOperationException("Usuario no encontrado.");
                
            // Eliminar notificaciones del usuario
            _notificacionRepo.EliminarTodasPorUsuario(id);
        }
        
        public void CambiarContrasena(int id, string nuevaContrasena)
        {
            // Solo un admin o el propio usuario pueden cambiar la contraseña
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado para cambiar una contraseña.");
                
            if (!_usuarioLogueado.Admin && _usuarioLogueado.Id != id)
                throw new InvalidOperationException("No tiene permisos para cambiar esta contraseña.");
                
            if (!_usuarioRepo.CambiarContrasena(id, nuevaContrasena))
                throw new InvalidOperationException("Usuario no encontrado.");
        }
        
        public void ModificarPermisoAdmin(int id, bool esAdmin)
        {
            ValidarPermisoAdministrador();
            
            if (_usuarioLogueado?.Id == id && !esAdmin)
                throw new InvalidOperationException("No puede quitarse sus propios permisos de administrador.");
                
            if (!_usuarioRepo.ModificarPermisoAdmin(id, esAdmin))
                throw new InvalidOperationException("Usuario no encontrado.");
        }
        
        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            ValidarPermisoAdministrador();
            return _usuarioRepo.ObtenerTodos();
        }
        
        public Usuario ObtenerUsuarioPorId(int id)
        {
            // Un admin puede ver cualquier usuario, otros solo pueden verse a sí mismos
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado.");
                
            if (!_usuarioLogueado.Admin && _usuarioLogueado.Id != id)
                throw new InvalidOperationException("No tiene permisos para ver este usuario.");
                
            return _usuarioRepo.ObtenerPorId(id);
        }
        
        public List<Usuario> BuscarUsuariosPorNombre(string nombre)
        {
            ValidarPermisoAdministrador();
            return _usuarioRepo.BuscarPorNombre(nombre);
        }
        
        // Métodos para notificaciones
        public List<Notificacion> ObtenerNotificacionesUsuario(int usuarioId)
        {
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado.");
                
            if (_usuarioLogueado.Id != usuarioId && !_usuarioLogueado.Admin)
                throw new InvalidOperationException("No tiene permisos para ver estas notificaciones.");
                
            return _notificacionRepo.ObtenerPorUsuario(usuarioId);
        }
        
        public List<Notificacion> ObtenerNotificacionesNoLeidas(int usuarioId)
        {
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado.");
                
            if (_usuarioLogueado.Id != usuarioId && !_usuarioLogueado.Admin)
                throw new InvalidOperationException("No tiene permisos para ver estas notificaciones.");
                
            return _notificacionRepo.ObtenerNoLeidasPorUsuario(usuarioId);
        }
        
        public void MarcarNotificacionComoLeida(int notificacionId)
        {
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado.");
                
            var notificacion = _notificacionRepo.ObtenerPorId(notificacionId);
            if (notificacion == null)
                throw new InvalidOperationException("Notificación no encontrada.");
                
            var notificacionesUsuario = _notificacionRepo.ObtenerPorUsuario(_usuarioLogueado.Id);
            
            if (!notificacionesUsuario.Any(n => n.idNotificacion == notificacionId))
                throw new InvalidOperationException("No tiene permisos para marcar esta notificación.");
                
            _notificacionRepo.MarcarComoLeida(notificacionId);
        }
        public void ActualizarPerfilPropio(string nombre, string apellido, string email)
        {
            ValidarUsuarioLogueado();
    
            var usuario = _usuarioRepo.ObtenerPorId(_usuarioLogueado.Id);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
    
            // Validar si el nuevo email ya existe (excepto si es el mismo usuario)
            if (email != usuario.Email && _usuarioRepo.ExisteUsuario(email))
            {
                throw new InvalidOperationException($"Ya existe un usuario con el email {email}.");
            }
    
            usuario.ModificarNombre(nombre);
            usuario.ModificarApellido(apellido);
            usuario.ModificarEmail(email);
    
            _usuarioRepo.Actualizar(usuario);
    
            // Actualizar el usuario logueado
            _usuarioLogueado = usuario;
        }

        public void CambiarContrasenaPropia(string nuevaContrasena)
        {
            ValidarUsuarioLogueado();
            CambiarContrasena(_usuarioLogueado.Id, nuevaContrasena);
        }

        public Usuario ObtenerPerfilPropio()
        {
            ValidarUsuarioLogueado();
            return ObtenerUsuarioPorId(_usuarioLogueado.Id);
        }
        // Métodos helper
        private void ValidarPermisoAdministrador()
        {
            if (_usuarioLogueado == null || !_usuarioLogueado.Admin)
                throw new InvalidOperationException("Debe ser administrador para realizar esta operación.");
        }
        private void ValidarUsuarioLogueado()
        {
            if (_usuarioLogueado == null)
                throw new InvalidOperationException("Debe estar logueado.");
        }
        public string GenerarContrasenaAleatoria()
        {
            const string letrasMayusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string letrasMinusculas = "abcdefghijklmnopqrstuvwxyz";
            const string numeros = "0123456789";
            const string caracteresEspeciales = "@$!.,%*?&";
    
            var random = new Random();
            var contrasena = new StringBuilder();
    
            // Asegurar al menos uno de cada tipo
            contrasena.Append(letrasMayusculas[random.Next(letrasMayusculas.Length)]);
            contrasena.Append(letrasMinusculas[random.Next(letrasMinusculas.Length)]);
            contrasena.Append(numeros[random.Next(numeros.Length)]);
            contrasena.Append(caracteresEspeciales[random.Next(caracteresEspeciales.Length)]);
    
            // Completar hasta 12 caracteres
            const string todosCaracteres = letrasMayusculas + letrasMinusculas + numeros + caracteresEspeciales;
            for (int i = 4; i < 12; i++)
            {
                contrasena.Append(todosCaracteres[random.Next(todosCaracteres.Length)]);
            }
    
            // Mezclar la contraseña
            var array = contrasena.ToString().ToCharArray();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
    
            return new string(array);
        }

        public string ReiniciarContrasena(int usuarioId)
        {
            ValidarPermisoAdministrador();
    
            var usuario = _usuarioRepo.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
    
            var nuevaContrasena = GenerarContrasenaAleatoria();
    
            if (!_usuarioRepo.CambiarContrasena(usuarioId, nuevaContrasena))
                throw new InvalidOperationException("Error al cambiar la contraseña.");
    
            return nuevaContrasena;
        }
    }
}