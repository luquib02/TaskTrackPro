using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Tarea))]

public class TareaTest
{
        private Tarea tarea;
        
        [TestInitialize]
        public void Inicializar()
        {
            tarea = new Tarea();
        }
        
        [TestMethod]
        public void Tarea_EstablecerTitulo_TituloValido()
        {
            string nuevoTitulo = "Tarea de prueba";
            
            tarea.Titulo = nuevoTitulo;
            
            Assert.AreEqual(nuevoTitulo, tarea.Titulo, "El título no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_EstablecerTitulo_TituloVacio_LanzaExcepcion()
        {
            
            tarea.Titulo = "";
        }
        
        [TestMethod]
        public void Tarea_EstablecerDescripcion_DescripcionValida()
        {
            // Arrange
            string nuevaDescripcion = "Descripción de la tarea de prueba";
            
            // Act
            tarea.Descripcion = nuevaDescripcion;
            
            // Assert
            Assert.AreEqual(nuevaDescripcion, tarea.Descripcion, "La descripción no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_EstablecerDescripcion_DescripcionVacia_LanzaExcepcion()
        {
            // Act
            tarea.Descripcion = "";
        }
        
}