using Microsoft.EntityFrameworkCore;
using ProcessosApi.Models;

namespace ProcessosApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Responsavel> Responsaveis => Set<Responsavel>();
    public DbSet<ProcessoAereo> Processos => Set<ProcessoAereo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProcessoAereo>()
            .HasOne(p => p.Empresa)
            .WithMany(e => e.Processos)
            .HasForeignKey(p => p.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProcessoAereo>()
            .HasOne(p => p.Responsavel)
            .WithMany(r => r.Processos)
            .HasForeignKey(p => p.ResponsavelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProcessoAereo>()
            .HasIndex(p => p.NumeroProcesso)
            .IsUnique();
    }
}
