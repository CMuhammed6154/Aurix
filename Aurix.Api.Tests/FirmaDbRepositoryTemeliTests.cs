using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Data;

namespace Aurix.Api.Tests;

/// <summary>
/// C-8 ile FirmaDbRepositoryTemeli'ye taşınan ortak repository yardımcılarının (önceden 9-10
/// repository dosyasında ayrı ayrı kopyalanmıştı) davranışını doğrular.
/// </summary>
public class FirmaDbRepositoryTemeliTests
{
    private sealed class TestRepository : FirmaDbRepositoryTemeli
    {
        public TestRepository() : base(null!, null!)
        {
        }

        public static void FirmaIdDogrulaTest(int firmaId) => FirmaIdDogrula(firmaId);

        public static (int Limit, int Offset) LimitOffsetNormalizeTest(
            int limit, int offset, int varsayilan = 50, int maksimum = 200) =>
            LimitOffsetNormalize(limit, offset, varsayilan, maksimum);

        public static string? NormalizeAramaTest(string? arama) => NormalizeArama(arama);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void FirmaIdDogrula_gecersiz_firmaId_hata_firlatir(int firmaId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TestRepository.FirmaIdDogrulaTest(firmaId));
    }

    [Fact]
    public void FirmaIdDogrula_gecerli_firmaId_hata_firlatmaz()
    {
        TestRepository.FirmaIdDogrulaTest(1);
    }

    [Theory]
    [InlineData(0, 0, 50, 0)]
    [InlineData(-1, -10, 50, 0)]
    [InlineData(500, 5, 200, 5)]
    [InlineData(30, 5, 30, 5)]
    public void LimitOffsetNormalize_varsayilan_50_200_ile_dogru_calisir(
        int limit, int offset, int beklenenLimit, int beklenenOffset)
    {
        var (lim, off) = TestRepository.LimitOffsetNormalizeTest(limit, offset);
        Assert.Equal(beklenenLimit, lim);
        Assert.Equal(beklenenOffset, off);
    }

    [Fact]
    public void LimitOffsetNormalize_ozel_varsayilan_ve_maksimum_degerleri_kabul_eder()
    {
        // Urun/Cari repository'lerinin SayfalamaYardimcisi (20/100) davranışını koruduğunu doğrular.
        var (lim, _) = TestRepository.LimitOffsetNormalizeTest(0, 0, varsayilan: 20, maksimum: 100);
        Assert.Equal(20, lim);

        var (limMax, _) = TestRepository.LimitOffsetNormalizeTest(500, 0, varsayilan: 20, maksimum: 100);
        Assert.Equal(100, limMax);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NormalizeArama_bos_veya_whitespace_null_doner(string? arama)
    {
        Assert.Null(TestRepository.NormalizeAramaTest(arama));
    }

    [Fact]
    public void NormalizeArama_metni_yuzde_ile_sarmalar_ve_trim_eder()
    {
        Assert.Equal("%altin%", TestRepository.NormalizeAramaTest("  altin  "));
    }
}
