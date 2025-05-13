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
        private Usuario _adminUsuario;
        private Usuario _miembroUsuario;

        [TestInitialize]
        public void Inicializar()
        {
            _repositorio = new ProyectoMemoria();
            
            // Crear usuarios de prueba
            _adminUsuario = new Usuario(1, true, "Admin", "Test", "admin@test.com", 
                new DateTime(1990, 1, 1), "Admin123@");
            
            _miembroUsuario = new Usuario(2, false, "Miembro", "Test", "miembro@test.com", 
                new DateTime(1990, 1, 1), "Miembro123@");
            
            // Crear proyecto de prueba
            _proyectoTest = new Proyecto();
            _proyectoTest.ModificarNombre("Proyecto Test");
            _proyectoTest.ModificarDescripcion("Descripción del proyecto de prueba");
            _proyectoTest.ModificarFechaInicio(DateTime.Now);
            _proyectoTest.ModificarFechaFin(DateTime.Now.AddDays(30));
            
            // Crear roles y asignar al proyecto
            var roles = new Roles(_adminUsuario);
            roles.AgregarMiembro(new List<Usuario> { _miembroUsuario });
            _proyectoTest.Roles = roles;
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
            proyecto1.Roles = new Roles(_adminUsuario);

            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(30));
            proyecto2.Roles = new Roles(_miembroUsuario);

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
            proyecto2.Roles = new Roles(_miembroUsuario);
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
            _repositorio.Agregar(_proyectoTest); // Admin: _adminUsuario
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(45));
            proyecto2.Roles = new Roles(_miembroUsuario); // Admin: _miembroUsuario
            _repositorio.Agregar(proyecto2);

            var proyecto3 = new Proyecto();
            proyecto3.ModificarNombre("Proyecto 3");
            proyecto3.ModificarDescripcion("Descripción 3");
            proyecto3.ModificarFechaInicio(DateTime.Now);
            proyecto3.ModificarFechaFin(DateTime.Now.AddDays(60));
            proyecto3.Roles = new Roles(_adminUsuario); // Admin: _adminUsuario
            _repositorio.Agregar(proyecto3);

            // Act
            var resultadoAdmin1 = _repositorio.ObtenerPorAdministrador(_adminUsuario.Id);
            var resultadoAdmin2 = _repositorio.ObtenerPorAdministrador(_miembroUsuario.Id);

            // Assert
            Assert.AreEqual(2, resultadoAdmin1.Count);
            Assert.AreEqual(1, resultadoAdmin2.Count);
        }

        [TestMethod]
        public void ObtenerPorMiembro_ExistenProyectos_RetornaProyectosDelMiembro()
        {
            // Arrange
            _repositorio.Agregar(_proyectoTest); // Miembros: _adminUsuario, _miembroUsuario
            
            var proyecto2 = new Proyecto();
            proyecto2.ModificarNombre("Proyecto 2");
            proyecto2.ModificarDescripcion("Descripción 2");
            proyecto2.ModificarFechaInicio(DateTime.Now);
            proyecto2.ModificarFechaFin(DateTime.Now.AddDays(45));
            var roles2 = new Roles(_adminUsuario);
            var nuevoMiembro = new Usuario(3, false, "Nuevo", "Miembro", "nuevo@test.com", 
                new DateTime(1990, 1, 1), "Nuevo123@");
            roles2.AgregarMiembro(new List<Usuario> { nuevoMiembro });
            proyecto2.Roles = roles2;
            _repositorio.Agregar(proyecto2); // Miembros: _adminUsuario, nuevoMiembro

            // Act
            var resultadoMiembro2 = _repositorio.ObtenerPorMiembro(_miembroUsuario.Id);
            var resultadoMiembro3 = _repositorio.ObtenerPorMiembro(nuevoMiembro.Id);
            var resultadoMiembro4 = _repositorio.ObtenerPorMiembro(4); // No existe

            // Assert
            Assert.AreEqual(1, resultadoMiembro2.Count);
            Assert.AreEqual(1, resultadoMiembro3.Count);
            Assert.AreEqual(0, resultadoMiembro4.Count);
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