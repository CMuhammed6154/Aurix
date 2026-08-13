using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Tamir / servis kaydı iş kuralları (Firma + Şube).</summary>
public static class TamirKurallari
{
    public const string TamirNoOnEk = "TM";
    public const int TamirNoMaxUzunluk = 20;
    public const int AciklamaMaxUzunluk = 2000;
    public const int IslemMaxUzunluk = 500;

    public static void BaglamDogrula(int firmaId, int subeId, int cariId, int urunId, int kullaniciId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (subeId <= 0)
        {
            throw new DomainDogrulamaException("Şube zorunludur.");
        }

        if (cariId <= 0)
        {
            throw new DomainDogrulamaException("Müşteri (cari) zorunludur.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün zorunludur.");
        }

        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }
    }

    public static void TamirNoDogrula(string? tamirNo)
    {
        if (string.IsNullOrWhiteSpace(tamirNo))
        {
            throw new DomainDogrulamaException("Tamir numarası zorunludur.");
        }

        if (tamirNo.Trim().Length > TamirNoMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Tamir numarası en fazla {TamirNoMaxUzunluk} karakter olabilir.");
        }
    }

    public static string TamirNoBicimle(int sira)
    {
        if (sira <= 0)
        {
            throw new DomainDogrulamaException("Tamir numara sırası geçersiz.");
        }

        return $"{TamirNoOnEk}{sira:D6}";
    }

    public static void TarihleriDogrula(DateTime kabulTarihi, DateTime? tahminiTeslimTarihi)
    {
        if (kabulTarihi == default)
        {
            throw new DomainDogrulamaException("Kabul tarihi zorunludur.");
        }

        if (tahminiTeslimTarihi.HasValue &&
            tahminiTeslimTarihi.Value.Date < kabulTarihi.Date)
        {
            throw new DomainDogrulamaException(
                "Tahmini teslim tarihi kabul tarihinden önce olamaz.");
        }
    }

    public static void TutarlariDogrula(decimal? maliyet, decimal? musteriFiyati)
    {
        if (maliyet is < 0)
        {
            throw new DomainDogrulamaException("Maliyet negatif olamaz.");
        }

        if (musteriFiyati is < 0)
        {
            throw new DomainDogrulamaException("Müşteri fiyatı negatif olamaz.");
        }
    }

    public static void MetinUzunluklariDogrula(
        string? yapilacakIslem,
        string? teslimAlmaAciklamasi,
        string? teslimAciklamasi,
        string? aciklama)
    {
        if (!string.IsNullOrWhiteSpace(yapilacakIslem) &&
            yapilacakIslem.Trim().Length > IslemMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Yapılacak işlem en fazla {IslemMaxUzunluk} karakter olabilir.");
        }

        foreach (var (alan, ad) in new[]
                 {
                     (teslimAlmaAciklamasi, "Teslim alma açıklaması"),
                     (teslimAciklamasi, "Teslim açıklaması"),
                     (aciklama, "Açıklama")
                 })
        {
            if (!string.IsNullOrWhiteSpace(alan) && alan.Trim().Length > AciklamaMaxUzunluk)
            {
                throw new DomainDogrulamaException(
                    $"{ad} en fazla {AciklamaMaxUzunluk} karakter olabilir.");
            }
        }
    }

    public static void DurumGecisiniDogrula(string mevcutDurum, string yeniDurum)
    {
        var mevcut = TamirDurumlari.Dogrula(mevcutDurum);
        var yeni = TamirDurumlari.Dogrula(yeniDurum);

        if (string.Equals(mevcut, yeni, StringComparison.Ordinal))
        {
            return;
        }

        if (TamirDurumlari.KapaliMi(mevcut))
        {
            throw new DomainKuralIhlaliException(
                $"'{mevcut}' durumundaki tamir kaydı yeniden açılamaz veya değiştirilemez.");
        }

        if (string.Equals(yeni, TamirDurumlari.TeslimEdildi, StringComparison.Ordinal))
        {
            throw new DomainKuralIhlaliException(
                "Teslim Edildi durumu yalnızca teslim işlemi ile atanır.");
        }

        if (string.Equals(yeni, TamirDurumlari.Iptal, StringComparison.Ordinal))
        {
            // İptal açık kayıtlardan yapılabilir (IptalEt / durum iptal).
            return;
        }

        var izinli = SonrakiDurumlar(mevcut);
        if (!izinli.Contains(yeni, StringComparer.Ordinal))
        {
            throw new DomainKuralIhlaliException(
                $"'{mevcut}' durumundan '{yeni}' durumuna geçiş yapılamaz.");
        }
    }

    /// <summary>UI ile aynı durum akışı (İptal ve Teslim ayrı yollar).</summary>
    public static IReadOnlyList<string> SonrakiDurumlar(string mevcutDurum)
    {
        var mevcut = TamirDurumlari.Dogrula(mevcutDurum);
        return mevcut switch
        {
            TamirDurumlari.Beklemede => [TamirDurumlari.Islemde, TamirDurumlari.Iptal],
            TamirDurumlari.Islemde =>
                [TamirDurumlari.Tamamlandi, TamirDurumlari.Beklemede, TamirDurumlari.Iptal],
            TamirDurumlari.Tamamlandi =>
                [TamirDurumlari.TeslimeHazir, TamirDurumlari.Islemde, TamirDurumlari.Iptal],
            TamirDurumlari.TeslimeHazir =>
                [TamirDurumlari.Tamamlandi, TamirDurumlari.Iptal],
            _ => Array.Empty<string>()
        };
    }

    public static void TeslimEdilebilirOlmali(string durum)
    {
        var d = TamirDurumlari.Dogrula(durum);
        if (TamirDurumlari.KapaliMi(d))
        {
            throw new DomainKuralIhlaliException(
                $"'{d}' durumundaki kayıt teslim edilemez.");
        }

        if (!string.Equals(d, TamirDurumlari.Tamamlandi, StringComparison.Ordinal) &&
            !string.Equals(d, TamirDurumlari.TeslimeHazir, StringComparison.Ordinal))
        {
            throw new DomainKuralIhlaliException(
                "Teslim yalnızca Tamamlandı veya Teslime Hazır durumundan yapılabilir.");
        }
    }

    /// <summary>
    /// Stok iadesi (TamirGirisi) yalnızca müşteriye teslim veya iptalde.
    /// Tamamlandı / TeslimeHazır stoku serbest bırakmaz.
    /// </summary>
    public static bool StokIadesiGerekliMi(string hedefDurum)
    {
        var d = TamirDurumlari.Dogrula(hedefDurum);
        return string.Equals(d, TamirDurumlari.TeslimEdildi, StringComparison.Ordinal) ||
               string.Equals(d, TamirDurumlari.Iptal, StringComparison.Ordinal);
    }

    public static void DuzenlenebilirOlmali(string durum)
    {
        if (TamirDurumlari.KapaliMi(durum))
        {
            throw new DomainKuralIhlaliException(
                "Teslim edilmiş veya iptal edilmiş tamir kaydı güncellenemez.");
        }
    }
}
