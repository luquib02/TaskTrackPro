using Dominio;
using Repositorio;
using Logica;

namespace LogicaTest
{
    [TestClass]
    public class RecursoServicioTest
    {
        private RecursoServicio _recursoServicio;
        private RecursoMemoria _recursoRepo;
        private UsuarioServicio _usuarioServicio;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        private ProyectoMemoria _proyectoRepo;
        private ProyectoServicio _proyectoServicio;
        
        private Usuario _adminUser;
        private Usuario _normalUser;
        
        [TestInitialize]
        public void Setup()
        {
            _recursoRepo = new RecursoMemoria();
            _usuarioRepo = new UsuarioMemoria(true);
            _notificacionRepo = new NotificacionMemoria();
            _proyectoRepo = new ProyectoMemoria();
            
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio, _proyectoRepo);
            
            _adminUser = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(2000, 1, 1), "Admin123@");
            _normalUser = new Usuario(2, false, "User", "Test", "user@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_adminUser);
            _usuarioRepo.Agregar(_normalUser);
        }
        
        [TestMethod]
        public void CrearRecurso_ConAdminLogueado_DebeCrearRecurso()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            string nombre = "Servidor AWS";
            string descripcion = "Servidor de producción";
            TipoRecurso tipo = TipoRecurso.INFRAESTRUCTURA;
            
            
            var recurso = _recursoServicio.CrearRecurso(nombre, descripcion, tipo);
            
            
            Assert.IsNotNull(recurso);
            Assert.AreEqual(nombre, recurso.Nombre);
            Assert.AreEqual(descripcion, recurso.Descripcion);
            Assert.AreEqual(tipo, recurso.Tipo);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearRecurso_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            
            _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        public void ActualizarRecurso_ConAdminLogueado_DebeActualizarRecurso()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Recurso Original", "Desc Original", TipoRecurso.HUMANO);
            
