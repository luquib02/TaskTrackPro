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
            // Arrange
            string nuevoTitulo = "Tarea de prueba";
            
            // Act
            tarea.Titulo = nuevoTitulo;
            
            // Assert
            Assert.AreEqual(nuevoTitulo, tarea.Titulo, "El título no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_EstablecerTitulo_TituloVacio_LanzaExcepcion()
        {
            // Act
            tarea.Titulo = "";
        }
        
        
        
}