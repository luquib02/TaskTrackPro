using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

 [TestClass]
    public class RecursoTest
    {
        private Recurso recurso;
        private Tarea tarea;
        
        [TestInitialize]
        public void Inicializar()
        {
            // Crear un recurso para las pruebas
            recurso = new Recurso
            {
                Nombre = "Programador Senior",
                Descripcion = "Desarrollador con experiencia en .NET",
                Tipo = TipoRecurso.HUMANO
            };
            
            // Crear una tarea para las pruebas
            tarea = new Tarea
            {
                Titulo = "Implementar login",
                Descripcion = "Crear sistema de autenticación",
                Duracion = 3,
                FechaInicioEstimada = DateTime.Now.AddDays(1)
            };
        }
        
        [TestMethod]
        public void Recurso_AsignarTarea_AsignacionCorrecta()
        {
            // Act
            recurso.AsignarTarea(tarea);
            
            // Assert
            Assert.IsTrue(recurso.TareasAsignadas.Contains(tarea), "La tarea no se asignó correctamente al recurso");
            Assert.IsTrue(tarea.RecursosAsignados.Contains(recurso), "El recurso no se asignó correctamente a la tarea");
        }
        
        [TestMethod]
        public void Recurso_DesasignarTarea_DesasignacionCorrecta()
        {
            // Arrange
            recurso.AsignarTarea(tarea);
            
            // Act
            recurso.DesasignarTarea(tarea);
            
            // Assert
            Assert.IsFalse(recurso.TareasAsignadas.Contains(tarea), "La tarea no se desasignó correctamente del recurso");
            Assert.IsFalse(tarea.RecursosAsignados.Contains(recurso), "El recurso no se desasignó correctamente de la tarea");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Recurso_AsignarTareaNula_LanzaExcepcion()
        {
            // Act
            recurso.AsignarTarea(null);
        }
        
        [TestMethod]
        public void Recurso_EstablecerNombre_NombreValido()
        {
            // Arrange
            string nuevoNombre = "Desarrollador Frontend";
            
            // Act
            recurso.Nombre = nuevoNombre;
            
            // Assert
            Assert.AreEqual(nuevoNombre, recurso.Nombre, "El nombre no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Recurso_EstablecerNombre_NombreVacio_LanzaExcepcion()
        {
            // Act
            recurso.Nombre = "";
        }
        
        [TestMethod]
        public void Recurso_EstablecerTipo_TipoValido()
        {
            // Arrange
            TipoRecurso nuevoTipo = TipoRecurso.SOFTWARE;
            
            // Act
            recurso.Tipo = nuevoTipo;
            
            // Assert
            Assert.AreEqual(nuevoTipo, recurso.Tipo, "El tipo no se estableció correctamente");
        }
    }
}