using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repositorio.Test
{
    [TestClass]
    public class ProyectoMemoriaTest
    {
        private ProyectoMemoria _repositorio;
        private Proyecto _proyectoTest;
        private static Usuario unUsuario = new Usuario();
        private static Usuario unUsuario2 = new Usuario();
        private static Usuario unUsuario3 = new Usuario();
        private static Usuario unUsuario4 = new Usuario();
        private static Usuario unUsuario5 = new Usuario();
        private List<Usuario> usuarios;
        [TestInitialize]
        
        private static void InicializarUsuarios()
        {
            unUsuario.AgregarId(1);
            unUsuario.AgregarNombre("Juan");
            unUsuario.AgregarApellido("Perez");
            unUsuario.AgregarEmail("juan@example.com");
            unUsuario.AgregarFechaNacimiento(new DateTime(1990, 1, 1));
            unUsuario.AgregarContrasena("Password1@");

            unUsuario2.AgregarId(2);
            unUsuario2.AgregarNombre("Maria");
            unUsuario2.AgregarApellido("Lopez");
            unUsuario2.AgregarEmail("maria@example.com");
            unUsuario2.AgregarFechaNacimiento(new DateTime(1992, 5, 10));
            unUsuario2.AgregarContrasena("Password2@");

            unUsuario3.AgregarId(3);
            unUsuario3.AgregarNombre("Jose");
            unUsuario3.AgregarApellido("Perez");
            unUsuario3.AgregarEmail("jose@example.com");
            unUsuario3.AgregarFechaNacimiento(new DateTime(1994, 10, 15));
            unUsuario3.AgregarContrasena("Password3@");

            unUsuario4.AgregarId(4);
            unUsuario4.AgregarNombre("Juan");
            unUsuario4.AgregarApellido("Lopez");
            unUsuario4.AgregarEmail("juan@example.com");
            unUsuario4.AgregarFechaNacimiento(new DateTime(1996, 15, 20));
            unUsuario4.AgregarContrasena("Password4@");

            unUsuario5.AgregarId(5);
            unUsuario5.AgregarNombre("Jose");
            unUsuario5.AgregarApellido("Lopez");
            unUsuario5.AgregarEmail("jose@example.com");
            unUsuario5.AgregarFechaNacimiento(new DateTime(1998, 20, 25));
            unUsuario5.AgregarContrasena("Password5@");
        }

        public void Inicializar()
        {
            usuarios = new List<Usuario> { unUsuario, unUsuario2, unUsuario3, unUsuario4, unUsuario5 };
            _repositorio = new ProyectoMemoria();
            _proyectoTest = new Proyecto();
            _proyectoTest.ModificarNombre("Proyecto Test");
            _proyectoTest.ModificarDescripcion("Descripción del proyecto de prueba");
            _proyectoTest.ModificarFechaInicio(DateTime.Now);
            _proyectoTest.ModificarFechaFin(DateTime.Now.AddDays(30));
            _proyectoTest.Roles.EstablecerProjectManager(unUsuario);
            _proyectoTest.Roles.AgregarMiembro(usuarios);
        }

        [TestMethod]
        public void Agregar_CreaNuevoProyecto_RetornaProyectoConId()
        {
            // Act
            var resultado = _repositorio.Agregar(_proyectoTest);

            // Assert
            Assert.AreEqual(1, resultado.IdProyecto);
            Assert.AreEqual("Proyecto Test", resultado.Nombre);
            Assert.AreEqual("Descripción del proyecto de prueba", resultado.Descripcion);
        }

        [TestMethod]
        public void Agregar_DosProyectos_AsignaIdsConsecutivos()
        {
            // Arrange
            var proyecto1 = new Proyecto();
            proyecto1.ModificarNombre("Proyecto 1");
            proyecto1.ModificarDescripcion("Descripción 1");
            proyecto1.ModificarFechaInicio(DateTime.Now);
            proyecto1.ModificarFechaFin(DateTime.Now.AddDays(15));
            proyecto1.Roles.EstablecerProjectManager(unUsuario);
            proyecto1.Roles.AgregarMiembro(usuarios);

            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(30));
            proyecto2.Roles.EstablecerProjectManager(unUsuario);
            proyecto2.Roles.AgregarMiembro(usuarios);

            // Act
            var resultado1 = _repositorio.Agregar(proyecto1);
            var resultado2 = _repositorio.Agregar(proyecto2);

            // Assert
            Assert.AreEqual(1, resultado1.IdProyecto);
            Assert.AreEqual(2, resultado2.IdProyecto);
        }

        [TestMethod]
        public void ObtenerPorId_ProyectoExiste_RetornaProyecto()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest);

            // Act
            var resultado = _repositorio.ObtenerPorId(1);

            // Assert
            Assert.IsNotNull(resultado);
            Assert.AreEqual(1, resultado.IdProyecto);
            Assert.AreEqual("Proyecto Test", resultado.Nombre);
        }

        [TestMethod]
        public void ObtenerPorId_ProyectoNoExiste_RetornaNull()
        {
            // Act
            var resultado = _repositorio.ObtenerPorId(999);

            // Assert
            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void ObtenerTodos_VacioInicial_RetornaListaVacia()
        {
            // Act
            var resultado = _repositorio.ObtenerTodos();

            // Assert
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void ObtenerTodos_ConProyectos_RetornaListaCompleta()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest);
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(45));
            proyecto2.Roles.EstablecerProjectManager(unUsuario);
            proyecto2.Roles.AgregarMiembro(usuarios);
            _repositorio.Agregar(proyecto2);

            // Act
            var resultado = _repositorio.ObtenerTodos();

            // Assert
            Assert.AreEqual(2, resultado.Count);
        }

        [TestMethod]
        public void ObtenerPorAdministrador_ExistenProyectos_RetornaProyectosDelAdmin()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest); // Admin 1
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(45));
            proyecto2.Roles.EstablecerProjectManager(unUsuario);
            proyecto2.Roles.AgregarMiembro(usuarios);;
            _repositorio.Agregar(proyecto2); // Admin 2

            var proyecto3 = new Proyecto();
            proyecto3.ModificarNombre("Proyecto 3");
            proyecto3.ModificarDescripcion("Descripción 3");
            proyecto3.ModificarFechaInicio(DateTime.Now);
            proyecto3.ModificarFechaFin(DateTime.Now.AddDays(60));
            proyecto3.Roles.EstablecerProjectManager(unUsuario);
            proyecto3.Roles.AgregarMiembro(usuarios);
            _repositorio.Agregar(proyecto3); // Admin 1

            // Act
            var resultadoAdmin1 = _repositorio.ObtenerPorAdministrador(1);
            var resultadoAdmin2 = _repositorio.ObtenerPorAdministrador(2);

            // Assert
            Assert.AreEqual(2, resultadoAdmin1.Count);
            Assert.AreEqual(1, resultadoAdmin2.Count);
        }

        [TestMethod]
        public void ObtenerPorMiembro_ExistenProyectos_RetornaProyectosDelMiembro()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest); // Miembros 1, 2, 3
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(45));
            proyecto2.Roles.EstablecerProjectManager(unUsuario);
            proyecto2.Roles.AgregarMiembro(usuarios);
            _repositorio.Agregar(proyecto2); // Miembros 2, 4

            // Act
            var resultadoMiembro2 = _repositorio.ObtenerPorMiembro(2);
            var resultadoMiembro4 = _repositorio.ObtenerPorMiembro(4);
            var resultadoMiembro5 = _repositorio.ObtenerPorMiembro(5);

            // Assert
            Assert.AreEqual(2, resultadoMiembro2.Count);
            Assert.AreEqual(1, resultadoMiembro4.Count);
            Assert.AreEqual(0, resultadoMiembro5.Count);
        }

        [TestMethod]
        public void Actualizar_ProyectoExistente_ActualizaCorrectamente()
        {
            // Arrange
            var proyectoOriginal = _repositorio.Agregar(_proyectoTest);
            
            proyectoOriginal.ModificarNombre("Proyecto Actualizado");
            proyectoOriginal.ModificarDescripcion("Descripción actualizada");

            // Act
            var resultado = _repositorio.Actualizar(proyectoOriginal);

            // Assert
            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(1);
            Assert.AreEqual("Proyecto Actualizado", proyectoActualizado.Nombre);
            Assert.AreEqual("Descripción actualizada", proyectoActualizado.Descripcion);
        }

        [TestMethod]
        public void Actualizar_ProyectoNoExiste_RetornaFalse()
        {
            // Arrange
            _proyectoTest.IdProyecto = 999;

            // Act
            var resultado = _repositorio.Actualizar(_proyectoTest);

            // Assert
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void Eliminar_ProyectoExiste_EliminaCorrectamente()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest);

            // Act
            var resultado = _repositorio.Eliminar(1);

            // Assert
            Assert.IsTrue(resultado);
            Assert.IsNull(_repositorio.ObtenerPorId(1));
            Assert.AreEqual(0, _repositorio.ObtenerTodos().Count);
        }

        [TestMethod]
        public void Eliminar_ProyectoNoExiste_RetornaFalse()
        {
            // Act
            var resultado = _repositorio.Eliminar(999);

            // Assert
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void AgregarTareaAProyecto_ProyectoExiste_AgregaTareaCorrectamente()
        {
            // Arrange
            var proyectoAgregado = _repositorio.Agregar(_proyectoTest);
            var tarea = new Tarea { Titulo = "Tarea 1", Descripcion = "Descripción tarea 1", Duracion = 5 };

            // Act
            var resultado = _repositorio.AgregarTareaAProyecto(proyectoAgregado.IdProyecto, tarea);

            // Assert
            Assert.IsTrue(resultado);
            var proyectoActualizado = _repositorio.ObtenerPorId(proyectoAgregado.IdProyecto);
            Assert.AreEqual(1, proyectoActualizado.Tareas.Count);
            Assert.AreEqual("Tarea 1", proyectoActualizado.Tareas[0].Titulo);
        }

        [TestMethod]
        public void AgregarTareaAProyecto_ProyectoNoExiste_RetornaFalse()
        {
            // Arrange
            var tarea = new Tarea { Titulo = "Tarea 1", Descripcion = "Descripción tarea 1", Duracion = 5 };

            // Act
            var resultado = _repositorio.AgregarTareaAProyecto(999, tarea);

            // Assert
            Assert.IsFalse(resultado);
        }
    }
}