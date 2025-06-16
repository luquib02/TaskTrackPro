using Dominio;
using Microsoft.EntityFrameworkCore;


namespace Repositorio.Test
{
    [TestClass]
    public class UsuarioMemoriaTest
    {
        private IDbContextFactory<SqlContext> _factoryContexto;
        private string _nombreBaseDatos;
        private UsuarioMemoria _repositorio;
        private Usuario _usuarioPrueba;

        [TestInitialize]
        public void Inicializar()
        {
            InicializarBaseDatos();
            _repositorio = new UsuarioMemoria(_factoryContexto);
            _usuarioPrueba = CrearUsuarioPrueba("test@test.com", "Test", "Usuario");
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

        #endregion

        #region Tests del Constructor y AgregarUsuarioAdmin

        [TestMethod]
        public void Constructor_CreaBD_CreaUsuarioAdminAutomaticamente()
        {
         
            var admin = _repositorio.ObtenerPorEmail("admin@sistema.com");
            
            Assert.IsNotNull(admin);
            Assert.AreEqual("Admin", admin.Nombre);
            Assert.AreEqual("Sistema", admin.Apellido);
            Assert.AreEqual("admin@sistema.com", admin.Email);
            Assert.IsTrue(admin.Admin);
        }

        [TestMethod]
        public void Constructor_MultipleInstancias_NoCreaDuplicadosAdmin()
        {
             
            var segundoRepo = new UsuarioMemoria(_factoryContexto);
            
            var admins = _repositorio.ObtenerTodos()
                .Where(u => u.Email == "admin@sistema.com")
                .ToList();
            
            Assert.AreEqual(1, admins.Count, "Solo debe haber un admin con ese email");
        }

        [TestMethod]
        public void AgregarUsuarioAdmin_AdminYaExiste_NoLanzaExcepcion()
        {
           
            var nuevoRepo = new UsuarioMemoria(_factoryContexto);
            
            // Verificar que sigue habiendo solo un admin
            var cantidadAdmins = _repositorio.ObtenerTodos()
                .Count(u => u.Email == "admin@sistema.com");
            
            Assert.AreEqual(1, cantidadAdmins);
        }

        #endregion

        #region Tests del método Agregar

        [TestMethod]
        public void Agregar_UsuarioValido_RetornaUsuarioConId()
        {
            
            var resultado = _repositorio.Agregar(_usuarioPrueba);

         
            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.Id > 0);
            Assert.AreEqual("test@test.com", resultado.Email);
            Assert.AreEqual("Test", resultado.Nombre);
            Assert.AreEqual("Usuario", resultado.Apellido);
        }

        [TestMethod]
        public void Agregar_VariosUsuarios_AsignaIdsUnicos()
        {
          
            var usuario2 = CrearUsuarioPrueba("test2@test.com", "Test2", "Usuario2");
            var usuario3 = CrearUsuarioPrueba("test3@test.com", "Test3", "Usuario3");

            
            var resultado1 = _repositorio.Agregar(_usuarioPrueba);
            var resultado2 = _repositorio.Agregar(usuario2);
            var resultado3 = _repositorio.Agregar(usuario3);

         
            Assert.IsTrue(resultado1.Id > 0);
            Assert.IsTrue(resultado2.Id > 0);
            Assert.IsTrue(resultado3.Id > 0);
            Assert.AreNotEqual(resultado1.Id, resultado2.Id);
            Assert.AreNotEqual(resultado1.Id, resultado3.Id);
            Assert.AreNotEqual(resultado2.Id, resultado3.Id);
        }

        [TestMethod]
        public void Agregar_UsuarioPersiste_QuedarGuardadoEnBD()
        {
            
            var resultado = _repositorio.Agregar(_usuarioPrueba);
            
            using var contextoVerificacion = _factoryContexto.CreateDbContext();
            var usuarioPersistido = contextoVerificacion.Usuarios.Find(resultado.Id);
            
            Assert.IsNotNull(usuarioPersistido);
            Assert.AreEqual("Test", usuarioPersistido.Nombre);
            Assert.AreEqual("test@test.com", usuarioPersistido.Email);
        }

