// using Dominio;
// using Repositorio;
//
// namespace Logica.Test
// {
//     [TestClass]
//     public class SistemaServicioTest
//     {
//         private SqlContext _contexto;
//         private SistemaServicio _sistemaServicio;
//         
//         // Repositorios
//         private UsuarioMemoria _usuarioRepo;
//         private ProyectoMemoria _proyectoRepo;
//         private RecursoMemoria _recursoRepo;
//         private NotificacionMemoria _notificacionRepo;
//         
//         // Servicios
//         private UsuarioServicio _usuarioServicio;
//         private ProyectoServicio _proyectoServicio;
//         private RecursoServicio _recursoServicio;
//         private TareaServicio _tareaServicio;
//         private NotificacionServicio _notificacionServicio;
//         
//         private Usuario _admin;
//         private Usuario _usuario1;
//         private Usuario _usuario2;
//         
//         [TestInitialize]
//         public void Setup()
//         {
//             // ====================================
//             // INICIALIZAR REPOSITORIOS
//             // ====================================
//             _usuarioRepo = new UsuarioMemoria(_contexto); // modo test para no crear admin por defecto
//             _proyectoRepo = new ProyectoMemoria(_contexto);
//             _recursoRepo = new RecursoMemoria(_contexto);
//             _notificacionRepo = new NotificacionMemoria();
//             
//             // ====================================
//             // INICIALIZAR SERVICIOS MANUALMENTE
//             // ====================================
//             _usuarioServicio = new UsuarioServicio(_usuarioRepo, _notificacionRepo);
//             _notificacionServicio = new NotificacionServicio(_notificacionRepo, _usuarioServicio);
//             _proyectoServicio = new ProyectoServicio(_proyectoRepo, _usuarioServicio);
//             _recursoServicio = new RecursoServicio(_recursoRepo, _usuarioServicio, _proyectoRepo);
//             _tareaServicio = new TareaServicio(_proyectoServicio, _notificacionServicio, _usuarioServicio, _proyectoRepo);
//             
//             // ====================================
//             // CREAR SISTEMA SERVICIO CON SERVICIOS INYECTADOS
//             // ====================================
//             _sistemaServicio = new SistemaServicio(
//                 _usuarioServicio,
//                 _proyectoServicio,
//                 _recursoServicio,
//                 _tareaServicio,
//                 _notificacionServicio
//             );
//             
//             // ====================================
//             // CREAR USUARIOS DE PRUEBA
//             // ====================================
//             _admin = new Usuario(1, true, "Admin", "Test", "admin@test.com",
//                 new DateTime(1990, 1, 1), "Admin123@");
//             _usuario1 = new Usuario(2, false, "Usuario1", "Test", "user1@test.com",
//                 new DateTime(1990, 1, 1), "User123@");
//             _usuario2 = new Usuario(3, false, "Usuario2", "Test", "user2@test.com",
//                 new DateTime(1990, 1, 1), "User123@");
//                 
//             _usuarioRepo.Agregar(_admin);
//             _usuarioRepo.Agregar(_usuario1);
//             _usuarioRepo.Agregar(_usuario2);
//         }
//         
//         #region Tests de Sesión
//         
//         [TestMethod]
//         public void Login_ConCredencialesCorrectas_DebeLoguearUsuario()
//         {
//             // Act
//             var usuario = _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Assert
//             Assert.IsNotNull(usuario);
//             Assert.AreEqual("admin@test.com", usuario.Email);
//             Assert.IsNotNull(_sistemaServicio.UsuarioLogueado);
//         }
//         
//         [TestMethod]
//         [ExpectedException(typeof(InvalidOperationException))]
//         public void Login_ConCredencialesIncorrectas_DebeArrojarExcepcion()
//         {
//             // Act
//             _sistemaServicio.Login("admin@test.com", "incorrecta");
//         }
//         
//         [TestMethod]
//         public void Logout_DebeEstablecerUsuarioLogueadoEnNull()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Act
//             _sistemaServicio.Logout();
//             
//             // Assert
//             Assert.IsNull(_sistemaServicio.UsuarioLogueado);
//         }
//         
//         #endregion
//         
//         #region Tests de Gestión de Usuarios
//         
//         [TestMethod]
//         public void CrearUsuario_ConAdminLogueado_DebeCrearUsuario()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Act
//             var nuevoUsuario = _sistemaServicio.CrearUsuario("Test", "User", "test@test.com",
//                 new DateTime(1990, 1, 1), "Test123@");
//             
//             // Assert
//             Assert.IsNotNull(nuevoUsuario);
//             Assert.AreEqual("test@test.com", nuevoUsuario.Email);
//         }
//         
//         [TestMethod]
//         public void ActualizarUsuario_ConAdminLogueado_DebeActualizarUsuario()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Act
//             _sistemaServicio.ActualizarUsuario(_usuario1.Id, "NuevoNombre", "NuevoApellido", "nuevo@test.com");
//             
//             // Assert
//             var usuarioActualizado = _sistemaServicio.ObtenerUsuarioPorId(_usuario1.Id);
//             Assert.AreEqual("NuevoNombre", usuarioActualizado.Nombre);
//             Assert.AreEqual("NuevoApellido", usuarioActualizado.Apellido);
//             Assert.AreEqual("nuevo@test.com", usuarioActualizado.Email);
//         }
//         
//         [TestMethod]
//         public void EliminarUsuario_ConAdminLogueado_DebeEliminarUsuario()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var nuevoUsuario = _sistemaServicio.CrearUsuario("Test", "User", "test@test.com",
//                 new DateTime(1990, 1, 1), "Test123@");
//             
//             // Act
//             _sistemaServicio.EliminarUsuario(nuevoUsuario.Id);
//             
//             // Assert
//             var usuarios = _sistemaServicio.ObtenerTodosLosUsuarios();
//             Assert.IsFalse(usuarios.Any(u => u.Id == nuevoUsuario.Id));
//         }
//         
//         [TestMethod]
//         public void CambiarContrasena_UsuarioCambiandoSuPropiaContrasena_DebeFuncionar()
//         {
//             // Arrange
//             _sistemaServicio.Login("user1@test.com", "User123@");
//             
//             // Act
//             _sistemaServicio.CambiarContrasena(_usuario1.Id, "NewPass123@");
//             
//             // Assert
//             _sistemaServicio.Logout();
//             var usuario = _sistemaServicio.Login("user1@test.com", "NewPass123@");
//             Assert.IsNotNull(usuario);
//         }
//         
//         #endregion
//         
//         #region Tests de Gestión de Proyectos
//         
//         [TestMethod]
//         public void CrearProyecto_ConUsuarioLogueado_DebeCrearProyectoYNotificar()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var miembros = new List<Usuario> { _usuario1, _usuario2 };
//             
//             // Act
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Descripción",
//                 DateTime.Today, DateTime.Today.AddDays(30), miembros);
//             
//             // Assert
//             Assert.IsNotNull(proyecto);
//             Assert.AreEqual("Proyecto Test", proyecto.Nombre);
//             Assert.AreEqual(2, proyecto.Roles.Miembros.Count);
//             
//             // Verificar notificaciones
//             var notificacionesUsuario1 = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
//             var notificacionesUsuario2 = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario2.Id);
//             Assert.IsTrue(notificacionesUsuario1.Count > 0);
//             Assert.IsTrue(notificacionesUsuario2.Count > 0);
//         }
//         
//         [TestMethod]
//         public void ActualizarProyecto_ConCambioDeFecha_DebeNotificar()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Original", "Desc Original",
//                 DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
//             
//             // Act
//             _sistemaServicio.ActualizarProyecto(proyecto.IdProyecto, "Proyecto Actualizado",
//                 "Desc Actualizada", DateTime.Today.AddDays(1), DateTime.Today.AddDays(60));
//             
//             // Assert
//             var proyectoActualizado = _sistemaServicio.ObtenerProyecto(proyecto.IdProyecto);
//             Assert.AreEqual("Proyecto Actualizado", proyectoActualizado.Nombre);
//             
//             // Verificar notificación de cambio de fecha
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
//             Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("fecha de finalización")));
//         }
//         
//         [TestMethod]
//         public void AgregarMiembrosProyecto_DebeNotificarANuevosMiembros()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30));
//             
//             // Act
//             _sistemaServicio.AgregarMiembrosProyecto(proyecto.IdProyecto, new List<Usuario> { _usuario1 });
//             
//             // Assert
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
//             Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("agregado al proyecto")));
//         }
//         
//         #endregion
//         
//         #region Tests de Gestión de Recursos
//         
//         [TestMethod]
//         public void CrearRecurso_ConAdminLogueado_DebeCrearRecurso()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Act
//             var recurso = _sistemaServicio.CrearRecurso("Recurso Test", "Descripción", TipoRecurso.SOFTWARE);
//             
//             // Assert
//             Assert.IsNotNull(recurso);
//             Assert.AreEqual("Recurso Test", recurso.Nombre);
//             Assert.AreEqual(TipoRecurso.SOFTWARE, recurso.Tipo);
//         }
//         
//         [TestMethod]
//         public void ObtenerRecursosPorTipo_DebeRetornarRecursosDelTipo()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             _sistemaServicio.CrearRecurso("Recurso1", "Desc1", TipoRecurso.SOFTWARE);
//             _sistemaServicio.CrearRecurso("Recurso2", "Desc2", TipoRecurso.HUMANO);
//             _sistemaServicio.CrearRecurso("Recurso3", "Desc3", TipoRecurso.SOFTWARE);
//             
//             // Act
//             var recursosSoftware = _sistemaServicio.ObtenerRecursosPorTipo(TipoRecurso.SOFTWARE);
//             
//             // Assert
//             Assert.AreEqual(2, recursosSoftware.Count);
//             Assert.IsTrue(recursosSoftware.All(r => r.Tipo == TipoRecurso.SOFTWARE));
//         }
//         
//         #endregion
//         
//         #region Tests de Gestión de Tareas
//         
//         [TestMethod]
//         public void CrearTarea_ConPermisos_DebeCrearTarea()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30));
//             
//             // Act
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea Test", "Descripción", 5);
//             
//             // Assert
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             Assert.AreEqual(1, tareas.Count);
//             Assert.AreEqual("Tarea Test", tareas[0].Titulo);
//         }
//         
//         [TestMethod]
//         public void ActualizarTarea_TareaCritica_DebeNotificar()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
//             
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
//             
//             // Act
//             tareas[0].Duracion = 10;
//             _sistemaServicio.ActualizarTarea(proyecto.IdProyecto, tareas[0]);
//             
//             // Assert
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
//             Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("tarea crítica")));
//         }
//         
//         #endregion
//         
//         #region Tests de Ruta Crítica
//         
//         [TestMethod]
//         public void CalcularRutaCritica_ConTareasEnSecuencia_DebeRetornarRutaCorrecta()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30));
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
//             
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
//             
//             // Act
//             var rutaCritica = _sistemaServicio.CalcularRutaCritica(proyecto.IdProyecto);
//             
//             // Assert
//             Assert.AreEqual(2, rutaCritica.Count);
//         }
//         
//         [TestMethod]
//         public void CalcularHolguraTarea_TareaNoEnRutaCritica_DebeRetornarHolguraMayorACero()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30));
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea3", "Desc3", 2); // Tarea paralela
//             
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             _sistemaServicio.AgregarDependenciaTarea(proyecto.IdProyecto, tareas[1], tareas[0]);
//             
//             // Act
//             var holgura = _sistemaServicio.CalcularHolguraTarea(proyecto.IdProyecto, tareas[2]);
//             
//             // Assert
//             Assert.IsTrue(holgura > 0);
//         }
//         
//         #endregion
//         
//         #region Tests de Notificaciones
//         
//         [TestMethod]
//         public void CrearNotificacionPersonalizada_DebeCrearNotificacion()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             
//             // Act
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación de prueba");
//             
//             // Assert
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
//             Assert.IsTrue(notificaciones.Any(n => n.Mensaje == "Notificación de prueba"));
//         }
//         
//         [TestMethod]
//         public void NotificarRetrasoTarea_DebeCrearNotificacionCorrectamente()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             
//             // Act
//             _sistemaServicio.NotificarRetrasoTarea(proyecto.IdProyecto, tareas[0], 3);
//             
//             // Assert
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_admin.Id);
//             Assert.IsTrue(notificaciones.Any(n => n.Mensaje.Contains("retraso de 3 días")));
//         }
//         
//         [TestMethod]
//         public void ObtenerCantidadNotificacionesNoLeidas_DebeRetornarCantidadCorrecta()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 3");
//             
//             // Act
//             var cantidad = _sistemaServicio.ObtenerCantidadNotificacionesNoLeidas(_usuario1.Id);
//             
//             // Assert
//             Assert.AreEqual(3, cantidad);
//         }
//         
//         [TestMethod]
//         public void MarcarTodasNotificacionesComoLeidas_DebeMarcarTodasLasNotificaciones()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
//             
//             // Act
//             _sistemaServicio.MarcarTodasNotificacionesComoLeidas(_usuario1.Id);
//             
//             // Assert
//             var noLeidas = _sistemaServicio.ObtenerNotificacionesNoLeidas(_usuario1.Id);
//             Assert.AreEqual(0, noLeidas.Count);
//         }
//         
//         [TestMethod]
//         public void EliminarTodasLasNotificaciones_DebeEliminarTodas()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 1");
//             _sistemaServicio.CrearNotificacionPersonalizada(_usuario1, "Notificación 2");
//             
//             // Act
//             _sistemaServicio.EliminarTodasLasNotificaciones(_usuario1.Id);
//             
//             // Assert
//             var notificaciones = _sistemaServicio.ObtenerNotificacionesUsuario(_usuario1.Id);
//             Assert.AreEqual(0, notificaciones.Count);
//         }
//         
//         #endregion
//         
//         #region Tests de Consultas y Reportes
//         
//         [TestMethod]
//         public void ObtenerEstadisticasProyecto_ConProyectoValido_DebeRetornarEstadisticasCompletas()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30), new List<Usuario> { _usuario1 });
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
//             
//             var tareas = _sistemaServicio.ObtenerTareasProyecto(proyecto.IdProyecto);
//             _sistemaServicio.MarcarTareaCompletada(proyecto.IdProyecto, tareas[0], DateTime.Now);
//             
//             // Act
//             var estadisticas = _sistemaServicio.ObtenerEstadisticasProyecto(proyecto.IdProyecto);
//             
//             // Assert
//             Assert.IsNotNull(estadisticas);
//             Assert.AreEqual(proyecto.IdProyecto, estadisticas.ProyectoId);
//             Assert.AreEqual("Proyecto Test", estadisticas.NombreProyecto);
//             Assert.AreEqual(2, estadisticas.TotalTareas);
//             Assert.AreEqual(1, estadisticas.TareasCompletadas);
//             Assert.AreEqual(1, estadisticas.TareasPendientes);
//             Assert.AreEqual(1, estadisticas.CantidadMiembros);
//         }
//         
//         [TestMethod]
//         public void GenerarReporteProyecto_DebeGenerarReporteCompleto()
//         {
//             // Arrange
//             _sistemaServicio.Login("admin@test.com", "Admin123@");
//             var proyecto = _sistemaServicio.CrearProyecto("Proyecto Test", "Desc",
//                 DateTime.Today, DateTime.Today.AddDays(30));
//                 
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea1", "Desc1", 5);
//             _sistemaServicio.CrearTarea(proyecto.IdProyecto, "Tarea2", "Desc2", 3);
//             
//             // Act
//             var reporte = _sistemaServicio.GenerarReporteProyecto(proyecto.IdProyecto);
//             
//             // Assert
//             Assert.IsNotNull(reporte);
//             Assert.IsNotNull(reporte.Proyecto);
//             Assert.IsNotNull(reporte.Estadisticas);
//             Assert.IsNotNull(reporte.RutaCritica);
//             Assert.IsNotNull(reporte.TareasConHolgura);
//             Assert.AreEqual("Admin Test (admin@test.com)", reporte.GeneradoPor);
//         }
//         
//         #endregion
//     }
// }