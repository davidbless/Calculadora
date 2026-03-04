using Microsoft.EntityFrameworkCore;
using Calculadora.Models;

namespace Calculadora.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cotacao> Cotacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Valor tem 8 casas decimais no banco de dados
        modelBuilder.Entity<Cotacao>()
            .Property(c => c.Valor)
            .HasPrecision(18, 8);
    }
}