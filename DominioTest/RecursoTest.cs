using Dominio;
namespace DominioTest;

 [TestClass]
    public class RecursoTest
    {
        private Recurso recurso;
        private Tarea tarea;
        
        [TestInitialize]
        public void Inicializar()
        {
            recurso = new Recurso
            {
                Nombre = "Programador Senior",
                Descripcion = "Desarrollador con experiencia en .NET",
                Tipo = TipoRecurso.HUMANO
            };
            tarea = new Tarea
            {
                Titulo = "Implementar login",
                Descripcion = "Crear sistema de autenticación",
                Duracion = 3,
                FechaInicioEstimada = DateTime.Now.AddDays(1)
            };
        }
        [TestMethod]
        public void Recurso_EstablecerNombre_NombreValido()
        {
            
            string nuevoNombre = "Desarrollador Frontend";
            
            
            recurso.Nombre = nuevoNombre;
            
            
            Assert.AreEqual(nuevoNombre, recurso.Nombre, "El nombre no se estableció correctamente");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Recurso_EstablecerNombre_NombreVacio_LanzaExcepcion()
        {
            recurso.Nombre = "";
        }
        
        [TestMethod]
        public void Recurso_EstablecerTipo_TipoValido()
        {
            TipoRecurso nuevoTipo = TipoRecurso.SOFTWARE;
            recurso.Tipo = nuevoTipo;
            
            Assert.AreEqual(nuevoTipo, recurso.Tipo, "El tipo no se estableció correctamente");
        }
    }