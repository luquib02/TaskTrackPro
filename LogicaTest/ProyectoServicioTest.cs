using Dominio;
using Repositorio;
using Logica;

namespace LogicaTest
{
    [TestClass]
    public class ProyectoServicioTest
    {
        private ProyectoServicio _proyectoServicio;
        private ProyectoMemoria _proyectoRepo;
        private UsuarioServicio _usuarioServicio;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        
        private Usuario _adminUser;
        private Usuario _normalUser1;
        private Usuario _normalUser2;
        
        [TestInitialize]
        public void Setup()
        {
            _proyectoRepo = new ProyectoMemoria();
            _usuarioRepo = new UsuarioMemoria(true); // modo test
            _notificacionRepo = new NotificacionMemoria();
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            
            _adminUser = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(2000, 1, 1), "Admin123@");
            _normalUser1 = new Usuario(2, false, "User1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _normalUser2 = new Usuario(3, false, "User2", "Test", "user2@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_adminUser);
            _usuarioRepo.Agregar(_normalUser1);
            _usuarioRepo.Agregar(_normalUser2);
        }
        
        [TestMethod]
        public void CrearProyecto_ConUsuarioLogueado_DebeCrearProyecto()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            string nombre = "Proyecto Test";
            string descripcion = "Descripción del proyecto";
            DateTime fechaInicio = DateTime.Today;
            DateTime fechaFin = DateTime.Today.AddDays(30);
            
            var proyecto = _proyectoServicio.CrearProyecto(nombre, descripcion, fechaInicio, 
                fechaFin, new List<Usuario> { _normalUser2 });
            
