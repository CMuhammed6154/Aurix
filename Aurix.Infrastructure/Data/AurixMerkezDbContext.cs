using Aurix.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Data;

public class AurixMerkezDbContext : DbContext
{
    public AurixMerkezDbContext(DbContextOptions<AurixMerkezDbContext> options) : base(options)
    {
    }

    public DbSet<Firma> Firma => Set<Firma>();
    public DbSet<Lisans> Lisans => Set<Lisans>();
    public DbSet<LisansPaketi> LisansPaketi => Set<LisansPaketi>();
    public DbSet<SistemYoneticisi> SistemYoneticisi => Set<SistemYoneticisi>();
    public DbSet<SistemYoneticisiRefreshToken> SistemYoneticisiRefreshToken => Set<SistemYoneticisiRefreshToken>();
    public DbSet<Guncelleme> Guncelleme => Set<Guncelleme>();
    public DbSet<SistemAyar> SistemAyar => Set<SistemAyar>();
    public DbSet<SistemLog> SistemLog => Set<SistemLog>();
    public DbSet<FirmaSube> FirmaSube => Set<FirmaSube>();
    public DbSet<DosyaBilgisi> DosyaBilgileri => Set<DosyaBilgisi>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();
    public DbSet<HataLog> HataLoglari => Set<HataLog>();
    public DbSet<YedekKayit> YedekKayitlari => Set<YedekKayit>();
    public DbSet<YedeklemeAyar> YedeklemeAyarlar => Set<YedeklemeAyar>();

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
            .HasOne(l => l.Firma)
            .WithMany(f => f.Lisanslar)
            .HasForeignKey(l => l.FirmaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lisans>()
            .HasOne(l => l.LisansPaketi)
            .WithMany(p => p.Lisanslar)
            .HasForeignKey(l => l.LisansPaketiId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DosyaBilgisi>(e =>
        {
            e.ToTable("DosyaBilgileri");
            e.HasKey(d => d.Id);
            e.HasOne(d => d.Firma)
                .WithMany()
                .HasForeignKey(d => d.FirmaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(d => d.FirmaId);
            e.HasIndex(d => d.DosyaTuru);
            e.HasIndex(d => d.AktifMi);
        });

        modelBuilder.Entity<Bildirim>(e =>
        {
            e.ToTable("Bildirimler");
            e.HasKey(b => b.Id);
            e.HasOne(b => b.Firma)
                .WithMany()
                .HasForeignKey(b => b.FirmaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(b => b.FirmaId);
            e.HasIndex(b => b.KullaniciId);
            e.HasIndex(b => b.OkunduMu);
            e.HasIndex(b => b.AktifMi);
            e.Property(b => b.AdminKaynakliMi).HasDefaultValue(false);
            e.HasIndex(b => b.AdminKaynakliMi);
            e.Property(b => b.DuyuruMu).HasDefaultValue(false);
            e.HasIndex(b => b.DuyuruMu);
        });

        modelBuilder.Entity<HataLog>(e =>
        {
            e.ToTable("HataLoglari");
            e.HasKey(h => h.Id);
            e.HasOne(h => h.Firma)
                .WithMany()
                .HasForeignKey(h => h.FirmaId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(h => h.OlusturmaTarihi);
            e.HasIndex(h => h.FirmaId);
            e.HasIndex(h => h.HataKodu);
            e.HasIndex(h => h.Durum);
            e.HasIndex(h => h.KullaniciId);
        });

        modelBuilder.Entity<YedekKayit>(e =>
        {
            e.ToTable("YedekKayitlari");
            e.HasKey(y => y.Id);
            e.HasOne(y => y.Firma)
                .WithMany()
                .HasForeignKey(y => y.FirmaId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(y => y.OlusturmaTarihi);
            e.HasIndex(y => y.FirmaId);
            e.HasIndex(y => y.Durum);
            e.HasIndex(y => y.YedekTuru);
        });

        modelBuilder.Entity<SistemYoneticisiRefreshToken>(e =>
        {
            e.ToTable("SistemYoneticisiRefreshToken");
            e.HasKey(t => t.Id);
            e.HasIndex(t => t.TokenHash).IsUnique();
            e.HasIndex(t => t.SistemYoneticisiId);
            e.HasOne(t => t.SistemYoneticisi)
                .WithMany()
                .HasForeignKey(t => t.SistemYoneticisiId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<YedeklemeAyar>(e =>
        {
            e.ToTable("YedeklemeAyar");
            e.HasKey(a => a.Id);
            e.HasOne(a => a.Firma)
                .WithMany()
                .HasForeignKey(a => a.FirmaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(a => a.CalismaSaati).HasColumnType("time");
            e.HasIndex(a => a.AktifMi);
            e.HasIndex(a => a.SonrakiCalismaTarihi);
            e.HasIndex(a => a.FirmaId);
        });
    }
}
