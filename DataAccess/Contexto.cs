using Microsoft.EntityFrameworkCore;
using Dominio;

namespace DataAccess;

public class Contexto : DbContext
{
    /// <summary>
    /// Define o conjunto de entidades Cliente.
    /// </summary>
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }

    /// <summary>
    /// Define o conjunto de entidades Cliente.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=CARLOS\\SQLEXPRESS;Database=AppLojaVirtual;TrustServerCertificate=True;Trusted_Connection=True;");
    }

     /// <summary>
    /// Define o conjunto de entidades Cliente.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new PedidoConfiguration());
    }
}