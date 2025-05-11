using Dominio;
using Repositorio;


namespace Logica
{
    using Dominio;
using Repositorio;


namespace Logica
{
    public class SesionLogica
    {
        private readonly UsuarioMemoria _usuarioMemoria;
        
        public Usuario UsuarioActual { get; private set; }

        public SesionLogica(UsuarioMemoria usuarioMemoria)
        {
            _usuarioMemoria = usuarioMemoria;
        }

        public bool IniciarSesion(string email, string contrasena)
        {
            var usuario = _usuarioMemoria.ObtenerPorEmail(email);
            
            if (usuario == null || usuario.Contrasena != contrasena)
            {
                return false;
            }

            UsuarioActual = usuario;
            return true;
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
        }

        public bool RegistrarUsuario(string nombre, string apellido, string email, 
                                    DateTime fechaNacimiento, string contrasena, 
                                    string confirmacionContrasena)
        {
            // Validar que las contraseñas coincidan
            if (contrasena != confirmacionContrasena)
            {
                throw new ArgumentException("Las contraseñas no coinciden");
            }

            // Verificar si ya existe un usuario con ese email
            if (_usuarioMemoria.ExisteUsuario(email))
            {
                throw new InvalidOperationException("Ya existe un usuario con ese email");
            }

            try
            {
                // Crear nuevo usuario (los validadores internos de Usuario verificarán los datos)
                var nuevoUsuario = new Usuario(
                    0, // El repositorio asignará el ID
                    false, // Por defecto no es admin
                    nombre,
                    apellido,
                    email,
                    fechaNacimiento,
                    contrasena
                );

                // Agregar al repositorio
                _usuarioMemoria.Agregar(nuevoUsuario);
                return true;
            }
            catch (ArgumentException ex)
            {
                // Capturar excepciones de validación
                throw new ArgumentException($"Error de validación: {ex.Message}", ex);
            }
        }
    }
}
}