using Microsoft.EntityFrameworkCore;
namespace Repositorio;
using Dominio;

public class SqlContext : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
}