using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data.Sindicato;

/// <summary>
/// Contexto de SOLO LECTURA sobre la base existente <c>Sindicato</c>.
/// Nunca se escribe: SaveChanges lanza excepción.
/// </summary>
public class SindicatoDbContext(DbContextOptions<SindicatoDbContext> options) : DbContext(options)
{
    public DbSet<MaeSoc> MaeSoc => Set<MaeSoc>();
    public DbSet<SocFlia> SocFlia => Set<SocFlia>();
    public DbSet<MaeFlia> MaeFlia => Set<MaeFlia>();
    public DbSet<Soccen> Soccen => Set<Soccen>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaeSoc>().HasNoKey().ToTable("maesoc", "fotos_");
        modelBuilder.Entity<SocFlia>().HasNoKey().ToTable("socflia", "fotos_");
        modelBuilder.Entity<MaeFlia>().HasNoKey().ToTable("maeflia", "fotos_");
        modelBuilder.Entity<Soccen>().HasNoKey().ToTable("soccen", "fotos_");
    }

    public override int SaveChanges() =>
        throw new InvalidOperationException("SindicatoDbContext es de solo lectura.");

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("SindicatoDbContext es de solo lectura.");
}
