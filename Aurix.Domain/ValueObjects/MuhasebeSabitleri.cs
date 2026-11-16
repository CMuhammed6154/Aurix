using Aurix.Domain.Exceptions;

namespace Aurix.Domain.ValueObjects;

/// <summary>MuhasebeEntegrasyonAyari.Saglayici kalıcı değerleri (DB VARCHAR).</summary>
public static class MuhasebeSaglayicilari
{
    /// <summary>Entegrasyon kapalı; hiçbir hareket gönderilmez.</summary>
    public const string Yok = "Yok";
    /// <summary>Logo (Tiger/Go) — yerel kurulum gerektirir, bu sürümde otomatik gönderim desteklenmez.</summary>
    public const string Logo = "Logo";
    /// <summary>Mikro (ETA/Run) — yerel kurulum gerektirir, bu sürümde otomatik gönderim desteklenmez.</summary>
    public const string Mikro = "Mikro";
    /// <summary>Paraşüt — bulut REST API (OAuth2), gerçek gönderim desteklenir.</summary>
    public const string Parasut = "Parasut";

    public static readonly IReadOnlyList<string> Tum = [Yok, Logo, Mikro, Parasut];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            return Yok;
        }

        var normalize = deger.Trim();
        if (!GecerliMi(normalize))
        {
            throw new DomainDogrulamaException(
                "Muhasebe sağlayıcısı geçersiz. Geçerli: Yok, Logo, Mikro, Parasut.");
        }

        return normalize;
    }
}

/// <summary>MuhasebeGonderimKaydi.Durum kalıcı değerleri (DB VARCHAR).</summary>
public static class MuhasebeGonderimDurumlari
{
    public const string Beklemede = "Beklemede";
    public const string Gonderildi = "Gonderildi";
    public const string Hata = "Hata";
    /// <summary>Seçili sağlayıcı (Logo/Mikro) için bu sürümde otomatik gönderim yok.</summary>
    public const string Desteklenmiyor = "Desteklenmiyor";

    public static readonly IReadOnlyList<string> Tum = [Beklemede, Gonderildi, Hata, Desteklenmiyor];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);
}

/// <summary>MuhasebeGonderimKaydi.HareketTipi kalıcı değerleri (DB VARCHAR).</summary>
public static class MuhasebeHareketTipleri
{
    public const string Satis = "Satis";
    public const string Alis = "Alis";

    public static readonly IReadOnlyList<string> Tum = [Satis, Alis];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);
}