            Assert.IsNotNull(proyecto);
            Assert.AreEqual(nombre, proyecto.Nombre);
            Assert.AreEqual(descripcion, proyecto.Descripcion);
            Assert.AreEqual(_normalUser1.Id, proyecto.Roles.Manager.Id);
            Assert.IsTrue(proyecto.Roles.Miembros.Any(m => m.Id == _normalUser2.Id));
        }
        [TestMethod]
        public void ActualizarProyecto_ConPermisoAdmin_DebeActualizarProyecto()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Original", "Descripción original",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            string nuevoNombre = "Proyecto Actualizado";
            string nuevaDescripcion = "Nueva descripción";
            DateTime nuevaFechaInicio = DateTime.Today.AddDays(1);
            DateTime nuevaFechaFin = DateTime.Today.AddDays(40);
            
            _proyectoServicio.ActualizarProyecto(proyecto.IdProyecto, nuevoNombre, nuevaDescripcion,
                nuevaFechaInicio, nuevaFechaFin);
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.AreEqual(nuevoNombre, proyectoActualizado.Nombre);
            Assert.AreEqual(nuevaDescripcion, proyectoActualizado.Descripcion);
            Assert.AreEqual(nuevaFechaInicio, proyectoActualizado.FechaInicio);
            Assert.AreEqual(nuevaFechaFin, proyectoActualizado.FechaFin);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarProyecto_SinPermiso_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            
            _proyectoServicio.ActualizarProyecto(proyecto.IdProyecto, "Nuevo nombre", "Nueva desc",
                DateTime.Today, DateTime.Today.AddDays(30));
        }
        
        [TestMethod]
        public void EliminarProyecto_ConPermiso_DebeEliminarProyecto()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            _proyectoServicio.EliminarProyecto(proyecto.IdProyecto);
            
            Assert.IsNull(_proyectoRepo.ObtenerPorId(proyecto.IdProyecto));
        }
        
        [TestMethod]
        public void ObtenerProyecto_ConPermisoLectura_DebeRetornarProyecto()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser2 });
                
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            
            var proyectoObtenido = _proyectoServicio.ObtenerProyecto(proyecto.IdProyecto);
            
            Assert.IsNotNull(proyectoObtenido);
            Assert.AreEqual(proyecto.IdProyecto, proyectoObtenido.IdProyecto);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerProyecto_SinPermiso_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            var user3 = new Usuario(4, false, "User3", "Test", "user3@test.com",
                new DateTime(1990, 1, 1), "User123@");
            _usuarioRepo.Agregar(user3);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user3@test.com", "User123@");
            
            _proyectoServicio.ObtenerProyecto(proyecto.IdProyecto);
        }
        
        [TestMethod]
        public void ObtenerProyectosUsuario_DebeRetornarProyectosDelUsuario()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto1 = _proyectoServicio.CrearProyecto("Proyecto 1", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
            var proyecto2 = _proyectoServicio.CrearProyecto("Proyecto 2", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            var proyecto3 = _proyectoServicio.CrearProyecto("Proyecto 3", "Desc",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser1 });
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            var proyectos = _proyectoServicio.ObtenerProyectosUsuario();
            
            
            Assert.AreEqual(3, proyectos.Count);
            Assert.IsTrue(proyectos.Any(p => p.IdProyecto == proyecto1.IdProyecto));
            Assert.IsTrue(proyectos.Any(p => p.IdProyecto == proyecto2.IdProyecto));
            Assert.IsTrue(proyectos.Any(p => p.IdProyecto == proyecto3.IdProyecto));
        }
        
        [TestMethod]
        public void ObtenerTodosLosProyectos_ConAdmin_DebeRetornarTodos()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            _proyectoServicio.CrearProyecto("Proyecto 1", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            _proyectoServicio.CrearProyecto("Proyecto 2", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            var proyectos = _proyectoServicio.ObtenerTodosLosProyectos();
            
            Assert.AreEqual(2, proyectos.Count);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerTodosLosProyectos_SinAdmin_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            
            _proyectoServicio.ObtenerTodosLosProyectos();
        }
        
        [TestMethod]
        public void AgregarMiembros_ConPermiso_DebeAgregarMiembros()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
            
            _proyectoServicio.AgregarMiembros(proyecto.IdProyecto, new List<Usuario> { _normalUser2 });
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.IsTrue(proyectoActualizado.Roles.Miembros.Any(m => m.Id == _normalUser2.Id));
        }
        
        [TestMethod]
        public void QuitarMiembros_ConPermiso_DebeQuitarMiembros()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser2 });
            
            _proyectoServicio.QuitarMiembros(proyecto.IdProyecto, new List<Usuario> { _normalUser2 });
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.IsFalse(proyectoActualizado.Roles.Miembros.Any(m => m.Id == _normalUser2.Id));
        }
        
        [TestMethod]
        public void CambiarAdministrador_ConPermiso_DebeCambiarAdministrador()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser2 });
            
            _proyectoServicio.CambiarAdministrador(proyecto.IdProyecto, _normalUser2);
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.AreEqual(_normalUser2.Id, proyectoActualizado.Roles.Manager.Id);
        }
        
        [TestMethod]
        public void AgregarTarea_ConPermiso_DebeAgregarTarea()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            var tarea = new Tarea
            {
                Titulo = "Tarea Test",
                Descripcion = "Descripción tarea",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Today
            };
            
            _proyectoServicio.AgregarTarea(proyecto.IdProyecto, tarea);
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Tareas.Count);
            Assert.AreEqual("Tarea Test", proyectoActualizado.Tareas[0].Titulo);
        }
        
        [TestMethod]
        public void QuitarTarea_ConPermiso_DebeQuitarTarea()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30));
                
            var tarea = new Tarea
            {
                Titulo = "Tarea Test",
                Descripcion = "Descripción tarea",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Today
            };
            
            _proyectoServicio.AgregarTarea(proyecto.IdProyecto, tarea);
            
            _proyectoServicio.QuitarTarea(proyecto.IdProyecto, tarea);
            
            var proyectoActualizado = _proyectoRepo.ObtenerPorId(proyecto.IdProyecto);
            Assert.AreEqual(0, proyectoActualizado.Tareas.Count);
        }
        
        [TestMethod]
        public void ObtenerTareasProyecto_ConPermisoLectura_DebeRetornarTareas()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción",
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _normalUser2 });
                
            var tarea1 = new Tarea
            {
                Titulo = "Tarea 1",
                Descripcion = "Desc 1",
                Duracion = 5
            };
            var tarea2 = new Tarea
            {
                Titulo = "Tarea 2",
                Descripcion = "Desc 2",
                Duracion = 3
            };
            
            _proyectoServicio.AgregarTarea(proyecto.IdProyecto, tarea1);
            _proyectoServicio.AgregarTarea(proyecto.IdProyecto, tarea2);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
            
            
            Assert.AreEqual(2, tareas.Count);
        }
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerProyectoConPermiso_ProyectoInexistente_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
        
            // Intentar obtener proyecto inexistente
            _proyectoServicio.ObtenerProyecto(999);
        }

        [TestMethod]
        public void ObtenerProyectosUsuario_UsuarioConProyectosComoMiembro_DebeRetornarProyectos()
        {
            // Usuario1 crea un proyecto
            _usuarioServicio.Login("user1@test.com", "User123@");
            _proyectoServicio.CrearProyecto("Proyecto 1", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
        
            // Usuario2 crea un proyecto y agrega a Usuario1 como miembro
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user2@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto 2", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            _proyectoServicio.AgregarMiembros(proyecto.IdProyecto, new List<Usuario> { _normalUser1 });
        
            // Verificar que Usuario1 puede ver ambos proyectos
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyectos = _proyectoServicio.ObtenerProyectosUsuario();
        
            Assert.AreEqual(2, proyectos.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AgregarMiembros_ListaVacia_DebeArrojarExcepcion()
        {
            _usuarioServicio.Login("user1@test.com", "User123@");
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
        
            _proyectoServicio.AgregarMiembros(proyecto.IdProyecto, new List<Usuario>());
        }
    }
}