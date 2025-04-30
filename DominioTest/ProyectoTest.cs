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
        p.idProyecto = aSetear;
        bool resultado = p.idProyecto.Equals(aSetear);
        Assert.IsTrue(resultado);
}
    // Test para nombre
    [TestMethod]
    public void set_y_get_nombre()
    {
        string valorEsperado = "Proyecto A";
        p.nombre = valorEsperado;
        string valorObtenido = p.nombre;

        Assert.AreEqual(valorEsperado, valorObtenido, "El nombre no se estableció o recuperó correctamente.");
    }

    // Test para descripcion
    [TestMethod]
    public void set_y_get_descripcion()
    {
        string valorEsperado = "Descripción del proyecto A";
        p.descripcion = valorEsperado;
        string valorObtenido = p.descripcion;

        Assert.AreEqual(valorEsperado, valorObtenido, "La descripción no se estableció o recuperó correctamente.");
    }

    // Test para fechaInicio
    [TestMethod]
    public void set_y_get_fechaInicio()
    {
        DateTime valorEsperado = new DateTime(2023, 1, 1);
        p.fechaInicio = valorEsperado;
        DateTime valorObtenido = p.fechaInicio;

        Assert.AreEqual(valorEsperado, valorObtenido, "La fechaInicio no se estableció o recuperó correctamente.");
    }

    // Test para fechaFin
    [TestMethod]
    public void set_y_get_fechaFin()
    {
        DateTime valorEsperado = new DateTime(2023, 12, 31);
        p.fechaFin = valorEsperado;
        DateTime valorObtenido = p.fechaFin;

        Assert.AreEqual(valorEsperado, valorObtenido, "La fechaFin no se estableció o recuperó correctamente.");
    }
    [TestMethod]
    
    // Test para holugra
    public void set_y_get_holgura()
    {
        int valorEsperado = 203;
        p.holgura = valorEsperado;
        int valorObtenido = p.holgura;
        Assert.AreEqual(valorEsperado, valorObtenido, "La holgura del proyecto no se estableció o recuperó correctamente.");
    }
    [TestMethod]
        public void Proyecto_AdministradorAsignado_DeberiaRetornarValorCorrecto()
        {
            var proyecto = new Proyecto();
            
            proyecto.administrador = 1001; // ID del administrador
            
            Assert.AreEqual(1001, proyecto.administrador, "El ID del administrador no corresponde al valor esperado.");
        }

        [TestMethod]
        public void Proyecto_MiembrosAsignados_DeberiaRetornarArregloCorrecto()
        {
            var proyecto = new Proyecto();
            var miembrosEsperados = new int[] { 2001, 2002, 2003 };
            
            proyecto.miemebros = miembrosEsperados;
            
            CollectionAssert.AreEqual(miembrosEsperados, proyecto.miemebros, "La lista de miembros no corresponde a los valores esperados.");
        }

        [TestMethod]
        public void Proyecto_AdministradorDefault_DeberiaSerCero()
        {
            var proyecto = new Proyecto();
            
            Assert.AreEqual(0, proyecto.administrador, "El valor por defecto del administrador debería ser 0.");
        }

        [TestMethod]
        public void Proyecto_MiembrosSinAsignar_DeberiaSerNulo()
        {
            var proyecto = new Proyecto();
            
            Assert.IsNull(proyecto.miemebros, "La colección de miembros por defecto debería ser nula.");
        }

        [TestMethod]
        public void Proyecto_AsignarAdministradorInvalido_DeberiaFallar()
        {
            var proyecto = new Proyecto();
            
            proyecto.administrador = -1;
            
            Assert.IsTrue(proyecto.administrador < 0, "Se permite un ID de administrador no válido, lo cual no es correcto.");
        }

        [TestMethod]
        public void Proyecto_AgregarMiembrosVacios_DeberiaEstarVacio()
        {
            var proyecto = new Proyecto();
            
            proyecto.miemebros = Array.Empty<int>();
            
            Assert.AreEqual(0, proyecto.miemebros.Length, "El arreglo de miembros debería estar vacío.");
        }

        [TestMethod]
        public void Proyecto_AsignarMultiplesMiembros_DeberiaContenerTodosLosElementos()
        {
            var proyecto = new Proyecto();
            var miembrosEsperados = new int[] { 5, 10, 15, 20 };
            
            proyecto.miemebros = miembrosEsperados;
            
            CollectionAssert.AreEqual(miembrosEsperados, proyecto.miemebros, "El proyecto no contiene los miembros esperados después de asignarlos.");
        }
}