            string nuevoNombre = "Recurso Actualizado";
            string nuevaDescripcion = "Nueva descripción";
            TipoRecurso nuevoTipo = TipoRecurso.SOFTWARE;
            
            
            _recursoServicio.ActualizarRecurso(recurso.IdRecurso, nuevoNombre, nuevaDescripcion, nuevoTipo);
            
            
            var recursoActualizado = _recursoRepo.ObtenerPorId(recurso.IdRecurso);
            Assert.AreEqual(nuevoNombre, recursoActualizado.Nombre);
            Assert.AreEqual(nuevaDescripcion, recursoActualizado.Descripcion);
            Assert.AreEqual(nuevoTipo, recursoActualizado.Tipo);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _recursoServicio.ActualizarRecurso(recurso.IdRecurso, "Nuevo", "Nueva desc", TipoRecurso.SOFTWARE);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ActualizarRecurso_RecursoNoExiste_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            
            _recursoServicio.ActualizarRecurso(999, "Test", "Test", TipoRecurso.OTRO);
        }
        
        [TestMethod]
        public void EliminarRecurso_ConAdminLogueado_DebeEliminarRecurso()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
            
            
            Assert.IsNull(_recursoRepo.ObtenerPorId(recurso.IdRecurso));
        }
        
        [TestMethod]
        public void EliminarRecurso_DebeDesasignarDeTodasLasTareas()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Desarrollador", "Dev Senior", TipoRecurso.HUMANO);
            
            var proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            var tarea = new Tarea
            {
                Titulo = "Tarea Test",
                Descripcion = "Desc",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Today
            };
            _proyectoServicio.AgregarTarea(proyecto.IdProyecto, tarea);
            
            tarea.AsignarRecurso(recurso);
            
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
            
            
            Assert.IsNull(_recursoRepo.ObtenerPorId(recurso.IdRecurso));
            Assert.IsFalse(tarea.RecursosAsignados.Contains(recurso));
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EliminarRecurso_ConUsuarioNormal_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
        }
        
        [TestMethod]
        public void ObtenerRecurso_ConUsuarioLogueado_DebeRetornarRecurso()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            
            _usuarioServicio.Logout();
            _usuarioServicio.Login("user@test.com", "User123@");
            
            
            var recursoObtenido = _recursoServicio.ObtenerRecurso(recurso.IdRecurso);
            
            
            Assert.IsNotNull(recursoObtenido);
            Assert.AreEqual(recurso.IdRecurso, recursoObtenido.IdRecurso);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ObtenerRecurso_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Test", "Test", TipoRecurso.OTRO);
            _usuarioServicio.Logout();
            
            
            _recursoServicio.ObtenerRecurso(recurso.IdRecurso);
        }
        
        [TestMethod]
        public void ObtenerTodosLosRecursos_ConUsuarioLogueado_DebeRetornarRecursos()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Recurso 1", "Desc 1", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 2", "Desc 2", TipoRecurso.SOFTWARE);
            _recursoServicio.CrearRecurso("Recurso 3", "Desc 3", TipoRecurso.INFRAESTRUCTURA);
            
            
            var recursos = _recursoServicio.ObtenerTodosLosRecursos();
            
            
            Assert.AreEqual(3, recursos.Count);
        }
        
        [TestMethod]
        public void ObtenerRecursosPorTipo_ConUsuarioLogueado_DebeRetornarRecursosFiltrados()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Recurso 1", "Desc 1", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 2", "Desc 2", TipoRecurso.SOFTWARE);
            _recursoServicio.CrearRecurso("Recurso 3", "Desc 3", TipoRecurso.HUMANO);
            _recursoServicio.CrearRecurso("Recurso 4", "Desc 4", TipoRecurso.INFRAESTRUCTURA);
            
            
            var recursosHumanos = _recursoServicio.ObtenerRecursosPorTipo(TipoRecurso.HUMANO);
            
            
            Assert.AreEqual(2, recursosHumanos.Count);
            Assert.IsTrue(recursosHumanos.All(r => r.Tipo == TipoRecurso.HUMANO));
        }
        
        [TestMethod]
        public void BuscarRecursosPorNombre_ConUsuarioLogueado_DebeRetornarRecursosFiltrados()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            _recursoServicio.CrearRecurso("Servidor AWS", "Desc 1", TipoRecurso.INFRAESTRUCTURA);
            _recursoServicio.CrearRecurso("Servidor Azure", "Desc 2", TipoRecurso.INFRAESTRUCTURA);
            _recursoServicio.CrearRecurso("Desarrollador Senior", "Desc 3", TipoRecurso.HUMANO);
            
            
            var servidores = _recursoServicio.BuscarRecursosPorNombre("Servidor");
            
            
            Assert.AreEqual(2, servidores.Count);
            Assert.IsTrue(servidores.All(r => r.Nombre.Contains("Servidor")));
        }
        
        [TestMethod]
        public void EliminarRecurso_DebeDesasignarDeMultiplesTareasYProyectos()
        {
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            var recurso = _recursoServicio.CrearRecurso("Servidor", "Server de producción", TipoRecurso.INFRAESTRUCTURA);
            
            var proyecto1 = _proyectoServicio.CrearProyecto("Proyecto 1", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            var tarea1 = new Tarea
            {
                Titulo = "Tarea 1",
                Descripcion = "Desc",
                Duracion = 5,
                FechaInicioEstimada = DateTime.Today
            };
            _proyectoServicio.AgregarTarea(proyecto1.IdProyecto, tarea1);
            tarea1.AsignarRecurso(recurso);
            
            var proyecto2 = _proyectoServicio.CrearProyecto("Proyecto 2", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            var tarea2 = new Tarea
            {
                Titulo = "Tarea 2",
                Descripcion = "Desc",
                Duracion = 3,
                FechaInicioEstimada = DateTime.Today
            };
            _proyectoServicio.AgregarTarea(proyecto2.IdProyecto, tarea2);
            tarea2.AsignarRecurso(recurso);
            
            
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
            
            
            Assert.IsNull(_recursoRepo.ObtenerPorId(recurso.IdRecurso));
            Assert.IsFalse(tarea1.RecursosAsignados.Contains(recurso));
            Assert.IsFalse(tarea2.RecursosAsignados.Contains(recurso));
        }
        [TestMethod]
        public void DesasignarRecursoDeTodosLosProyectos_RecursoAsignadoAMultiplesProyectos_DebeDesasignar()
        {
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            var recurso = _recursoServicio.CrearRecurso("Recurso Test", "Desc", TipoRecurso.SOFTWARE);
        
            // Crear dos proyectos con tareas y asignar el recurso a ambos
            var proyecto1 = _proyectoServicio.CrearProyecto("Proyecto1", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            var tarea1 = new Tarea { Titulo = "Tarea1", Duracion = 5 };
            _proyectoServicio.AgregarTarea(proyecto1.IdProyecto, tarea1);
            tarea1.AsignarRecurso(recurso);
        
            var proyecto2 = _proyectoServicio.CrearProyecto("Proyecto2", "Desc", DateTime.Today, DateTime.Today.AddDays(30));
            var tarea2 = new Tarea { Titulo = "Tarea2", Duracion = 3 };
            _proyectoServicio.AgregarTarea(proyecto2.IdProyecto, tarea2);
            tarea2.AsignarRecurso(recurso);
        
            // Eliminar el recurso (invoca DesasignarRecursoDeTodosLosProyectos)
            _recursoServicio.EliminarRecurso(recurso.IdRecurso);
        
            // Verificar que el recurso fue desasignado de ambas tareas
            var tareas1 = _proyectoServicio.ObtenerTareasProyecto(proyecto1.IdProyecto);
            var tareas2 = _proyectoServicio.ObtenerTareasProyecto(proyecto2.IdProyecto);
        
            Assert.AreEqual(0, tareas1[0].RecursosAsignados.Count);
            Assert.AreEqual(0, tareas2[0].RecursosAsignados.Count);
        }
    }
}