using Dominio;
using JetBrains.Annotations;

namespace DominioTest;

[TestClass]
[TestSubject(typeof(Proyecto))]
public class ProyectoTest
{
     // Instancia de proyecto para realizar las pruebas
    private Proyecto p = new Proyecto();
    
    // Test para idProyecto
    [TestMethod]
    public void set_y_get_idProyecto()
    {
        int aSetear = 1234;
        p.IdProyecto = aSetear;
        bool resultado = p.IdProyecto.Equals(aSetear);
        Assert.IsTrue(resultado);
}
    // Test para nombre
    [TestMethod]
    public void SetYGetNombre_DeberiaEstablecerYRecuperarCorrectamente()
    {
        string valorEsperado = "Proyecto A";
        p.Nombre = valorEsperado;
        string valorObtenido = p.Nombre;
    
        Assert.AreEqual(valorEsperado, valorObtenido, "El nombre no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetNombre_Invalido_DeberiaLanzarExcepcion()
    {
        p.Nombre = string.Empty; // Valor inválido
    }

    // Test para descripcion
    [TestMethod]
    public void SetYGetDescripcion_DeberiaEstablecerYRecuperarCorrectamente()
    {
        string valorEsperado = "Descripción del proyecto A";
        p.Descripcion = valorEsperado;
        string valorObtenido = p.Descripcion;
    
        Assert.AreEqual(valorEsperado, valorObtenido, "La descripción no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetDescripcion_Invalida_DeberiaLanzarExcepcion()
    {
        p.Descripcion = null; // Valor inválido
    }

    // Test para fechaInicio
    [TestMethod]
    public void SetYGetFechaInicio_DeberiaEstablecerYRecuperarCorrectamente()
    {
        DateTime valorEsperado = new DateTime(2023, 1, 1);
        p.FechaInicio = valorEsperado;
        DateTime valorObtenido = p.FechaInicio;
    
        Assert.AreEqual(valorEsperado, valorObtenido, "La fecha de inicio no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetFechaInicio_Invalida_DeberiaLanzarExcepcion()
    {
        p.FechaInicio = default; // Valor inválido
    }

    // Test para fechaFin
    [TestMethod]
    public void SetYGetFechaFin_DeberiaEstablecerYRecuperarCorrectamente()
    {
        p.FechaInicio = new DateTime(2023, 1, 1); // Se necesita para test validación de rango de FechaFin
        DateTime valorEsperado = new DateTime(2023, 12, 31);
        p.FechaFin = valorEsperado;
        DateTime valorObtenido = p.FechaFin;
    
        Assert.AreEqual(valorEsperado, valorObtenido, "La fecha de fin no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetFechaFin_Invalida_DeberiaLanzarExcepcion()
    {
        p.FechaInicio = new DateTime(2023, 1, 1); 
        p.FechaFin = new DateTime(2022, 12, 31); // FechaFin < FechaInicio
    }
    [TestMethod]
    public void SetYGetHolgura_DeberiaEstablecerYRecuperarCorrectamente()
    {
        int valorEsperado = 203;
        p.Holgura = valorEsperado;
        int valorObtenido = p.Holgura;
    
        Assert.AreEqual(valorEsperado, valorObtenido, "La holgura no se estableció o recuperó correctamente.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetHolgura_Negativa_DeberiaLanzarExcepcion()
    {
        p.Holgura = -10; // Valor inválido
    }
    [TestMethod]
    public void SetYGetAdministrador_DeberiaEstablecerYRecuperarCorrectamente()
    {
        p.Administrador = 1001; // ID válido
        Assert.AreEqual(1001, p.Administrador, "El ID del administrador no corresponde al valor esperado.");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void SetAdministrador_Invalido_DeberiaLanzarExcepcion()
    {
        p.Administrador = 0; // ID inválido
    }

        [TestMethod]
        public void SetYGetMiembros_DeberiaEstablecerYRecuperarCorrectamente()
        {
            var miembrosEsperados = new int[] { 2001, 2002, 2003 };
            p.Miembros = miembrosEsperados;
        
            CollectionAssert.AreEqual(miembrosEsperados, p.Miembros, "La lista de miembros no corresponde a los valores esperados.");
        }
        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void SetMiembros_Vacios_DeberiaLanzarExcepcion()
        {
            p.Miembros = Array.Empty<int>(); // Colección vacía
        }

        [TestMethod]
        public void Proyecto_AdministradorDefault_DeberiaSerCero()
        {
            var proyecto = new Proyecto();
            
            Assert.AreEqual(0, proyecto.Administrador, "El valor por defecto del administrador debería ser 0.");
        }

        [TestMethod]
        public void Proyecto_MiembrosSinAsignar_DeberiaSerNulo()
        {
            var proyecto = new Proyecto();
            
            Assert.IsNull(proyecto.Miembros, "La colección de miembros por defecto debería ser nula.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Proyecto_AsignarAdministradorInvalido_DeberiaFallar()
        {
            var proyecto = new Proyecto();
            
            proyecto.Administrador = -1;
            
            Assert.IsTrue(proyecto.Administrador < 0, "Se permite un ID de administrador no válido, lo cual no es correcto.");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Proyecto_AgregarMiembrosVacios_DeberiaEstarVacio()
        {
            var proyecto = new Proyecto();
            
            proyecto.Miembros = Array.Empty<int>();
            
            Assert.AreEqual(0, proyecto.Miembros.Length, "El arreglo de miembros debería estar vacío.");
        }

        [TestMethod]
        public void Proyecto_AsignarMultiplesMiembros_DeberiaContenerTodosLosElementos()
        {
            var proyecto = new Proyecto();
            var miembrosEsperados = new int[] { 5, 10, 15, 20 };
            
            proyecto.Miembros = miembrosEsperados;
            
            CollectionAssert.AreEqual(miembrosEsperados, proyecto.Miembros, "El proyecto no contiene los miembros esperados después de asignarlos.");
        }
        
        [TestMethod]
        public void PruebaAgregarTarea()
        {
            // Crear una tarea para agregar
            Tarea t = new Tarea();
            t.nombre = "Tarea del proyecto";
            
            // Agregar la tarea al proyecto
            p.AgregarTarea(t);
            
            // Verificar que la tarea esté en la lista de tareas del proyecto
            bool contieneTarea = p.Tareas.Contains(t);
            Assert.IsTrue(contieneTarea, "La tarea no se agregó correctamente al proyecto");
        }
}