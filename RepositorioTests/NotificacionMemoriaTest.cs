using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;

namespace RepositorioTests 
{
    [TestClass]
    public class NotificacionMemoriaTest
    {
        private IDbContextFactory<SqlContext> _factoryContexto;
        private string _nombreBaseDatos;
        private NotificacionMemoria _repositorio;
        private UsuarioMemoria _usuarioRepo;
        private Usuario _usuario1;
        private Usuario _usuario2;
        private Notificacion _notificacion1;
        private Notificacion _notificacion2;

        [TestInitialize]
        public void Inicializar()
        {
            InicializarBaseDatos();
            _repositorio = new NotificacionMemoria(_factoryContexto);
            _usuarioRepo = new UsuarioMemoria(_factoryContexto);
            
            // Crear usuarios de prueba
            _usuario1 = CrearUsuarioPrueba("usuario1@test.com", "Usuario", "Uno");
            _usuario2 = CrearUsuarioPrueba("usuario2@test.com", "Usuario", "Dos");
            
            _usuario1 = _usuarioRepo.Agregar(_usuario1);
            _usuario2 = _usuarioRepo.Agregar(_usuario2);
            
            // Crear notificaciones de prueba
            _notificacion1 = CrearNotificacionPrueba("Mensaje de prueba 1");
            _notificacion2 = CrearNotificacionPrueba("Mensaje de prueba 2");
        }

        [TestCleanup]
        public void Limpiar()
        {
            LimpiarBaseDatos();
        }

        #region Configuración de Base de Datos

        private void InicializarBaseDatos()
        {
            _nombreBaseDatos = $"TestBD_{Guid.NewGuid()}";
            
            var opciones = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(databaseName: _nombreBaseDatos)
                .Options;
            
            _factoryContexto = new TestDbContextFactory(opciones);
            
            using var contexto = _factoryContexto.CreateDbContext();
            contexto.Database.EnsureCreated();
        }

        private void LimpiarBaseDatos()
        {
            using var contexto = _factoryContexto.CreateDbContext();
            contexto.Database.EnsureDeleted();
        }

        #endregion

        #region Métodos de Creación de Entidades

        private Usuario CrearUsuarioPrueba(string email = "test@test.com", string nombre = "Test", 
            string apellido = "Usuario", bool esAdmin = false)
        {
            var usuario = new Usuario();
            usuario.AgregarNombre(nombre);
            usuario.AgregarApellido(apellido);
            usuario.AgregarEmail(email);
            usuario.AgregarContrasena("Test123@");
            usuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            
            if (esAdmin)
                usuario.DarAdmin();
                
            return usuario;
        }

        private Notificacion CrearNotificacionPrueba(string mensaje = "Mensaje de prueba", DateTime? fecha = null)
        {
            return new Notificacion(mensaje, fecha ?? DateTime.Now);
        }

        #endregion

        #region Tests del método Agregar

        [TestMethod]
        public void Agregar_NotificacionValida_RetornaNotificacionConId()
        {
          
            var resultado = _repositorio.Agregar(_notificacion1, _usuario1.Id);

         
            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.idNotificacion > 0);
            Assert.AreEqual("Mensaje de prueba 1", resultado.Mensaje);
            Assert.IsFalse(resultado.Estado);
            Assert.AreEqual(_usuario1.Id, resultado.idUsuario);
        }

