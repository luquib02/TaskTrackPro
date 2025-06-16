using Dominio;
using Microsoft.EntityFrameworkCore;
using Repositorio;


namespace RepositorioTests
{
    [TestClass]
    public class ProyectoMemoriaTest
    {
        private IDbContextFactory<SqlContext> _contextFactory;
        private ProyectoMemoria _repositorio;
        private Usuario _adminUsuario;
        private Usuario _miembroUsuario;

        [TestInitialize]
        public void Inicializar()
        {
            var opciones = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _contextFactory = new TestDbContextFactory(opciones);
            _repositorio = new ProyectoMemoria(_contextFactory);
            
            // Crear usuarios de prueba en la base de datos
            using (var contexto = _contextFactory.CreateDbContext())
            {
                // Usar el constructor con parámetros para Usuario
                _adminUsuario = new Usuario(1, true, "Admin", "Test", "admin@test.com", 
                    new DateTime(1990, 1, 1), "Admin123@");
                
                _miembroUsuario = new Usuario(2, false, "Miembro", "Test", "miembro@test.com", 
                    new DateTime(1990, 1, 1), "Miembro123@");
                
                contexto.Usuarios.Add(_adminUsuario);
                contexto.Usuarios.Add(_miembroUsuario);
                contexto.SaveChanges();
            }
        }

        [TestCleanup]
        public void Limpiar()
        {
            using var contexto = _contextFactory.CreateDbContext();
            contexto.Database.EnsureDeleted();
        }

        private Proyecto CrearProyectoValido(string nombre = "Proyecto Test")
        {
            var proyecto = new Proyecto();
            proyecto.ModificarNombre(nombre);
            proyecto.ModificarDescripcion("Descripción del proyecto");
            proyecto.ModificarFechaInicio(DateTime.Now);
            proyecto.ModificarFechaFin(DateTime.Now.AddDays(30));
            
            var roles = new Roles(_adminUsuario);
            roles.AgregarMiembro(new List<Usuario> { _miembroUsuario });
            proyecto.Roles = roles;
            
            return proyecto;
        }

