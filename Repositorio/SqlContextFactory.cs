using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Repositorio
{
    public class SqlContextFactory : IDesignTimeDbContextFactory<SqlContext>
    {
        public SqlContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SqlContext>();
            
            // Usar la misma cadena de conexión que tienes en appsettings.json
            var connectionString = "Server=localhost;Database=Blazor2;User Id=sa;Password=Passw1rd;TrustServerCertificate=true;";
            
            optionsBuilder.UseSqlServer(connectionString);
            
            return new SqlContext(optionsBuilder.Options);
        }

    }
}