using Aurix.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Data;

public class AurixMerkezDbContext : DbContext
{
    public AurixMerkezDbContext(DbContextOptions<AurixMerkezDbContext> options) : base(options)
    {
    }

    public DbSet<Firma> Firma => Set<Firma>();
    public DbSet<Lisans> Lisans => Set<Lisans>();
    public DbSet<LisansPaketi> LisansPaketi => Set<LisansPaketi>();
    public DbSet<SistemYoneticisi> SistemYoneticisi => Set<SistemYoneticisi>();
    public DbSet<Guncelleme> Guncelleme => Set<Guncelleme>();
    public DbSet<SistemAyar> SistemAyar => Set<SistemAyar>();
    public DbSet<SistemLog> SistemLog => Set<SistemLog>();
    public DbSet<FirmaSube> FirmaSube => Set<FirmaSube>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SistemLog>()
            .HasIndex(l => l.Guid)
            .IsUnique();

        modelBuilder.Entity<SistemLog>()
            .HasOne(l => l.Firma)
            .WithMany()
            .HasForeignKey(l => l.FirmaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<FirmaSube>()
            .HasOne(s => s.Firma)
            .WithMany(f => f.Subeler)
            .HasForeignKey(s => s.FirmaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FirmaSube>()
            .HasIndex(s => new { s.FirmaId, s.SubeKodu });

        modelBuilder.Entity<LisansPaketi>()
            .HasIndex(p => p.PaketAdi)
            .IsUnique();

        modelBuilder.Entity<Lisans>()
            .HasOne(l => l.LisansPaketi)
            .WithMany(p => p.Lisanslar)
            .HasForeignKey(l => l.LisansPaketiId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
