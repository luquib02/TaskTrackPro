 
using Dominio;

namespace DominioTest;

[TestClass]

public class UsuarioTest
{
    
    [TestMethod]
    public void Nombre_Usuario_Igual_Ana()
    {
        Usuario uPrueba = new (1, false, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Ana", uPrueba.Nombre);
    } 
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Nombre_Vacio()
    {
        Usuario uPrueba = new (1,false, "", "Pérez", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
    }
    
    [TestMethod]
    public void Apellido_Usuario_Igual_Silva()
    {
        Usuario uPrueba = new (1,false, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("Silva", uPrueba.Apellido);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Apellido_Vacio()
    {
        Usuario uPrueba = new (1,false, "Juan", "", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
    }
    
    [TestMethod]
    public void Email_Usuario_Valido()
    {
        Usuario uPrueba = new (1, false, "Ana", "Silva", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("juan@example.com", uPrueba.Email);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Email_Vacio()
    {
        Usuario uPrueba = new (1, false,"Juan", "Silva", "", new DateTime(2000, 1, 1), "ZXryt345@");
    }
    
    [TestMethod]
    public void Usuario_FechaNacimiento_Valida()
    {
        Usuario u = new Usuario(1, false,"Ana", "Silva", "ana@example.com", new DateTime(2000, 2, 11), "ZXryt345@");
        Assert.AreEqual(new DateTime(2000, 2, 11), u.FechaNacimiento);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_FechaNacimiento_Futura_LanzaExcepcion()
    {
        DateTime fechaFutura = DateTime.Today.AddDays(1);
        Usuario u = new Usuario(1,false, "Ana", "Silva", "ana@example.com", fechaFutura, "ZXryt345@");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Usuario_FechaNacimiento_DiaInvalido()
    {
        Usuario uPrueba = new(1, false,"Ana", "Silva", "ana@example.com", new DateTime(2000, 2, 43), "ZXryt345@");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Usuario_FechaNacimiento_MesInvalido()
    {
        Usuario uPrueba = new(1, false,"Ana", "Silva", "ana@example.com", new DateTime(2000, 22, 1), "ZXryt345@");
    }
    
    [TestMethod]
    public void Usuario_Contrasena_Valida()
    {
        Usuario u = new(1,false, "Juan", "Silva", "juan@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.AreEqual("ZXryt345@", u.Contrasena);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_LongitudInvalida()
    {
        Usuario uPrueba = new(1,false,"Juan", "Silva", "juan@example.com", new DateTime(2000, 1, 1), "Zx1@");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_Sin_Caracter_Especial()
    {
        Usuario uPrueba = new(1, false,"Juan", "Silva", "juan@example.com", new DateTime(2000, 2, 21), "ZAsds1234");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_Sin_Minuscula()
    {
        Usuario uPrueba = new(1,false, "Juan", "Silva", "juan@example.com", new DateTime(2000, 2, 21), "ZXFSSEGF123@");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_Sin_Mayuscula()
    {
        Usuario uPrueba = new(1, false,"Juan", "Silva", "juan@example.com", new DateTime(2000, 2, 21), "zxsrferf123@");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_Sin_Numero()
    {
        Usuario uPrueba = new(1, false,"Juan", "Silva", "juan@example.com", new DateTime(2000, 2, 21), "SDWWsdsda@");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Contrasena_Caracteres_No_Permitidos()
    {
        Usuario uPrueba = new(1,false, "Juan", "Silva", "juan@example.com", new DateTime(2000, 2, 21), "éíáA¨¨{úÁÉÍ133]");
    }
    [TestMethod]
    public void Usuario_EsAdmin_Verdadero()
    {
        Usuario uPrueba = new Usuario(1, true, "Ana", "Silva", "ana@example.com", new DateTime(2000, 1, 1), "ZXryt345@");
        Assert.IsTrue(uPrueba.Admin);
    }

    [TestMethod]
    public void Usuario_EsAdmin_Falso()
    {
        Usuario uPrueba = new Usuario(2, false, "Juan", "Gomez", "juan@example.com", new DateTime(1995, 5, 10), "ZXryt345@");
        Assert.IsFalse(uPrueba.Admin);
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Email_SinArroba_LanzaExcepcion()
    {
        Usuario uPrueba = new(1, false, "Ana", "Silva", "correoexample.com", new DateTime(2000, 1, 1), "ZXryt345q");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Email_SinPunto_LanzaExcepcion()
    {
        Usuario uPrueba = new (2, false, "Juan", "Pérez", "correo@examplecom", new DateTime(2000, 1, 1), "ZXryt345@");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Usuario_Email_FormatoInvalido_LanzaExcepcion()
    {
        Usuario uPrueba = new (3, false, "Laura", "Gómez", "correo@.com", new DateTime(2000, 1, 1), "ZXryt345@");
    }
}
