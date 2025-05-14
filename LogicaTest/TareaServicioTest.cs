using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dominio;
using Repositorio;
using System;
using System.Collections.Generic;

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
            // Inicializar repositorios
            _usuarioRepo = new UsuarioMemoria(true);
            _proyectoRepo = new ProyectoMemoria();
            _notificacionRepo = new NotificacionMemoria();
            
            // Inicializar servicios
            _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
            _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
            _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
            _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionServicio, _usuarioServicio, _proyectoRepo);
            
            // Crear usuarios de prueba
            _admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
                new DateTime(1990, 1, 1), "Admin123@");
            _usuario1 = new Usuario(2, false, "Usuario1", "Test", "user1@test.com",
                new DateTime(1990, 1, 1), "User123@");
                
            _usuarioRepo.Agregar(_admin);
            _usuarioRepo.Agregar(_usuario1);
            
            // Login como admin
            _usuarioServicio.Login("admin@test.com", "Admin123@");
            
            // Crear proyecto de prueba
            _proyecto = _proyectoServicio.CrearProyecto("Proyecto Test", "Descripción", 
                DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
        }
        
        [TestMethod]
        public void CrearTarea_ConDatosValidos_DebeAgregarTareaAlProyecto()
        {
            // Arrange
            string titulo = "Nueva Tarea";
            string descripcion = "Descripción de la tarea";
            int duracion = 5;
            
            // Act
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, titulo, descripcion, duracion);
            
            // Assert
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
            // Arrange
            _usuarioServicio.Logout();
            
            // Act
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
        }
        
        [TestMethod]
        public void ActualizarTarea_TareaCritica_DebeNotificar()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            // Hacer que tarea2 dependa de tarea1
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            
            // Act
            tarea1.Duracion = 10; // Cambiar duración de tarea crítica
            _tareaServicio.ActualizarTarea(_proyecto.IdProyecto, tarea1);
            
            // Assert - verificar que se generaron notificaciones
            var notificaciones = _notificacionRepo.ObtenerPorUsuario(_admin.Id);
            Assert.IsTrue(notificaciones.Count > 0);
        }
        
        [TestMethod]
        public void MarcarTareaCompletada_ConPermisos_DebeActualizarEstado()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea = tareas[0];
            
            // Act
            _tareaServicio.MarcarTareaCompletada(_proyecto.IdProyecto, tarea, DateTime.Now);
            
            // Assert
            Assert.AreEqual(Tarea.EstadoTarea.COMPLETADA, tarea.Estado);
        }
        
        [TestMethod]
        public void AgregarDependencia_ConTareasValidas_DebeCrearDependencia()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            // Act
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            
            // Assert
            Assert.AreEqual(1, tarea2.Dependencias.Count);
            Assert.IsTrue(tarea2.Dependencias.Contains(tarea1));
        }
        
        [TestMethod]
        public void AsignarRecursos_ConRecursosValidos_DebeAsignarCorrectamente()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea", "Desc", 5);
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea = tareas[0];
            
            var recurso = new Recurso { Nombre = "Recurso Test", Tipo = TipoRecurso.SOFTWARE };
            var recursos = new List<Recurso> { recurso };
            
            // Act
            _tareaServicio.AsignarRecursos(_proyecto.IdProyecto, tarea, recursos);
            
            // Assert
            Assert.AreEqual(1, tarea.RecursosAsignados.Count);
            Assert.AreEqual(recurso, tarea.RecursosAsignados[0]);
        }
        
        [TestMethod]
        public void CalcularRutaCritica_ConTareasEnSecuencia_DebeRetornarRutaCorrecta()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea3", "Desc3", 4);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            var tarea3 = tareas[2];
            
            // Crear dependencias: tarea1 -> tarea2 -> tarea3
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea3, tarea2);
            
            // Act
            var rutaCritica = _tareaServicio.CalcularRutaCritica(_proyecto);
            
            // Assert
            Assert.AreEqual(3, rutaCritica.Count);
            Assert.IsTrue(rutaCritica.Contains(tarea1));
            Assert.IsTrue(rutaCritica.Contains(tarea2));
            Assert.IsTrue(rutaCritica.Contains(tarea3));
        }
        
        [TestMethod]
        public void CalcularFechaFinalizacionProyecto_ConTareas_DebeCalcularCorrectamente()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            
            // Act
            var fechaFin = _tareaServicio.CalcularFechaFinalizacionProyecto(_proyecto);
            
            // Assert
            var fechaEsperada = _proyecto.FechaInicio.AddDays(8); // 5 + 3 días
            Assert.AreEqual(fechaEsperada.Date, fechaFin.Date);
        }
        
        [TestMethod]
        public void CalcularHolguraTarea_TareaNoEnRutaCritica_DebeRetornarHolgura()
        {
            // Arrange
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea1", "Desc1", 5);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea2", "Desc2", 3);
            _tareaServicio.CrearTarea(_proyecto.IdProyecto, "Tarea3", "Desc3", 2); // Tarea paralela
            
            var tareas = _proyectoServicio.ObtenerTareasProyecto(_proyecto.IdProyecto);
            var tarea1 = tareas[0];
            var tarea2 = tareas[1];
            var tarea3 = tareas[2];
            
            _tareaServicio.AgregarDependencia(_proyecto.IdProyecto, tarea2, tarea1);
            
            // Act
            var holgura = _tareaServicio.CalcularHolguraTarea(_proyecto, tarea3);
            
            // Assert
            Assert.IsTrue(holgura > 0); // La tarea3 no está en la ruta crítica
        }
    }
}