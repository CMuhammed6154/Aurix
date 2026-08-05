using Aurix.Infrastructure.Database.Migrasyon;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aurix.Api.Tests;

public class MerkezMigrasyonDosyaOkuyucuTests
{
    [Fact]
    public void Oku_gomulu_veya_dosya_en_az_bir_migration()
    {
        var ortam = new SahteOrtam(Path.GetTempPath());
        var okuyucu = new MerkezMigrasyonDosyaOkuyucu(ortam, NullLogger<MerkezMigrasyonDosyaOkuyucu>.Instance);
        var liste = okuyucu.Oku();
        Assert.NotEmpty(liste);
        Assert.Equal(1, liste[0].Versiyon);
        Assert.Contains("AdminKaynakliMi", liste[0].Sql, StringComparison.Ordinal);
    }

    [Fact]
    public void Oku_klasorden_dosya()
    {
        var kok = Path.Combine(Path.GetTempPath(), "aurix-mig-" + Guid.NewGuid().ToString("N"));
        var klasor = Path.Combine(kok, "sql", "merkez-migrasyon");
        Directory.CreateDirectory(klasor);
        try
        {
            File.WriteAllText(
                Path.Combine(klasor, "002_TestMigrasyon.sql"),
                """SELECT 1;""");

            var ortam = new SahteOrtam(kok);
            var okuyucu = new MerkezMigrasyonDosyaOkuyucu(ortam, NullLogger<MerkezMigrasyonDosyaOkuyucu>.Instance);
            var liste = okuyucu.Oku();
            Assert.Single(liste);
            Assert.Equal(2, liste[0].Versiyon);
            Assert.Equal("002_TestMigrasyon.sql", liste[0].DosyaAdi);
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
