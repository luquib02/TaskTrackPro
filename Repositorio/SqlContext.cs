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
        public DbSet<AsignacionRecurso> AsignacionesRecursos { get; set; }

        public SqlContext(DbContextOptions<SqlContext> options) : base(options)
        {
            // if (!Database.IsInMemory())
            // {
            //     Database.Migrate();
            // }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Apellido).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Contrasena).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Admin).IsRequired();
                entity.Property(u => u.FechaNacimiento).IsRequired();
            });
            
            
            modelBuilder.Entity<Notificacion>(entity =>
            {
                entity.HasKey(n => n.idNotificacion);
                entity.Property(n => n.Mensaje).IsRequired().HasMaxLength(1000);
                entity.Property(n => n.Estado).IsRequired();
                entity.Property(n => n.Fecha).IsRequired();
                entity.Property(n => n.idUsuario).IsRequired();
                
                entity.HasOne(n => n.Usuario)
                    .WithMany(u => u.Notificaciones)
                    .HasForeignKey(n => n.idUsuario)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<Proyecto>(entity =>
            {
                entity.HasKey(p => p.IdProyecto);
                entity.Property(p => p.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Descripcion).IsRequired().HasMaxLength(400);
                entity.Property(p => p.FechaInicio).IsRequired();
                entity.Property(p => p.FechaFin).IsRequired();
                entity.Property(p => p.Holgura).IsRequired();
                
                entity.HasOne(p => p.Roles)
                    .WithOne(r => r.Proyecto)
                    .HasForeignKey<Roles>("ProyectoId")
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasMany(p => p.Tareas)
                    .WithOne(t => t.Proyecto)
                    .HasForeignKey(t => t.ProyectoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        
            
            modelBuilder.Entity<Roles>(entity =>
            {
                entity.HasKey(r => r.Id);
                
                entity.HasOne(r => r.Manager)
                    .WithMany() 
                    .HasForeignKey("ManagerId") 
                    .OnDelete(DeleteBehavior.Restrict) 
                    .IsRequired(true);
                
                entity.HasOne(r => r.Lider)
                    .WithMany() 
                    .HasForeignKey("LiderId") 
                    .OnDelete(DeleteBehavior.Restrict) 
                    .IsRequired(false);
                
                entity.HasMany(r => r.MiembrosNavegacion)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "RolesMiembros",
                        j => j.HasOne<Usuario>()
                            .WithMany()
                            .HasForeignKey("UsuarioId") 
                            .OnDelete(DeleteBehavior.Restrict),
                        j => j.HasOne<Roles>()
                            .WithMany()
                            .HasForeignKey("RolesId")
                            .OnDelete(DeleteBehavior.Cascade),
                        j => {
                            j.HasKey("UsuarioId", "RolesId");
                            
                            j.HasIndex("UsuarioId");
                            j.HasIndex("RolesId");
                        });
                entity.Ignore(r => r.Miembros);
            });
            
            modelBuilder.Entity<Tarea>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Descripcion).IsRequired().HasMaxLength(1000);
                entity.Property(t => t.Duracion).IsRequired();
                entity.Property(t => t.FechaInicioEstimada).IsRequired();
                entity.Property(t => t.ProyectoId).IsRequired();
                
                entity.Property(t => t.Estado)
                      .HasConversion<string>()
                      .IsRequired();
        
                entity.HasMany(t => t.RecursosAsignadosNavegacion)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "TareaRecursos",
                        j => j.HasOne<Recurso>()
                              .WithMany()
                              .HasForeignKey("RecursosAsignadosNavegacionIdRecurso")
                              .OnDelete(DeleteBehavior.Cascade),
                        j => j.HasOne<Tarea>()
                              .WithMany()
                              .HasForeignKey("TareaId")
                              .OnDelete(DeleteBehavior.Cascade),
                        j => j.HasKey("RecursosAsignadosNavegacionIdRecurso", "TareaId"));
                
                entity.HasMany(t => t.DependenciasNavegacion)
                    .WithMany()
                    .UsingEntity<Dictionary<string, object>>(
                        "TareaDependencias",
                        j => j.HasOne<Tarea>()
                              .WithMany()
                              .HasForeignKey("DependenciaId")
                              .OnDelete(DeleteBehavior.Restrict),
                        j => j.HasOne<Tarea>()
                              .WithMany()
                              .HasForeignKey("TareaId")
                              .OnDelete(DeleteBehavior.Restrict),
                        j =>
                        {
                            j.HasKey("TareaId", "DependenciaId");
                            j.Property<int>("TipoDependencia");
                        });
                

                entity.Ignore(t => t.Dependencias);
            });
            
            modelBuilder.Entity<Recurso>(entity =>
            {
                entity.HasKey(r => r.IdRecurso);
                entity.Property(r => r.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Descripcion).HasMaxLength(1000);
                entity.Property(r => r.Cantidad).IsRequired();
                entity.Property(r => r.FechaDisponibleDesde);
                entity.Property(r => r.FechaDisponibleHasta);
    
                entity.Property(r => r.Tipo)
                    .HasConversion<string>()
                    .IsRequired();
            });
            
            // Agregar antes del base.OnModelCreating(modelBuilder);
            // En el método OnModelCreating, modifica la configuración de AsignacionRecurso:
            modelBuilder.Entity<AsignacionRecurso>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.CantidadAsignada).IsRequired();
                entity.Property(a => a.FechaInicio).IsRequired();
                entity.Property(a => a.FechaFin).IsRequired();

                entity.HasOne(a => a.Recurso)
                    .WithMany()
                    .HasForeignKey(a => a.RecursoId)
                    .OnDelete(DeleteBehavior.Restrict); // Sin cambios

                entity.HasOne(a => a.Tarea)
                    .WithMany()
                    .HasForeignKey(a => a.TareaId)
                    .OnDelete(DeleteBehavior.NoAction); // ⚠️ CAMBIO AQUÍ

                entity.HasOne(a => a.Proyecto)
                    .WithMany()
                    .HasForeignKey(a => a.ProyectoId)
                    .OnDelete(DeleteBehavior.Cascade); // Mantener cascade solo con Proyecto

                entity.HasIndex(a => new { a.RecursoId, a.FechaInicio, a.FechaFin });
            });
        
            base.OnModelCreating(modelBuilder);
        }
    }
}