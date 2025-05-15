using Dominio;
using Repositorio;

namespace Logica.Test
{
    [TestClass]
    public class TareaServicioTest
    {
        private TareaServicio _tareaServicio;
        private ProyectoServicio _proyectoServicio;
        private NotificacionServicio _notificacionServicio;
        private UsuarioServicio _usuarioServicio;
        private ProyectoMemoria _proyectoRepo;
        private UsuarioMemoria _usuarioRepo;
        private NotificacionMemoria _notificacionRepo;
        
        private Usuario _admin;
        private Usuario _usuario1;
        private Proyecto _proyecto;
        
        [TestInitialize]
        public void Setup()
        {
            _usuarioRepo = new UsuarioMemoria(true);
            _proyectoRepo = new ProyectoMemoria();
            _notificacionRepo = new NotificacionMemoria();
            
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionServicio, _usuarioServicio, _proyectoRepo);
            
            _admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Admin123@");
            _usuario1 = new Usuario(2, false, "Usuario1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_admin);
            _usuarioRepo.Agregar(_usuario1);
            
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            _proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción", 
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
        }
        
        [TestMethod]
        public void CrearTarea_ConDatosValidos_DebeAgregarTareaAlProyecto()
        {
            
            string titulo = "Nueva Tarea";
            string descripcion = "Descripción de la tarea";
            int duracion = 5;
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, titulo, descripcion, duracion);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            Assert.AreEqual(1, tareas.Count);
            Assert.AreEqual(titulo, tareas[0].Titulo);
            Assert.AreEqual(descripcion, tareas[0].Descripcion);
            Assert.AreEqual(duracion, tareas[0].Duracion);
        }
        
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CrearTarea_SinUsuarioLogueado_DebeArrojarExcepcion()
        {
            
            _usuarioServicio.Logout();
            

            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
        }
        
        [TestMethod]
        public void ActualizarTarea_TareaCritica_DebeNotificar()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            

            tarea1.Duracion = 10;
            _tareaServicio.ActualizarTarea(_proyecto.IdProyecto, tarea1);

            var notificaciones = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.IsTrue(notificaciones.Count > 0);
        }
        
        [TestMethod]
        public void MarcarTareaCompletada_ConPermisos_DebeActualizarEstado()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea = tareas[0];
            

            _tareaServicio.MarcarTareaCompletada(_proyecto.IdProyecto, tarea, DateTime.Now);
            

            Assert.AreEqual(Tarea.EstadoTarea.COMPLETADA, tarea.Estado);
        }
        
        [TestMethod]
        public void AgregarDependencia_ConTareasValidas_DebeCrearDependencia()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            

            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            

            Assert.AreEqual(1, tarea2.Dependencias.Count);
            Assert.IsTrue(tarea2.Dependencias.Contains(tarea1));
        }
        
        [TestMethod]
        public void AsignarRecursos_ConRecursosValidos_DebeAsignarCorrectamente()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea = tareas[0];
            
            var recurso = new Recurso { Nombre = "Recurso Test", Tipo = TipoRecurso.SOFTWARE };
            var recursos = new List<Recurso> { recurso };
            

            _tareaServicio.AsignarRecursos(_proyecto.IdProyecto, tarea, recursos);
            

            Assert.AreEqual(1, tarea.RecursosAsignados.Count);
            Assert.AreEqual(recurso, tarea.RecursosAsignados[0]);
        }
        
        [TestMethod]
        public void CalcularRutaCritica_ConTareasEnSecuencia_DebeRetornarRutaCorrecta()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea3", "Desc3", 4);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            var tarea3 = tareas[2];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea3, tarea2);
            

            var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
            

            Assert.AreEqual(3, rutaCritica.Count);
            Assert.IsTrue(rutaCritica.Contains(tarea1));
            Assert.IsTrue(rutaCritica.Contains(tarea2));
            Assert.IsTrue(rutaCritica.Contains(tarea3));
        }
        
        [TestMethod]
        public void CalcularFechaFinalizacionProyecto_ConTareas_DebeCalcularCorrectamente()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            

            var fechaFin = _tareaServicio.CalcularFechaFinalizacionProyecto(_proyecto);
            

            var fechaEsperada = _proyecto.FechaInicio.AddDays(8); // 5 + 3 días
            Assert.AreEqual(fechaEsperada.Date, fechaFin.Date);
        }
        
        [TestMethod]
        public void CalcularHolguraTarea_TareaNoEnRutaCritica_DebeRetornarHolgura()
        {
            
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea3", "Desc3", 2); // Tarea paralela
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            var tarea3 = tareas[2];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            

            var holgura = _tareaServicio.CalcularHolguraTarea(_proyecto, tarea3);
            

            Assert.IsTrue(holgura > 0); 
        }
        [TestMethod]
    public void CalcularRutaCritica_ProyectoSinTareas_DebeRetornarListaVacia()
    {
        // Crear un proyecto sin tareas
        var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
        Assert.AreEqual(0, rutaCritica.Count);
    }

    [TestMethod]
    public void CalcularHolguraTarea_TareaNoPertenecienteAProyecto_DebeRetornarCero()
    {
        var tareaExterna = new Tarea { Titulo = "Tarea Externa" };
        var holgura = _tareaServicio.CalcularHolguraTarea(_proyecto, tareaExterna);
        Assert.AreEqual(0, holgura);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AgregarDependencia_DependenciaCircular_DebeArrojarExcepcion()
    {
        _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
        _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
        
        var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
        var tarea1 = tareas[0];
        var tarea2 = tareas[1];
        
        // Crear dependencia tarea2 -> tarea1
        _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
        
        // Intentar crear dependencia tarea1 -> tarea2 (circular)
        _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea1, tarea2);
    }

    [TestMethod]
    public void CalcularTiemposMasTardios_TareasSinSucesores_DebeCalcularCorrectamente()
    {
        // Crear tareas paralelas sin sucesores
        _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
        _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);

        // Calcular ruta crítica (indirectamente ejecuta CalcularTiemposMasTardios)
        var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
        
        // Verificar que la tarea de mayor duración está en la ruta crítica
        var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
        Assert.IsTrue(rutaCritica.Contains(tareas[0])); // Tarea1 (5 días)
    }
    }
}