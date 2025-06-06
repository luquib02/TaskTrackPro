using Microsoft.EntityFrameworkCore;
using Dominio;

namespace Repositorio
{
    public class SqlContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Recurso> Recursos { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<Roles> Roles { get; set; }

        public SqlContext(DbContextOptions<SqlContext> options) : base(options)
        {
            // Comentar durante migraciones
            // this.Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Contrasena).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Admin).IsRequired();
                entity.Property(u => u.FechaNacimiento).IsRequired();
                
                // Configurar la propiedad de navegación para Notificaciones
                entity.HasMany(u => u.Notificaciones)
                    .WithOne(n => n.Usuario)
                    .HasForeignKey(n => n.idUsuario)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Proyecto
            modelBuilder.Entity<Proyecto>(entity =>
            {
                entity.HasKey(p => p.IdProyecto);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Descripcion).IsRequired().HasMaxLength(400);
                entity.Property(p => p.FechaInicio).IsRequired();
                entity.Property(p => p.FechaFin).IsRequired();
                entity.Property(p => p.Holgura).IsRequired();
                
                // Relación uno-a-uno con Roles
                entity.HasOne(p => p.Roles)
                      .WithOne(r => r.Proyecto)
                      .HasForeignKey<Roles>("ProyectoId")
                      .IsRequired();
                
                // Relación uno-a-muchos con Tareas
                entity.HasMany(p => p.Tareas)
                      .WithOne(t => t.Proyecto)
                      .HasForeignKey(t => t.ProyectoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de Roles
            modelBuilder.Entity<Roles>(entity =>
            {
                entity.HasKey(r => r.Id);
                
                // Configurar la clave foránea shadow para Proyecto
                entity.Property<int>("ProyectoId");
                
                // Configurar la clave foránea shadow para Manager
                entity.Property<int>("ManagerId");
    
                // Relación con Manager
                entity.HasOne(r => r.ManagerNavegacion)
                    .WithMany()
                    .HasForeignKey("ManagerId")
                    .OnDelete(DeleteBehavior.Restrict);
    
                // Relación muchos-a-muchos con Miembros
                entity.HasMany(r => r.MiembrosNavegacion)
                    .WithMany()
                    .UsingEntity("RolesMiembros");
            });

            // Configuración de Tarea
            modelBuilder.Entity<Tarea>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Descripcion).IsRequired().HasMaxLength(1000);
                entity.Property(t => t.Duracion).IsRequired();
                entity.Property(t => t.FechaInicioEstimada).IsRequired();
                entity.Property(t => t.ProyectoId).IsRequired();
                
                // Configurar el enum Estado como string
                entity.Property(t => t.Estado)
                      .HasConversion<string>()
                      .IsRequired();
    
                // Relación con Proyecto ya configurada desde Proyecto
    
                // Relación muchos-a-muchos con Recursos
                entity.HasMany(t => t.RecursosAsignadosNavegacion)
                    .WithMany()
                    .UsingEntity("TareaRecursos");
    
                // Relación muchos-a-muchos con Dependencias (auto-referencial)
                // Usamos solo DependenciasNavegacion que es la propiedad de navegación de EF
                entity.HasMany(t => t.DependenciasNavegacion)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "TareaDependencias",
                        j => j.HasOne<Tarea>().WithMany().HasForeignKey("DependenciaId").OnDelete(DeleteBehavior.Restrict),
                        j => j.HasOne<Tarea>().WithMany().HasForeignKey("TareaId").OnDelete(DeleteBehavior.Restrict),
                        j =>
                        {
                            j.HasKey("TareaId", "DependenciaId");
                            j.Property<int>("TipoDependencia");
                        });
                
                // Ignorar la propiedad Dependencias ya que es de solo lectura y manejada por lógica de negocio
                entity.Ignore(t => t.Dependencias);
            });

            // Configuración de Recurso
            modelBuilder.Entity<Recurso>(entity =>
            {
                entity.HasKey(r => r.IdRecurso);
                entity.Property(r => r.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Descripcion).HasMaxLength(1000);
                entity.Property(r => r.Cantidad).IsRequired();
                entity.Property(r => r.FechaVencimiento).IsRequired();
                
                // Configurar el enum Tipo como string
                entity.Property(r => r.Tipo)
                      .HasConversion<string>()
                      .IsRequired();
            });

            // Configuración de Notificacion
            modelBuilder.Entity<Notificacion>(entity =>
            {
                entity.HasKey(n => n.idNotificacion);
                entity.Property(n => n.Mensaje).IsRequired().HasMaxLength(1000);
                entity.Property(n => n.Estado).IsRequired();
                entity.Property(n => n.Fecha).IsRequired();
                entity.Property(n => n.idUsuario).IsRequired();
                
                // La relación con Usuario ya está configurada desde Usuario
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}