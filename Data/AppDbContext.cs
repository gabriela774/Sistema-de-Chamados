// Data/AppDbContext.cs

using Microsoft.EntityFrameworkCore;
using SistemaChamados.Models;

namespace SistemaChamados.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Chamado> Chamados { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Diz ao EF qual é o nome exato da tabela no banco
        modelBuilder.Entity<Chamado>().ToTable("Chamados");
    }
}