        [TestMethod]
        public void Agregar_ProyectoValido_RetornaProyectoConId()
        {
            var proyecto = CrearProyectoValido();

            var resultado = _repositorio.Agregar(proyecto);

            Assert.IsNotNull(resultado);
            Assert.IsTrue(resultado.IdProyecto > 0);
            Assert.AreEqual("Proyecto Test", resultado.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Agregar_ProyectoNulo_LanzaExcepcion()
        {
            _repositorio.Agregar(null);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Agregar_ProyectoSinRoles_LanzaExcepcion()
        {
            var proyecto = new Proyecto();
            proyecto.ModificarNombre("Test");
            proyecto.ModificarDescripcion("Descripción");
            proyecto.ModificarFechaInicio(DateTime.Now);
            proyecto.ModificarFechaFin(DateTime.Now.AddDays(30));
            // No asignar Roles - el proyecto tendrá Roles = null

            _repositorio.Agregar(proyecto);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Agregar_ManagerNoExiste_LanzaExcepcion()
        {
            var usuarioInexistente = new Usuario(999, true, "NoExiste", "NoExiste", 
                "noexiste@test.com", new DateTime(1990, 1, 1), "NoExiste123@");
            
            var proyecto = new Proyecto();
            proyecto.ModificarNombre("Test");
            proyecto.ModificarDescripcion("Descripción");
            proyecto.ModificarFechaInicio(DateTime.Now);
            proyecto.ModificarFechaFin(DateTime.Now.AddDays(30));
            proyecto.Roles = new Roles(usuarioInexistente);

            _repositorio.Agregar(proyecto);
        }

        [TestMethod]
        public void Agregar_ProyectoConMiembrosQueNoExisten_IgnoraMiembrosInexistentes()
        {
            var miembroInexistente = new Usuario(999, false, "NoExiste", "NoExiste", 
                "noexiste@test.com", new DateTime(1990, 1, 1), "NoExiste123@");
            
            var proyecto = new Proyecto();
            proyecto.ModificarNombre("Test");
            proyecto.ModificarDescripcion("Descripción");
            proyecto.ModificarFechaInicio(DateTime.Now);
            proyecto.ModificarFechaFin(DateTime.Now.AddDays(30));
            
            var roles = new Roles(_adminUsuario);
            roles.AgregarMiembro(new List<Usuario> { _miembroUsuario, miembroInexistente });
            proyecto.Roles = roles;

            var resultado = _repositorio.Agregar(proyecto);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(1, resultado.Roles.MiembrosNavegacion.Count);
        }

        [TestMethod]
        public void MiembroEnBd_UsuarioExiste_RetornaUsuario()
        {
            var resultado = _repositorio.MiembroEnBd(_adminUsuario);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(_adminUsuario.Id, resultado.Id);
        }

        [TestMethod]
        public void MiembroEnBd_UsuarioNoExiste_RetornaNull()
        {
            var usuarioInexistente = new Usuario();
            usuarioInexistente.AgregarId(999);

            var resultado = _repositorio.MiembroEnBd(usuarioInexistente);

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void QuitarMiembrosDirecto_ProyectoExisteYMiembrosValidos_RetornaTrue()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            var idsAQuitar = new List<int> { _miembroUsuario.Id };

            var resultado = _repositorio.QuitarMiembrosDirecto(proyectoGuardado.IdProyecto, idsAQuitar);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(0, proyectoActualizado.Roles.MiembrosNavegacion.Count);
        }

        [TestMethod]
        public void QuitarMiembrosDirecto_ProyectoNoExiste_RetornaFalse()
        {
            var resultado = _repositorio.QuitarMiembrosDirecto(999, new List<int> { 1 });

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void QuitarMiembrosDirecto_MiembrosNoExisten_NoAfectaProyecto()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            var idsInexistentes = new List<int> { 999, 1000 };

            var resultado = _repositorio.QuitarMiembrosDirecto(proyectoGuardado.IdProyecto, idsInexistentes);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Roles.MiembrosNavegacion.Count);
        }

        [TestMethod]
        public void ObtenerPorId_ProyectoExiste_RetornaProyectoConRelaciones()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);

            var resultado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(proyectoGuardado.IdProyecto, resultado.IdProyecto);
            Assert.IsNotNull(resultado.Roles);
            Assert.IsNotNull(resultado.Roles.Manager);
            Assert.IsNotNull(resultado.Roles.MiembrosNavegacion);
            Assert.IsNotNull(resultado.Tareas);
        }

        [TestMethod]
        public void ObtenerPorId_ProyectoNoExiste_RetornaNull()
        {
            var resultado = _repositorio.ObtenerPorId(999);

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerTodos_SinProyectos_RetornaListaVacia()
        {
            var resultado = _repositorio.ObtenerTodos();

            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerTodos_ConProyectos_RetornaTodos()
        {
            _repositorio.Agregar(CrearProyectoValido("Proyecto 1"));
            _repositorio.Agregar(CrearProyectoValido("Proyecto 2"));

            var resultado = _repositorio.ObtenerTodos();

            Assert.AreEqual(2, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorAdministrador_ExistenProyectos_RetornaProyectosDelAdmin()
        {
            var proyecto1 = CrearProyectoValido("Proyecto Admin");
            _repositorio.Agregar(proyecto1);
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto Otro Admin");
            proyecto2.ModificarDescripcion("Descripción");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(30));
            proyecto2.Roles = new Roles(_miembroUsuario);
            _repositorio.Agregar(proyecto2);

            var resultado = _repositorio.ObtenerPorAdministrador(_adminUsuario.Id);

            Assert.AreEqual(1, resultado.Count);
            Assert.AreEqual("Proyecto Admin", resultado[0].Nombre);
        }

        [TestMethod]
        public void ObtenerPorAdministrador_AdminSinProyectos_RetornaListaVacia()
        {
            var resultado = _repositorio.ObtenerPorAdministrador(999);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorMiembro_ExistenProyectos_RetornaProyectosDelMiembro()
        {
            _repositorio.Agregar(CrearProyectoValido());

            var resultado = _repositorio.ObtenerPorMiembro(_miembroUsuario.Id);

            Assert.AreEqual(1, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorMiembro_MiembroSinProyectos_RetornaListaVacia()
        {
            var resultado = _repositorio.ObtenerPorMiembro(999);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void Actualizar_ProyectoExistente_ActualizaCorrectamente()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            proyectoGuardado.ModificarNombre("Nombre Actualizado");
            proyectoGuardado.ModificarDescripcion("Descripción Actualizada");

            var resultado = _repositorio.Actualizar(proyectoGuardado);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual("Nombre Actualizado", proyectoActualizado.Nombre);
            Assert.AreEqual("Descripción Actualizada", proyectoActualizado.Descripcion);
        }

        [TestMethod]
        public void Actualizar_ProyectoNoExiste_RetornaFalse()
        {
            var proyectoInexistente = CrearProyectoValido();
            proyectoInexistente.IdProyecto = 999;

            var resultado = _repositorio.Actualizar(proyectoInexistente);

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Actualizar_CambiarManager_ActualizaCorrectamente()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            proyectoGuardado.Roles.EstablecerProjectManager(_miembroUsuario);

            var resultado = _repositorio.Actualizar(proyectoGuardado);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(_miembroUsuario.Id, proyectoActualizado.Roles.Manager.Id);
        }

        [TestMethod]
        public void Actualizar_ModificarMiembros_ActualizaCorrectamente()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            proyectoGuardado.Roles.MiembrosNavegacion.Clear();
            proyectoGuardado.Roles.MiembrosNavegacion.Add(_adminUsuario);

            var resultado = _repositorio.Actualizar(proyectoGuardado);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Roles.MiembrosNavegacion.Count);
            Assert.AreEqual(_adminUsuario.Id, proyectoActualizado.Roles.MiembrosNavegacion.First().Id);
        }

        [TestMethod]
        public void Actualizar_AgregarTarea_ActualizaCorrectamente()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            var tarea = new Tarea
            {
                Titulo = "Tarea Nueva",
                Descripcion = "Descripción tarea",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Now,
                ProyectoId = proyectoGuardado.IdProyecto
            };
            proyectoGuardado.agregarTarea(tarea);

            var resultado = _repositorio.Actualizar(proyectoGuardado);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Tareas.Count);
            Assert.AreEqual("Tarea Nueva", proyectoActualizado.Tareas[0].Titulo);
        }

        [TestMethod]
        public void Eliminar_ProyectoExiste_RetornaTrue()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);

            var resultado = _repositorio.Eliminar(proyectoGuardado.IdProyecto);

            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(proyectoGuardado.IdProyecto));
        }