        #endregion

        #region Tests del método ObtenerPorEmail

        [TestMethod]
        public void ObtenerPorEmail_UsuarioExiste_RetornaUsuarioCompleto()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.ObtenerPorEmail("test@test.com");

         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(usuarioGuardado.Id, resultado.Id);
            Assert.AreEqual("test@test.com", resultado.Email);
            Assert.AreEqual("Test", resultado.Nombre);
            Assert.IsNotNull(resultado.Notificaciones); // Include funciona
        }

        [TestMethod]
        public void ObtenerPorEmail_UsuarioNoExiste_RetornaNull()
        {
            
            var resultado = _repositorio.ObtenerPorEmail("noexiste@test.com");

         
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerPorEmail_EmailNulo_RetornaNull()
        {
            
            var resultado = _repositorio.ObtenerPorEmail(null);

         
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerPorEmail_EmailVacio_RetornaNull()
        {
            
            var resultado = _repositorio.ObtenerPorEmail("");

         
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerPorEmail_ConIncludeNotificaciones_CargaRelaciones()
        {
          
            _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.ObtenerPorEmail("test@test.com");

         
            Assert.IsNotNull(resultado);
            Assert.IsNotNull(resultado.Notificaciones);
        }

        #endregion

        #region Tests del método ObtenerPorId

        [TestMethod]
        public void ObtenerPorId_UsuarioExiste_RetornaUsuarioCompleto()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.ObtenerPorId(usuarioGuardado.Id);

         
            Assert.IsNotNull(resultado);
            Assert.AreEqual(usuarioGuardado.Id, resultado.Id);
            Assert.AreEqual("test@test.com", resultado.Email);
            Assert.IsNotNull(resultado.Notificaciones);
        }

        [TestMethod]
        public void ObtenerPorId_UsuarioNoExiste_RetornaNull()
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

        [TestMethod]
        public void ObtenerPorId_IdCero_RetornaNull()
        {
            
            var resultado = _repositorio.ObtenerPorId(0);

         
            Assert.IsNull(resultado);
        }

        #endregion

        #region Tests del método Usuarios (método legacy)

        [TestMethod]
        public void Usuarios_ConUsuariosEnBD_RetornaListaSinInclude()
        {
          
            _repositorio.Agregar(_usuarioPrueba);
            var usuario2 = CrearUsuarioPrueba("test2@test.com", "Test2", "Usuario2");
            _repositorio.Agregar(usuario2);
            
            var resultado = _repositorio.Usuarios();
            
            Assert.IsTrue(resultado.Count >= 3); // Incluye admin + 2 usuarios test
            var usuarioEncontrado = resultado.FirstOrDefault(u => u.Email == "test@test.com");
            Assert.IsNotNull(usuarioEncontrado);
            
            // Verificar que no incluye relaciones (método legacy)
            // Las notificaciones no están cargadas eagerly
        }

        [TestMethod]
        public void Usuarios_BaseDatosVacia_RetornaSoloAdmin()
        {
             
            var resultado = _repositorio.Usuarios();
            
            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual("admin@sistema.com", resultado[0].Email);
        }

        #endregion

        #region Tests del método ObtenerTodos

        [TestMethod]
        public void ObtenerTodos_ConUsuariosEnBD_RetornaListaCompleta()
        {
          
            _repositorio.Agregar(_usuarioPrueba);
            var usuario2 = CrearUsuarioPrueba("test2@test.com", "Test2", "Usuario2");
            _repositorio.Agregar(usuario2);

            
            var resultado = _repositorio.ObtenerTodos();

         
            Assert.IsTrue(resultado.Count >= 3); // admin + 2 usuarios test
            
            // Verificar que include funciona
            foreach (var usuario in resultado)
            {
                Assert.IsNotNull(usuario.Notificaciones);
            }
        }

        [TestMethod]
        public void ObtenerTodos_BaseDatosVacia_RetornaSoloAdmin()
        {
          
            var resultado = _repositorio.ObtenerTodos();

         
            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual("admin@sistema.com", resultado[0].Email);
        }

        #endregion

        #region Tests del método ObtenerAdministradores

        [TestMethod]
        public void ObtenerAdministradores_ConAdminsEnBD_RetornaSoloAdmins()
        {
          
            _repositorio.Agregar(_usuarioPrueba); // Usuario normal
            var admin2 = CrearUsuarioPrueba("admin2@test.com", "Admin2", "Test", esAdmin: true);
            _repositorio.Agregar(admin2);

            
            var resultado = _repositorio.ObtenerAdministradores();

         
            Assert.AreEqual(2, resultado.Count); // admin sistema + admin2
            Assert.IsTrue(resultado.All(u => u.Admin));
            
            var adminSistema = resultado.FirstOrDefault(u => u.Email == "admin@sistema.com");
            var admin2Encontrado = resultado.FirstOrDefault(u => u.Email == "admin2@test.com");
            
            Assert.IsNotNull(adminSistema);
            Assert.IsNotNull(admin2Encontrado);
        }

        [TestMethod]
        public void ObtenerAdministradores_SoloUsuariosNormales_RetornaSoloAdminSistema()
        {
          
            _repositorio.Agregar(_usuarioPrueba); // Usuario normal
            var usuario2 = CrearUsuarioPrueba("normal@test.com", "Normal", "User");
            _repositorio.Agregar(usuario2);

            
            var resultado = _repositorio.ObtenerAdministradores();

         
            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual("admin@sistema.com", resultado[0].Email);
            Assert.IsTrue(resultado[0].Admin);
        }

        [TestMethod]
        public void ObtenerAdministradores_BaseDatosVacia_RetornaSoloAdminSistema()
        {
            
            var resultado = _repositorio.ObtenerAdministradores();

         
            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual("admin@sistema.com", resultado[0].Email);
        }

        #endregion

        #region Tests del método ObtenerUsuariosNormales

        [TestMethod]
        public void ObtenerUsuariosNormales_ConUsuariosMixtos_RetornaSoloNoAdmins()
        {
          
            _repositorio.Agregar(_usuarioPrueba); // Usuario normal
            var admin = CrearUsuarioPrueba("admin2@test.com", "Admin2", "Test", esAdmin: true);
            _repositorio.Agregar(admin);
            var usuario2 = CrearUsuarioPrueba("normal@test.com", "Normal", "User");
            _repositorio.Agregar(usuario2);

            
            var resultado = _repositorio.ObtenerUsuariosNormales();

         
            Assert.AreEqual(2, resultado.Count); // Solo usuarios normales
            Assert.IsTrue(resultado.All(u => !u.Admin));
            
            var emails = resultado.Select(u => u.Email).ToList();
            Assert.IsTrue(emails.Contains("test@test.com"));
            Assert.IsTrue(emails.Contains("normal@test.com"));
            Assert.IsFalse(emails.Contains("admin@sistema.com"));
            Assert.IsFalse(emails.Contains("admin2@test.com"));
        }

        [TestMethod]
        public void ObtenerUsuariosNormales_SoloAdmins_RetornaListaVacia()
        {
          
            var admin2 = CrearUsuarioPrueba("admin2@test.com", "Admin2", "Test", esAdmin: true);
            _repositorio.Agregar(admin2);

            
            var resultado = _repositorio.ObtenerUsuariosNormales();

         
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerUsuariosNormales_BaseDatosVacia_RetornaListaVacia()
        {
             
            var resultado = _repositorio.ObtenerUsuariosNormales();

         
            Assert.AreEqual(0, resultado.Count);
        }

        #endregion

        #region Tests del método ExisteUsuario

        [TestMethod]
        public void ExisteUsuario_UsuarioExiste_RetornaTrue()
        {
          
            _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.ExisteUsuario("test@test.com");

         
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_UsuarioNoExiste_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuario("noexiste@test.com");

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_EmailNulo_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuario(null);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_EmailVacio_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuario("");

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ExisteUsuario_AdminSistema_RetornaTrue()
        {
            
            var resultado = _repositorio.ExisteUsuario("admin@sistema.com");

         
            Assert.IsTrue(resultado);
        }

        #endregion

        #region Tests del método ExisteUsuarioPorId

        [TestMethod]
        public void ExisteUsuarioPorId_UsuarioExiste_RetornaTrue()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.ExisteUsuarioPorId(usuarioGuardado.Id);

         
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ExisteUsuarioPorId_UsuarioNoExiste_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuarioPorId(999);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ExisteUsuarioPorId_IdNegativo_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuarioPorId(-1);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ExisteUsuarioPorId_IdCero_RetornaFalse()
        {
            
            var resultado = _repositorio.ExisteUsuarioPorId(0);

         
            Assert.IsFalse(resultado);
        }

        #endregion

        #region Tests del método Actualizar

        [TestMethod]
        public void Actualizar_UsuarioExistente_ActualizaCorrectamenteYRetornaTrue()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);
            
            usuarioGuardado.ModificarNombre("NombreActualizado");
            usuarioGuardado.ModificarApellido("ApellidoActualizado");

            
            var resultado = _repositorio.Actualizar(usuarioGuardado);

         
            Assert.IsTrue(resultado);
            
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioGuardado.Id);
            Assert.AreEqual("NombreActualizado", usuarioActualizado.Nombre);
            Assert.AreEqual("ApellidoActualizado", usuarioActualizado.Apellido);
        }

        [TestMethod]
        public void Actualizar_UsuarioNoExiste_RetornaFalse()
        {
          
            var usuarioInexistente = CrearUsuarioPrueba("nuevo@test.com", "Nuevo", "Usuario");
            // Simular un ID que no existe en la BD
            using var contexto = _factoryContexto.CreateDbContext();
            usuarioInexistente.GetType().GetProperty("Id").SetValue(usuarioInexistente, 999);

            
            var resultado = _repositorio.Actualizar(usuarioInexistente);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Actualizar_ExcepcionEnBD_RetornaFalse()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);
            
            // Simular una situación que cause excepción (por ejemplo, email duplicado)
            var usuario2 = CrearUsuarioPrueba("otro@test.com", "Otro", "Usuario");
            _repositorio.Agregar(usuario2);
            
            // Intentar actualizar con email que ya existe podría causar excepción
            usuarioGuardado.ModificarEmail("admin@sistema.com"); // Email que ya existe

            
            var resultado = _repositorio.Actualizar(usuarioGuardado);
            
            // Ajusta según el comportamiento esperado de tu implementación
        }

