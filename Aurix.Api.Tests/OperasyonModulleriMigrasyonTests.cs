using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;

namespace Aurix.Api.Tests;

public class OperasyonModulleriMigrasyonTests
{
    [Theory]
    [InlineData(110, "110_Masraf", "Masraf")]
    [InlineData(111, "111_DovizCevrim", "DovizCevrim")]
    [InlineData(112, "112_KarmaIslem", "KarmaIslem")]
    [InlineData(113, "113_HavaleIstegi", "HavaleIstegi")]
    [InlineData(114, "114_GunSonu", "GunSonu")]
    [InlineData(115, "115_PersonelHedef", "SatisHedef")]
    [InlineData(116, "116_Kvkk", "KvkkOnay")]
    public void Migration_idempotent_ve_yikici_degil(int versiyon, string ad, string tablo)
    {
        var m = FirmaMigrasyonKayitDefteri.Gomulu.Single(x => x.Versiyon == versiyon);
        Assert.Equal(ad, m.MigrationAdi);
        Assert.Contains($"CREATE TABLE IF NOT EXISTS \"{tablo}\"", m.Sql);
        Assert.DoesNotContain("DROP ", m.Sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DELETE FROM", m.Sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SistemVersiyon", m.Sql, StringComparison.Ordinal);
    }

    [Fact]
    public void Migration_versiyonlari_benzersiz_ve_artan()
    {
        var v = FirmaMigrasyonKayitDefteri.Gomulu.Select(x => x.Versiyon).ToList();
        Assert.Equal(v.Count, v.Distinct().Count());
        Assert.Equal(v.OrderBy(x => x).ToList(), v);
    }

    [Fact]
    public void Sabitler_beklenen_degerler()
    {
        Assert.Equal("Alis", DovizCevrimSabitleri.Alis);
        Assert.Equal("Tahsilat", KarmaIslemSabitleri.Tahsilat);
        Assert.Equal("Bekliyor", HavaleIstegiSabitleri.Bekliyor);
        Assert.Contains(KvkkSabitleri.AcikRiza, KvkkSabitleri.Turler);
        Assert.DoesNotContain("Telefon", KvkkSabitleri.Kanallar);
    }
}