        [TestMethod]
        public void Agregar_DosNotificaciones_AsignaIdsConsecutivos()
        {
          
            var resultado1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var resultado2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);

         
            Assert.IsTrue(resultado1.idNotificacion > 0);
            Assert.IsTrue(resultado2.idNotificacion > 0);
            Assert.AreNotEqual(resultado1.idNotificacion, resultado2.idNotificacion);
        }

        [TestMethod]
        public void Agregar_NotificacionesDiferentesUsuarios_AsignaCorrectamente()
        {
          
            var notif1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notif2 = _repositorio.Agregar(_notificacion2, _usuario2.Id);

         
            Assert.AreEqual(_usuario1.Id, notif1.idUsuario);
            Assert.AreEqual(_usuario2.Id, notif2.idUsuario);
            
            var notificacionesUsuario1 = _repositorio.ObtenerPorUsuario(_usuario1.Id);
            var notificacionesUsuario2 = _repositorio.ObtenerPorUsuario(_usuario2.Id);

            Assert.AreEqual(1, notificacionesUsuario1.Count);
            Assert.AreEqual(1, notificacionesUsuario2.Count);
        }

        #endregion

        #region Tests del método ObtenerPorId

        [TestMethod]
        public void ObtenerPorId_NotificacionExiste_RetornaNotificacionCompleta()
        {
            
            var notificacionAgregada = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            
          
            var resultado = _repositorio.ObtenerPorId(notificacionAgregada.idNotificacion);
            
         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(notificacionAgregada.idNotificacion, resultado.idNotificacion);
            Assert.AreEqual("Mensaje de prueba 1", resultado.Mensaje);
            Assert.IsNotNull(resultado.Usuario);
            Assert.AreEqual(_usuario1.Id, resultado.Usuario.Id);
        }

        [TestMethod]
        public void ObtenerPorId_NotificacionNoExiste_RetornaNull()
        {
          
            var resultado = _repositorio.ObtenerPorId(999);
            
         
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerPorId_IdNegativo_RetornaNull()
        {
          
            var resultado = _repositorio.ObtenerPorId(-1);
            
         
            Assert.IsNull(resultado);
        }

        #endregion

        #region Tests del método ObtenerPorUsuario

        [TestMethod]
        public void ObtenerPorUsuario_UsuarioConNotificaciones_RetornaListaOrdenada()
        {
            
            var notificacionAntigua = new Notificacion("Notificación antigua", DateTime.Now.AddHours(-2));
            var notificacionReciente = new Notificacion("Notificación reciente", DateTime.Now);

            _repositorio.Agregar(notificacionAntigua, _usuario1.Id);
            _repositorio.Agregar(notificacionReciente, _usuario1.Id);
            
          
            var resultado = _repositorio.ObtenerPorUsuario(_usuario1.Id);
            
         
            Assert.AreEqual(2, resultado.Count);
            Assert.IsTrue(resultado[0].Fecha >= resultado[1].Fecha, "Las notificaciones deben estar ordenadas por fecha descendente");
            Assert.AreEqual("Notificación reciente", resultado[0].Mensaje);
        }

        [TestMethod]
        public void ObtenerPorUsuario_UsuarioSinNotificaciones_RetornaListaVacia()
        {
          
            var resultado = _repositorio.ObtenerPorUsuario(_usuario1.Id);
            
         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorUsuario_UsuarioNoExiste_RetornaListaVacia()
        {
          
            var resultado = _repositorio.ObtenerPorUsuario(999);
            
         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorUsuario_VariasNotificaciones_IncludeUsuarioEnTodas()
        {
            
            _repositorio.Agregar(_notificacion1, _usuario1.Id);
            _repositorio.Agregar(_notificacion2, _usuario1.Id);
            
          
            var resultado = _repositorio.ObtenerPorUsuario(_usuario1.Id);
            
         
            Assert.AreEqual(2, resultado.Count);
            foreach (var notificacion in resultado)
            {
                Assert.IsNotNull(notificacion.Usuario);
                Assert.AreEqual(_usuario1.Id, notificacion.Usuario.Id);
            }
        }

        #endregion

        #region Tests del método ObtenerNoLeidasPorUsuario

        [TestMethod]
        public void ObtenerNoLeidasPorUsuario_ConNotificacionesMezcladas_RetornaSoloNoLeidas()
        {
            
            var notificacion1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notificacion2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);
            
            // Marcar una como leída
            _repositorio.MarcarComoLeida(notificacion1.idNotificacion);

          
            var resultado = _repositorio.ObtenerNoLeidasPorUsuario(_usuario1.Id);

         
            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual(notificacion2.idNotificacion, resultado[0].idNotificacion);
            Assert.IsFalse(resultado[0].Estado);
        }

        [TestMethod]
        public void ObtenerNoLeidasPorUsuario_TodasLeidas_RetornaListaVacia()
        {
            
            var notificacion1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notificacion2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);
            
            _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
            _repositorio.MarcarComoLeida(notificacion2.idNotificacion);

          
            var resultado = _repositorio.ObtenerNoLeidasPorUsuario(_usuario1.Id);

         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerNoLeidasPorUsuario_UsuarioSinNotificaciones_RetornaListaVacia()
        {
          
            var resultado = _repositorio.ObtenerNoLeidasPorUsuario(_usuario1.Id);
            
         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerNoLeidasPorUsuario_OrdenDescendentePorFecha()
        {
            
            var notif1 = new Notificacion("Primera", DateTime.Now.AddMinutes(-10));
            var notif2 = new Notificacion("Segunda", DateTime.Now.AddMinutes(-5));
            var notif3 = new Notificacion("Tercera", DateTime.Now);
            
            _repositorio.Agregar(notif1, _usuario1.Id);
            _repositorio.Agregar(notif2, _usuario1.Id);
            _repositorio.Agregar(notif3, _usuario1.Id);
            
          
            var resultado = _repositorio.ObtenerNoLeidasPorUsuario(_usuario1.Id);
            
         
            Assert.AreEqual(3, resultado.Count);
            for (int i = 0; i < resultado.Count - 1; i++)
            {
                Assert.IsTrue(resultado[i].Fecha >= resultado[i + 1].Fecha);
            }
        }

        #endregion

        #region Tests del método MarcarComoLeida

        [TestMethod]
        public void MarcarComoLeida_NotificacionExiste_CambiaEstadoYRetornaTrue()
        {
            
            var notificacion = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            Assert.IsFalse(notificacion.Estado); // Verificar estado inicial

          
            var resultado = _repositorio.MarcarComoLeida(notificacion.idNotificacion);

         
            Assert.IsTrue(resultado);
            var notificacionActualizada = _repositorio.ObtenerPorId(notificacion.idNotificacion);
            Assert.IsNotNull(notificacionActualizada);
            Assert.IsTrue(notificacionActualizada.Estado);
        }

        [TestMethod]
        public void MarcarComoLeida_NotificacionNoExiste_RetornaFalse()
        {
          
            var resultado = _repositorio.MarcarComoLeida(999);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void MarcarComoLeida_NotificacionYaLeida_RetornaTrue()
        {
            
            var notificacion = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            _repositorio.MarcarComoLeida(notificacion.idNotificacion);

          
            var resultado = _repositorio.MarcarComoLeida(notificacion.idNotificacion);

         
            Assert.IsTrue(resultado);
            var notificacionActualizada = _repositorio.ObtenerPorId(notificacion.idNotificacion);
            Assert.IsTrue(notificacionActualizada.Estado);
        }

        #endregion

        #region Tests del método Eliminar

        [TestMethod]
        public void Eliminar_NotificacionExiste_EliminaCorrectamenteYRetornaTrue()
        {
            
            var notificacion = _repositorio.Agregar(_notificacion1, _usuario1.Id);

          
            var resultado = _repositorio.Eliminar(notificacion.idNotificacion);

         
            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(notificacion.idNotificacion));
            Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
        }

        [TestMethod]
        public void Eliminar_NotificacionNoExiste_RetornaFalse()
        {
          
            var resultado = _repositorio.Eliminar(999);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_UnaDeVariasNotificaciones_EliminaSoloLaCorrecta()
        {
            
            var notificacion1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notificacion2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);

          
            var resultado = _repositorio.Eliminar(notificacion1.idNotificacion);

         
            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(notificacion1.idNotificacion));
            Assert.IsNotNull(_repositorio.ObtenerPorId(notificacion2.idNotificacion));
            Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
        }

        #endregion

        #region Tests del método EliminarTodasPorUsuario

        [TestMethod]
        public void EliminarTodasPorUsuario_UsuarioConNotificaciones_EliminaTodasDelUsuario()
        {
            
            _repositorio.Agregar(_notificacion1, _usuario1.Id);
            _repositorio.Agregar(_notificacion2, _usuario1.Id);
            var notificacionOtroUsuario = _repositorio.Agregar(CrearNotificacionPrueba("Otra notificación"), _usuario2.Id);

        
            _repositorio.EliminarTodasPorUsuario(_usuario1.Id);
            
            Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
            Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(_usuario2.Id).Count);
            Assert.IsNotNull(_repositorio.ObtenerPorId(notificacionOtroUsuario.idNotificacion));
        }

        [TestMethod]
        public void EliminarTodasPorUsuario_UsuarioSinNotificaciones_NoGeneraError()
        {
            _repositorio.EliminarTodasPorUsuario(_usuario1.Id);
            Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
        }

        [TestMethod]
        public void EliminarTodasPorUsuario_UsuarioNoExiste_NoGeneraError()
        {
            _repositorio.EliminarTodasPorUsuario(999);
            Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(999).Count);
        }

        #endregion

        #region Tests del método ContarNoLeidasPorUsuario

        [TestMethod]
        public void ContarNoLeidasPorUsuario_ConNotificacionesMezcladas_RetornaConteoCorreto()
        {
            
            var notificacion1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notificacion2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);
            var notificacion3 = _repositorio.Agregar(CrearNotificacionPrueba("Notificación 3"), _usuario1.Id);
            
            _repositorio.MarcarComoLeida(notificacion1.idNotificacion);

          
            var resultado = _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id);

         
            Assert.AreEqual(2, resultado);
        }

        [TestMethod]
        public void ContarNoLeidasPorUsuario_UsuarioSinNotificaciones_RetornaCero()
        {
          
            var resultado = _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id);

         
            Assert.AreEqual(0, resultado);
        }

        [TestMethod]
        public void ContarNoLeidasPorUsuario_TodasLeidas_RetornaCero()
        {
            
            var notificacion1 = _repositorio.Agregar(_notificacion1, _usuario1.Id);
            var notificacion2 = _repositorio.Agregar(_notificacion2, _usuario1.Id);
            
            _repositorio.MarcarComoLeida(notificacion1.idNotificacion);
            _repositorio.MarcarComoLeida(notificacion2.idNotificacion);

          
            var resultado = _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id);

         
            Assert.AreEqual(0, resultado);
        }

        [TestMethod]
        public void ContarNoLeidasPorUsuario_UsuarioNoExiste_RetornaCero()
        {
          
            var resultado = _repositorio.ContarNoLeidasPorUsuario(999);

         
            Assert.AreEqual(0, resultado);
        }

        #endregion

        #region Tests de integración y casos extremos

        [TestMethod]
        public void NotificacionMemoria_ManejoMultiplesUsuarios_FuncionaCorrectamente()
        {
            
            var usuariosCreados = new System.Collections.Generic.List<Usuario>();
            
            foreach (var i in Enumerable.Range(1, 5))
            {
                var usuario = CrearUsuarioPrueba($"usuario{i}@test.com", $"Usuario{i}", "Test");
                var usuarioGuardado = _usuarioRepo.Agregar(usuario);
                usuariosCreados.Add(usuarioGuardado);
                
                var notificacion = CrearNotificacionPrueba($"Notificación para usuario {i}");
                _repositorio.Agregar(notificacion, usuarioGuardado.Id);
            }

            
            foreach (var usuario in usuariosCreados)
            {
                var notificaciones = _repositorio.ObtenerPorUsuario(usuario.Id);
                Assert.AreEqual(1, notificaciones.Count);
                Assert.IsTrue(notificaciones[0].Mensaje.Contains($"usuario"));
            }
        }

        [TestMethod]
        public void NotificacionMemoria_GranCantidadNotificaciones_ManejaCorrectamente()
        {
            
            var cantidadNotificaciones = 50;
            
            foreach (var i in Enumerable.Range(0, cantidadNotificaciones))
            {
                var notificacion = new Notificacion($"Notificación {i}", DateTime.Now.AddMinutes(-i));
                _repositorio.Agregar(notificacion, _usuario1.Id);
            }

          
            var resultado = _repositorio.ObtenerPorUsuario(_usuario1.Id);
            
         
            Assert.AreEqual(cantidadNotificaciones, resultado.Count);
            
            // Verificar orden descendente por fecha
            for (int i = 0; i < resultado.Count - 1; i++)
            {
                Assert.IsTrue(resultado[i].Fecha >= resultado[i + 1].Fecha,
                    $"Notificación en posición {i} debe tener fecha >= a la notificación en posición {i + 1}");
            }
        }

        [TestMethod]
        public void NotificacionMemoria_OperacionesCombinadas_MantieneCohereancia()
        {
            
            var notif1 = _repositorio.Agregar(CrearNotificacionPrueba("Primera"), _usuario1.Id);
            var notif2 = _repositorio.Agregar(CrearNotificacionPrueba("Segunda"), _usuario1.Id);
            var notif3 = _repositorio.Agregar(CrearNotificacionPrueba("Tercera"), _usuario2.Id);

             
            Assert.AreEqual(2, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
            Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(_usuario2.Id).Count);
            Assert.AreEqual(3, _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id) + _repositorio.ContarNoLeidasPorUsuario(_usuario2.Id));

            // Marcar una como leída
            _repositorio.MarcarComoLeida(notif1.idNotificacion);
            Assert.AreEqual(1, _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id));
            Assert.AreEqual(1, _repositorio.ObtenerNoLeidasPorUsuario(_usuario1.Id).Count);

            // Eliminar una notificación
            _repositorio.Eliminar(notif2.idNotificacion);
            Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
            Assert.AreEqual(0, _repositorio.ContarNoLeidasPorUsuario(_usuario1.Id));

            // Eliminar todas las notificaciones de un usuario
            _repositorio.EliminarTodasPorUsuario(_usuario1.Id);
            Assert.AreEqual(0, _repositorio.ObtenerPorUsuario(_usuario1.Id).Count);
            Assert.AreEqual(1, _repositorio.ObtenerPorUsuario(_usuario2.Id).Count);
        }

        #endregion

        #region Factory para DbContext

        public class TestDbContextFactory : IDbContextFactory<SqlContext>
        {
            private readonly DbContextOptions<SqlContext> _opciones;

            public TestDbContextFactory(DbContextOptions<SqlContext> opciones)
            {
                _opciones = opciones;
            }

            public SqlContext CreateDbContext()
            {
                return new SqlContext(_opciones);
            }
        }

        #endregion
    }
}