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
            string nuevaDescripcion = "Descripción de la tarea de prueba";
            
            tarea.Descripcion = nuevaDescripcion;
            
            Assert.AreEqual(nuevaDescripcion, tarea.Descripcion, "La descripción no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_EstablecerDescripcion_DescripcionVacia_LanzaExcepcion()
        {
            tarea.Descripcion = "";
        }
        
        [TestMethod]
        public void Tarea_EstablecerDuracion_DuracionValida()
        {
            int nuevaDuracion = 5;
            
            tarea.Duracion = nuevaDuracion;
            
            Assert.AreEqual(nuevaDuracion, tarea.Duracion, "La duración no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_EstablecerDuracion_DuracionNegativa_LanzaExcepcion()
        {
            tarea.Duracion = -1;
        }
        
        [TestMethod]
        public void Tarea_EstablecerFechaInicioEstimada_FechaValida()
        {
            DateTime fechaInicio = DateTime.Now.AddDays(1);
    
            tarea.FechaInicioEstimada = fechaInicio;
    
            Assert.AreEqual(fechaInicio, tarea.FechaInicioEstimada, "La fecha de inicio estimada no se estableció correctamente");
        }
        
        [TestMethod]
        public void Tarea_AgregarDependencia_DependenciaValida()
        {
          
            Tarea tareaPrevia = new Tarea
            {
                Titulo = "Tarea Previa",
                Descripcion = "Descripción de tarea previa",
                Duracion = 2
            };
            
            tarea.AgregarDependencia(tareaPrevia, tipo: Tarea.TipoDependencia.FinAInicio);
            
            CollectionAssert.Contains(tarea.Dependencias.ToArray(), tareaPrevia, "La dependencia no se agregó correctamente");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Tarea_AgregarDependencia_DependenciaNula_LanzaExcepcion()
        {
            tarea.AgregarDependencia(null,Tarea.TipoDependencia.InicioAInicio);
        }
}