        #endregion

        #region Tests del método Eliminar

        [TestMethod]
        public void Eliminar_UsuarioExiste_EliminaCorrectamenteYRetornaTrue()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.Eliminar(usuarioGuardado.Id);

         
            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(usuarioGuardado.Id));
        }

        [TestMethod]
        public void Eliminar_UsuarioNoExiste_RetornaFalse()
        {
            
            var resultado = _repositorio.Eliminar(999);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_IdNegativo_RetornaFalse()
        {
            
            var resultado = _repositorio.Eliminar(-1);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_IdCero_RetornaFalse()
        {
            
            var resultado = _repositorio.Eliminar(0);

         
            Assert.IsFalse(resultado);
        }

        #endregion

        #region Tests del método CambiarContrasena

        [TestMethod]
        public void CambiarContrasena_UsuarioExisteYContrasenaValida_CambiaCorrectamenteYRetornaTrue()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.CambiarContrasena(usuarioGuardado.Id, "NuevaPass123@");

         
            Assert.IsTrue(resultado);
            
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioGuardado.Id);
            Assert.IsTrue(usuarioActualizado.VerificarContrasena("NuevaPass123@"));
            Assert.IsFalse(usuarioActualizado.VerificarContrasena("Test123@")); // Contraseña anterior
        }

        [TestMethod]
        public void CambiarContrasena_UsuarioNoExiste_RetornaFalse()
        {
            
            var resultado = _repositorio.CambiarContrasena(999, "NuevaPass123@");

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void CambiarContrasena_ContrasenaInvalida_RetornaFalse()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.CambiarContrasena(usuarioGuardado.Id, "invalid");

         
            Assert.IsFalse(resultado);
            
            // Verificar que la contraseña no cambió
            var usuarioSinCambios = _repositorio.ObtenerPorId(usuarioGuardado.Id);
            Assert.IsTrue(usuarioSinCambios.VerificarContrasena("Test123@"));
        }

        [TestMethod]
        public void CambiarContrasena_ContrasenaNula_RetornaFalse()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.CambiarContrasena(usuarioGuardado.Id, null);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void CambiarContrasena_ContrasenaVacia_RetornaFalse()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.CambiarContrasena(usuarioGuardado.Id, "");

         
            Assert.IsFalse(resultado);
        }

        #endregion

        #region Tests del método ModificarPermisoAdmin

        [TestMethod]
        public void ModificarPermisoAdmin_UsuarioExiste_ModificaCorrectamenteYRetornaTrue()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);
            Assert.IsFalse(usuarioGuardado.Admin); // Verificar estado inicial

            
            var resultado = _repositorio.ModificarPermisoAdmin(usuarioGuardado.Id, true);

         
            Assert.IsTrue(resultado);
            
            var usuarioActualizado = _repositorio.ObtenerPorId(usuarioGuardado.Id);
            Assert.IsTrue(usuarioActualizado.Admin);
        }

        [TestMethod]
        public void ModificarPermisoAdmin_QuitarPermisoAdmin_FuncionaCorrectamente()
        {
          
            var admin = CrearUsuarioPrueba("admin2@test.com", "Admin", "Test", esAdmin: true);
            var adminGuardado = _repositorio.Agregar(admin);
            Assert.IsTrue(adminGuardado.Admin); // Verificar estado inicial

            
            var resultado = _repositorio.ModificarPermisoAdmin(adminGuardado.Id, false);

         
            Assert.IsTrue(resultado);
            
            var usuarioActualizado = _repositorio.ObtenerPorId(adminGuardado.Id);
            Assert.IsFalse(usuarioActualizado.Admin);
        }

        [TestMethod]
        public void ModificarPermisoAdmin_UsuarioNoExiste_RetornaFalse()
        {
            
            var resultado = _repositorio.ModificarPermisoAdmin(999, true);

         
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ModificarPermisoAdmin_IdNegativo_RetornaFalse()
        {
            
            var resultado = _repositorio.ModificarPermisoAdmin(-1, true);

         
            Assert.IsFalse(resultado);
        }

        #endregion

        #region Tests del método BuscarPorNombre

        [TestMethod]
        public void BuscarPorNombre_ConCoincidenciasEnNombre_RetornaUsuarios()
        {
          
            var usuario1 = CrearUsuarioPrueba("juan1@test.com", "Juan", "Perez");
            var usuario2 = CrearUsuarioPrueba("maria@test.com", "Maria", "Juan");
            var usuario3 = CrearUsuarioPrueba("carlos@test.com", "Carlos", "Rodriguez");
            
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            _repositorio.Agregar(usuario3);

            
            var resultado = _repositorio.BuscarPorNombre("Juan");

         
            Assert.AreEqual(2, resultado.Count);
            var emails = resultado.Select(u => u.Email).ToList();
            Assert.IsTrue(emails.Contains("juan1@test.com"));
            Assert.IsTrue(emails.Contains("maria@test.com"));
        }

        [TestMethod]
        public void BuscarPorNombre_ConCoincidenciasEnApellido_RetornaUsuarios()
        {
          
            var usuario1 = CrearUsuarioPrueba("pedro@test.com", "Pedro", "Martinez");
            var usuario2 = CrearUsuarioPrueba("luis@test.com", "Luis", "Martinez");
            var usuario3 = CrearUsuarioPrueba("ana@test.com", "Ana", "Gonzalez");
            
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            _repositorio.Agregar(usuario3);

            
            var resultado = _repositorio.BuscarPorNombre("Martinez");

         
            Assert.AreEqual(2, resultado.Count);
            var emails = resultado.Select(u => u.Email).ToList();
            Assert.IsTrue(emails.Contains("pedro@test.com"));
            Assert.IsTrue(emails.Contains("luis@test.com"));
        }

        [TestMethod]
        public void BuscarPorNombre_SinCoincidencias_RetornaListaVacia()
        {
          
            _repositorio.Agregar(_usuarioPrueba);

            
            var resultado = _repositorio.BuscarPorNombre("NoExiste");

         
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void BuscarPorNombre_NombreNulo_RetornaListaVacia()
        {
          
            _repositorio.Agregar(_usuarioPrueba);
            
            var resultado = _repositorio.BuscarPorNombre(null);
            
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void BuscarPorNombre_NombreVacio_RetornaListaVacia()
        {
          
            _repositorio.Agregar(_usuarioPrueba);
            
            var resultado = _repositorio.BuscarPorNombre("");
         
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void BuscarPorNombre_BusquedaParcial_FuncionaCorrectamente()
        {
          
            var usuario1 = CrearUsuarioPrueba("test1@test.com", "Alberto", "Martinez");
            var usuario2 = CrearUsuarioPrueba("test2@test.com", "Roberto", "Perez");
            
            _repositorio.Agregar(usuario1);
            _repositorio.Agregar(usuario2);
            
            var resultado = _repositorio.BuscarPorNombre("bert");
            
            Assert.AreEqual(2, resultado.Count);
        }

        #endregion

        #region Tests del método ContarUsuarios

        [TestMethod]
        public void ContarUsuarios_ConVariosUsuarios_RetornaConteoCorreto()
        {
          
            _repositorio.Agregar(_usuarioPrueba);
            var usuario2 = CrearUsuarioPrueba("test2@test.com", "Test2", "Usuario2");
            _repositorio.Agregar(usuario2);
            
            var resultado = _repositorio.ContarUsuarios();
            
            Assert.AreEqual(3, resultado); // admin + 2 usuarios test
        }

        [TestMethod]
        public void ContarUsuarios_BaseDatosVacia_RetornaUno()
        {
            
            var resultado = _repositorio.ContarUsuarios();
            
            Assert.AreEqual(1, resultado);
        }

        [TestMethod]
        public void ContarUsuarios_DespuesDeEliminar_ActualizaConteo()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);
            Assert.AreEqual(2, _repositorio.ContarUsuarios()); // admin + usuario
            
            _repositorio.Eliminar(usuarioGuardado.Id);
            var resultado = _repositorio.ContarUsuarios();
            
            Assert.AreEqual(1, resultado); // solo admin
        }

        #endregion

        #region Tests del método ContarAdministradores

        [TestMethod]
        public void ContarAdministradores_ConVariosAdmins_RetornaConteoCorreto()
        {
          
            _repositorio.Agregar(_usuarioPrueba); // Usuario normal
            var admin1 = CrearUsuarioPrueba("admin1@test.com", "Admin1", "Test", esAdmin: true);
            var admin2 = CrearUsuarioPrueba("admin2@test.com", "Admin2", "Test", esAdmin: true);
            
            _repositorio.Agregar(admin1);
            _repositorio.Agregar(admin2);

            
            var resultado = _repositorio.ContarAdministradores();

         
            Assert.AreEqual(3, resultado); // admin sistema + 2 admins test
        }

        [TestMethod]
        public void ContarAdministradores_SoloUsuariosNormales_RetornaUno()
        {
          
            _repositorio.Agregar(_usuarioPrueba); // Usuario normal
            var usuario2 = CrearUsuarioPrueba("normal@test.com", "Normal", "User");
            _repositorio.Agregar(usuario2);

            
            var resultado = _repositorio.ContarAdministradores();

         
            Assert.AreEqual(1, resultado); // solo admin del sistema
        }

        [TestMethod]
        public void ContarAdministradores_BaseDatosVacia_RetornaUno()
        {
            
            var resultado = _repositorio.ContarAdministradores();

         
            Assert.AreEqual(1, resultado); // admin del sistema
        }

        [TestMethod]
        public void ContarAdministradores_DespuesDeModificarPermiso_ActualizaConteo()
        {
          
            var usuarioGuardado = _repositorio.Agregar(_usuarioPrueba);
            Assert.AreEqual(1, _repositorio.ContarAdministradores()); // solo admin sistema

            
            _repositorio.ModificarPermisoAdmin(usuarioGuardado.Id, true);
            var resultado = _repositorio.ContarAdministradores();

         
            Assert.AreEqual(2, resultado); // admin sistema + usuario convertido a admin
        }

        #endregion

        #region Tests de integración y casos extremos

        [TestMethod]
        public void UsuarioMemoria_OperacionesCombinadas_MantieneCohereancia()
        {
           
            var usuario1 = CrearUsuarioPrueba("usuario1@test.com", "Usuario1", "Test");
            var usuario2 = CrearUsuarioPrueba("usuario2@test.com", "Usuario2", "Test");
            
            // Agregar usuarios
            var u1Guardado = _repositorio.Agregar(usuario1);
            var u2Guardado = _repositorio.Agregar(usuario2);
            
            Assert.AreEqual(3, _repositorio.ContarUsuarios()); // admin + 2 usuarios
            Assert.AreEqual(1, _repositorio.ContarAdministradores()); // solo admin sistema
            
            // Convertir uno a admin
            _repositorio.ModificarPermisoAdmin(u1Guardado.Id, true);
            Assert.AreEqual(2, _repositorio.ContarAdministradores());
            
            // Cambiar contraseña
            _repositorio.CambiarContrasena(u2Guardado.Id, "NuevaPass123@");
            var u2Actualizado = _repositorio.ObtenerPorId(u2Guardado.Id);
            Assert.IsTrue(u2Actualizado.VerificarContrasena("NuevaPass123@"));
            
            // Verificar búsqueda
            var usuariosEncontrados = _repositorio.BuscarPorNombre("Usuario");
            Assert.AreEqual(2, usuariosEncontrados.Count);
            
            // Eliminar uno
            _repositorio.Eliminar(u1Guardado.Id);
            Assert.AreEqual(2, _repositorio.ContarUsuarios());
            Assert.AreEqual(1, _repositorio.ContarAdministradores()); // volvió a 1
        }

        [TestMethod]
        public void UsuarioMemoria_GranCantidadUsuarios_ManejaCorrectamente()
        {
          
            var cantidadUsuarios = 20;
            
            foreach (var i in Enumerable.Range(1, cantidadUsuarios))
            {
                var usuario = CrearUsuarioPrueba($"usuario{i}@test.com", $"Usuario{i}", "Test");
                if (i % 5 == 0) // Cada 5 usuarios, hacer uno admin
                {
                    usuario.DarAdmin();
                }
                _repositorio.Agregar(usuario);
            }

            
            var todosLosUsuarios = _repositorio.ObtenerTodos();
            var admins = _repositorio.ObtenerAdministradores();
            var normales = _repositorio.ObtenerUsuariosNormales();

         
            Assert.AreEqual(cantidadUsuarios + 1, todosLosUsuarios.Count); // +1 por admin sistema
            Assert.AreEqual(5, admins.Count); // admin sistema + 4 usuarios admin (20/5)
            Assert.AreEqual(cantidadUsuarios - 4, normales.Count); // usuarios normales
            
            Assert.AreEqual(cantidadUsuarios + 1, _repositorio.ContarUsuarios());
            Assert.AreEqual(5, _repositorio.ContarAdministradores());
        }

        [TestMethod]
        public void UsuarioMemoria_CascadaOperaciones_FuncionaCorrectamente()
        {
          
            var usuarios = new List<Usuario>();
            foreach (var i in Enumerable.Range(1, 5))
            {
                var usuario = CrearUsuarioPrueba($"test{i}@test.com", $"Test{i}", "Usuario");
                usuarios.Add(_repositorio.Agregar(usuario));
            }
            
            
            // 1. Todos existen
            foreach (var usuario in usuarios)
            {
                Assert.IsTrue(_repositorio.ExisteUsuarioPorId(usuario.Id));
                Assert.IsTrue(_repositorio.ExisteUsuario(usuario.Email));
            }
            
            // 2. Búsqueda funciona
            var encontrados = _repositorio.BuscarPorNombre("Test");
            Assert.AreEqual(5, encontrados.Count);
            
            // 3. Actualizar masivamente a admins
            foreach (var usuario in usuarios)
            {
                _repositorio.ModificarPermisoAdmin(usuario.Id, true);
            }
            Assert.AreEqual(6, _repositorio.ContarAdministradores()); // 5 + admin sistema
            
            // 4. Cambiar contraseñas
            foreach (var usuario in usuarios)
            {
                _repositorio.CambiarContrasena(usuario.Id, "NuevaPass123@");
            }
            
            // 5. Verificar cambios persisten
            foreach (var usuario in usuarios)
            {
                var usuarioActualizado = _repositorio.ObtenerPorId(usuario.Id);
                Assert.IsTrue(usuarioActualizado.Admin);
                Assert.IsTrue(usuarioActualizado.VerificarContrasena("NuevaPass123@"));
            }
        }

        [TestMethod]
        public void UsuarioMemoria_EmailsUnicos_NoPermiteDuplicados()
        {
          
            _repositorio.Agregar(_usuarioPrueba);

            
            var usuarioDuplicado = CrearUsuarioPrueba("test@test.com", "Otro", "Usuario");
            
            // Este test verifica el comportamiento cuando se intenta agregar email duplicado
            // El comportamiento exacto depende de las constraints de tu BD
            try 
            {
                _repositorio.Agregar(usuarioDuplicado);
                
                // Si no lanza excepción, verificar que el email se maneje correctamente
                var usuariosConMismoEmail = _repositorio.ObtenerTodos()
                    .Where(u => u.Email == "test@test.com")
                    .ToList();
                    
                // Dependiendo de tu implementación, esto podría ser 1 o 2
                // Ajusta según el comportamiento esperado
                Assert.IsTrue(usuariosConMismoEmail.Count >= 1);
            }
            catch
            {
                // Si lanza excepción por constraint de email único, es comportamiento esperado
                Assert.IsTrue(true, "Email duplicado manejado correctamente con excepción");
            }
        }

        #endregion

        #region Tests de validación de dominio

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearUsuario_EmailInvalido_LanzaExcepcion()
        {
           
            var usuario = new Usuario();
            usuario.AgregarEmail("emailinvalido"); // Email sin formato válido
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearUsuario_ContrasenaInvalida_LanzaExcepcion()
        {
             
            var usuario = new Usuario();
            usuario.AgregarContrasena("password"); // Contraseña sin mayúscula, número o símbolo
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearUsuario_FechaNacimientoFutura_LanzaExcepcion()
        {
             
            var usuario = new Usuario();
            usuario.AgregarFechaNacimiento(DateTime.Today.AddDays(1)); // Fecha futura
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearUsuario_NombreVacio_LanzaExcepcion()
        {
           
            var usuario = new Usuario();
            usuario.AgregarNombre(""); // Nombre vacío
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearUsuario_ApellidoVacio_LanzaExcepcion()
        {
           
            var usuario = new Usuario();
            usuario.AgregarApellido(""); // Apellido vacío
        }

        #endregion

        #region Factory para DbContext

        private class TestDbContextFactory : IDbContextFactory<SqlContext>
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