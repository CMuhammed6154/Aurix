using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;

namespace Aurix.Api.Tests;

/// <summary>
/// C-9: KurController'daki genel catch(Exception) kaldırılıp dış servis hataları
/// AurixDisServisException ile sınıflandırıldı. Bu testler o sınıflandırmayı ve
/// merkezi GlobalExceptionHandler'ın beklenen davranışını doğrular.
/// </summary>
public class KurControllerHataYonetimiTests
{
    [Fact]
    public void AurixDisServisException_502_ve_dogru_kod_kategori_tasir()
    {
        var ex = new AurixDisServisException("TCMB günlük kur bülteni alınamadı.");

        Assert.Equal(502, ex.StatusCode);
        Assert.Equal(HataKodlari.DisServis, ex.Kod);
        Assert.Equal(HataKategorileri.DisServis, ex.Kategori);
        Assert.Equal("TCMB günlük kur bülteni alınamadı.", ex.Message);
    }

    [Fact]
    public void AurixDisServisException_AurixExceptionden_turer()
    {
        Assert.IsAssignableFrom<AurixException>(new AurixDisServisException("x"));
    }

    [Fact]
    public void HataKodlari_HataKategorileri_dis_servis_sabitleri_tanimli()
    {
        Assert.Equal("ERR_DIS_SERVIS", HataKodlari.DisServis);
        Assert.Equal("External Service Error", HataKategorileri.DisServis);
    }

    [Fact]
    public void KurController_genel_catch_exception_icermez()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(kok, "Aurix.Api", "Controllers", "KurController.cs");
        var metin = File.ReadAllText(yol);

        Assert.DoesNotContain("catch (Exception)", metin);
        Assert.DoesNotContain("catch(Exception)", metin);
    }

    [Fact]
    public void TcmbKurCanliServisi_dis_servis_hatalarini_AurixDisServisException_ile_firlatir()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(
            kok, "Aurix.Infrastructure", "DisServisler", "TcmbKurCanliServisi.cs");
        var metin = File.ReadAllText(yol);

        Assert.Contains("AurixDisServisException", metin);
        // Bülten/XML/yedek veri eksikse InvalidOperationException DEĞİL,
        // sınıflandırılmış dış servis hatası fırlatılmalı.
        Assert.DoesNotContain("throw new InvalidOperationException(\"TCMB", metin);
    }

    [Fact]
    public void GlobalExceptionHandler_sadece_gercek_500_genel_mesaja_dusurur()
    {
        var kok = BulRepoKok();
        var yol = Path.Combine(kok, "Aurix.Api", "Middleware", "GlobalExceptionHandler.cs");
        var metin = File.ReadAllText(yol);

        // Eskiden "status >= 500" tüm 5xx'leri (502 dahil) generic mesaja düşürüyordu;
        // artık yalnızca gerçek 500 (System fallback) için bu geçerli — 502 gibi
        // sınıflandırılmış dış servis hataları kendi güvenli mesajını koruyabilsin.
        Assert.Contains("status == StatusCodes.Status500InternalServerError", metin);
        Assert.DoesNotContain("status >= 500", metin);
    }

    private static string BulRepoKok()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "Aurix.Application", "Aurix.Application.csproj")))
            {
                return dizin.FullName;
            }

            dizin = dizin.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
