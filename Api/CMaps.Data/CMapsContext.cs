using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class CMapsContext : DbContext
{
    public CMapsContext()
    {
    }

    public CMapsContext(DbContextOptions<CMapsContext> options) : base(options)
    {
    }

    public DbSet<Usuari> Usuaris => Set<Usuari>();
    public DbSet<Zona> Zones => Set<Zona>();
    public DbSet<LlocPublic> Llocs => Set<LlocPublic>();
    public DbSet<Ressenya> Ressenyes => Set<Ressenya>();

    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (o.IsConfigured) return;

        o.UseSqlite($"Data Source={RutaSqlite}").UseLazyLoadingProxies();
    }

    public static string RutaSqlite => Path.Combine( Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "CMaps.db");

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.UsuariID)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Usuari>()
            .HasIndex(u => u.NomUsuari)
            .IsUnique();

        mb.Entity<Usuari>()
            .HasIndex(u => u.Email)
            .IsUnique();

        mb.Entity<Ressenya>()
            .HasIndex(r => new { r.LlocId, r.UsuariID })
            .IsUnique();

        mb.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Preu)
            .HasPrecision(4, 2);

        mb.Entity<LlocPublic>()
            .HasIndex(l => new { l.Latitud, l.Longitud });



        Seed.Aplicar(mb);

    }

    protected override void ConfigureConventions(ModelConfigurationBuilder b)
    {
        b.Properties<DateTime>().HaveConversion<UtcConverter>();
    }
}