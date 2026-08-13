using Aurix.Infrastructure.FirmaDatabase.Migrasyon;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aurix.Api.Tests;

public class FirmaMigrasyonDosyaOkuyucuTests
{
    [Fact]
    public void Oku_gomulu_veya_dosya_en_az_bir_migration()
    {
        var ortam = new SahteOrtam(Path.GetTempPath());
        var okuyucu = new FirmaMigrasyonDosyaOkuyucu(ortam, NullLogger<FirmaMigrasyonDosyaOkuyucu>.Instance);
        var liste = okuyucu.Oku();
        Assert.NotEmpty(liste);
        Assert.Equal(1, liste[0].Versiyon);
        Assert.Equal(FirmaMigrasyonKayitDefteri.BaselineMigrationAdi, liste[0].MigrationAdi);
        Assert.Contains("SistemVersiyon", liste[0].Sql, StringComparison.Ordinal);
    }

    [Fact]
    public void Oku_klasorden_dosya_standart_atlaniyor()
    {
        var kok = Path.Combine(Path.GetTempPath(), "aurix-firma-mig-" + Guid.NewGuid().ToString("N"));
        var klasor = Path.Combine(kok, "sql", "firma-migrasyon");
        Directory.CreateDirectory(klasor);
        try
        {
            File.WriteAllText(
                Path.Combine(klasor, "000_STANDART.sql"),
                "-- sadece dokumantasyon\n");
            File.WriteAllText(
                Path.Combine(klasor, "010_Cari.sql"),
                """CREATE TABLE IF NOT EXISTS "Cari" ("Id" SERIAL PRIMARY KEY);""");

            var ortam = new SahteOrtam(kok);
            var okuyucu = new FirmaMigrasyonDosyaOkuyucu(ortam, NullLogger<FirmaMigrasyonDosyaOkuyucu>.Instance);
            var liste = okuyucu.Oku();
            // Dosya + gömülü birleşir; 010 dosyadan gelir, diğerleri gömülü kalır
            Assert.Equal(FirmaMigrasyonKayitDefteri.Gomulu.Count, liste.Count);
            var cari = Assert.Single(liste, m => m.Versiyon == 10);
            Assert.Equal("010_Cari", cari.MigrationAdi);
            Assert.Contains("Cari", cari.Sql, StringComparison.Ordinal);
            Assert.Equal(FirmaMigrasyonKayitDefteri.HedefVersiyon(), liste.Max(m => m.Versiyon));
        }
        finally
        {
            Directory.Delete(kok, recursive: true);
        }
    }

    private sealed class SahteOrtam : IHostEnvironment
    {
        public SahteOrtam(string contentRoot)
        {
            ContentRootPath = contentRoot;
        }

        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Test";
        public string ContentRootPath { get; set; }
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
