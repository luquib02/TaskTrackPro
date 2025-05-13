using Dominio;
using Repositorio;

namespace Logica
{
    public class SesionLogica
    {
        private readonly UsuarioMemoria _usuarioMemoria;
        public event Action OnSesionCambiada;
        private Usuario _usuarioActual;
        
        public Usuario UsuarioActual 
        { 
            get => _usuarioActual; 
            private set
            {
                _usuarioActual = value;
                OnSesionCambiada?.Invoke(); // Notificar el cambio
            }
        }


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
            if (contrasena != confirmacionContrasena)
            {
                throw new ArgumentException("Las contraseñas no coinciden");
            }

            
            if (_usuarioMemoria.ExisteUsuario(email))
            {
                throw new InvalidOperationException("Ya existe un usuario con ese email");
            }

            try
            {
                
                var nuevoUsuario = new Usuario();
                nuevoUsuario.AgregarId(0);
                nuevoUsuario.AgregarNombre(nombre);
                nuevoUsuario.AgregarApellido(apellido);
                nuevoUsuario.AgregarEmail(email);
                nuevoUsuario.AgregarFechaNacimiento(fechaNacimiento);
                nuevoUsuario.AgregarContrasena(contrasena);

                _usuarioMemoria.Agregar(nuevoUsuario);
                return true;
            }
            catch (ArgumentException ex)
            {
                
                throw new ArgumentException($"Error de validación: {ex.Message}", ex);
            }
        }
    }
}