        [TestMethod]
        public void Eliminar_ProyectoNoExiste_RetornaFalse()
        {
            var resultado = _repositorio.Eliminar(999);

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_ProyectoConTareas_EliminaTodo()
        {
            var proyecto = CrearProyectoValido();
            var tarea = new Tarea
            {
                Titulo = "Tarea",
                Descripcion = "Descripción",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Now
            };
            proyecto.agregarTarea(tarea);
            var proyectoGuardado = _repositorio.Agregar(proyecto);

            var resultado = _repositorio.Eliminar(proyectoGuardado.IdProyecto);

            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(proyectoGuardado.IdProyecto));
        }

        [TestMethod]
        public void AgregarTareaAProyecto_ProyectoExiste_RetornaTrue()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            var tarea = new Tarea
            {
                Titulo = "Nueva Tarea",
                Descripcion = "Descripción de la tarea",
                Duracion = 10,
                FechaInicioEstimada = DateTime.Now
            };

            var resultado = _repositorio.AgregarTareaAProyecto(proyectoGuardado.IdProyecto, tarea);

            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoGuardado.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Tareas.Count);
            Assert.AreEqual("Nueva Tarea", proyectoActualizado.Tareas[0].Titulo);
        }

        [TestMethod]
        public void AgregarTareaAProyecto_ProyectoNoExiste_RetornaFalse()
        {
            var tarea = new Tarea
            {
                Titulo = "Tarea",
                Descripcion = "Descripción",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Now
            };

            var resultado = _repositorio.AgregarTareaAProyecto(999, tarea);

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void AgregarTareaAProyecto_ExcepcionAlAgregar_RetornaFalse()
        {
            var proyecto = CrearProyectoValido();
            var proyectoGuardado = _repositorio.Agregar(proyecto);
            
            // Tarea inválida que causará excepción
            var tareaInvalida = new Tarea();

            var resultado = _repositorio.AgregarTareaAProyecto(proyectoGuardado.IdProyecto, tareaInvalida);

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Constructor_ConFactoryValido_CreaInstancia()
        {
            var repositorio = new ProyectoMemoria(_contextFactory);

            Assert.IsNotNull(repositorio);
        }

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
    }
}