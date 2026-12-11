using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;

namespace Aurix.Api.Tests;

public class KonsinyeKurallariTests
{
    [Theory]
    [InlineData("Verilen", true)]
    [InlineData("Alinan", true)]
    [InlineData("verilen", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Yon_yalniz_Verilen_veya_Alinan(string? yon, bool gecerli) =>
        Assert.Equal(gecerli, KonsinyeSabitleri.YonGecerliMi(yon));

    [Fact]
    public void Konsinye_stok_hareket_ve_kaynak_tipleri_gecerli()
    {
        Assert.True(StokHareketTipleri.GecerliMi(StokHareketTipleri.KonsinyeGirisi));
        Assert.True(StokHareketTipleri.GecerliMi(StokHareketTipleri.KonsinyeCikisi));
        Assert.Contains(StokHareketKaynakTipleri.Konsinye, StokHareketKaynakTipleri.Tum);
    }

    [Fact]
    public void Migration_109_idempotent_ve_yikici_degil()
    {
        var tanim = FirmaMigrasyonKayitDefteri.Gomulu.Single(m => m.Versiyon == 109);
        Assert.Equal("109_Konsinye", tanim.MigrationAdi);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"Konsinye\"", tanim.Sql);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"KonsinyeKalem\"", tanim.Sql);
        Assert.DoesNotContain("DROP ", tanim.Sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DELETE FROM", tanim.Sql, StringComparison.OrdinalIgnoreCase);
    }
}
