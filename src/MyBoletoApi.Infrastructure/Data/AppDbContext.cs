using Microsoft.EntityFrameworkCore;
using MyBoletoApi.Domain.Entities;

namespace MyBoletoApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Banco> Bancos { get; set; } = null!;
    public DbSet<Boleto> Boletos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Banco>()
            .HasIndex(b => b.CodigoBanco)
            .IsUnique();

        modelBuilder.Entity<Boleto>()
            .HasOne(b => b.Banco)
            .WithMany()
            .HasForeignKey(b => b.BancoId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
