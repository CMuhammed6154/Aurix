using Aurix.Application.Authorization;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Lisans paketi ModulListesi yardımcıları.
/// Not: V1 Sprint 0'da menü/API zorunlu kesimi yok; altyapı hazır (ModulAktifMi).
/// </summary>
public static class LisansModulYardimcisi
{
    /// <summary>Admin paket UI + lisans-yetki eşlemesi için kanonik modül adları.</summary>
    public static readonly string[] VarsayilanModuller =
    [
        "Cari",
        "Stok",
        "Alis",
        "Satis",
        "Kasa",
        "Banka",
        "Kur",
        "Rapor",
        "Urun",
        "Tamir",
        "Ayarlar",
        "Dashboard"
    ];

    /// <summary>Eski paketlerdeki görünen ad → kanonik yetki modülü.</summary>
    private static readonly Dictionary<string, string> GorunenAdEslesmesi = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Cari"] = "Cari",
        ["Ürün"] = "Urun",
        ["Urun"] = "Urun",
        ["Stok"] = "Stok",
        ["Tamir"] = "Tamir",
        ["Servis"] = "Tamir",
        ["Tamir / Servis"] = "Tamir",
        ["Satış"] = "Satis",
        ["Satis"] = "Satis",
        ["Alış"] = "Alis",
        ["Alis"] = "Alis",
        ["Kasa"] = "Kasa",
        ["Banka"] = "Banka",
        ["Banka Hesabı"] = "Banka",
        ["Kur"] = "Kur",
        ["Altın"] = "Kur",
        ["Döviz"] = "Kur",
        ["Raporlar"] = "Rapor",
        ["Rapor"] = "Rapor",
        ["Ayarlar"] = "Ayarlar",
        ["Kullanıcı Yönetimi"] = "Ayarlar",
        ["Dashboard"] = "Dashboard"
    };

    public static string ListeyiSerilestir(IEnumerable<string>? moduller)
    {
        var temiz = (moduller ?? [])
            .Select(m => m.Trim())
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return System.Text.Json.JsonSerializer.Serialize(temiz);
    }

    public static List<string> ListeyiCoz(string? modulListesi)
    {
        if (string.IsNullOrWhiteSpace(modulListesi))
        {
            return [];
        }

        try
        {
            var liste = System.Text.Json.JsonSerializer.Deserialize<List<string>>(modulListesi);
            return (liste ?? [])
                .Select(m => m.Trim())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();
        }
        catch (System.Text.Json.JsonException)
        {
            return modulListesi
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }
    }

    /// <summary>Paket listesinde modül var mı? (boş liste = kısıt yok / tümü açık kabul).</summary>
    public static bool ModulAktifMi(IEnumerable<string>? modulListesi, string? modulAdi)
    {
        if (string.IsNullOrWhiteSpace(modulAdi))
        {
            return false;
        }

        var liste = (modulListesi ?? []).Select(KanonikModulAdi).Where(m => m is not null).Cast<string>().ToList();
        if (liste.Count == 0)
        {
            return true;
        }

        var hedef = KanonikModulAdi(modulAdi);
        return hedef is not null &&
               liste.Contains(hedef, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Yetki kodu için lisans modülü açık mı?</summary>
    public static bool YetkiIcinModulAktifMi(IEnumerable<string>? modulListesi, string? yetkiKodu)
    {
        var modul = YetkiKodlari.ModulAdiAl(yetkiKodu);
        return ModulAktifMi(modulListesi, modul);
    }

    public static string? KanonikModulAdi(string? gorunenVeyaKod)
    {
        if (string.IsNullOrWhiteSpace(gorunenVeyaKod))
        {
            return null;
        }

        var t = gorunenVeyaKod.Trim();
        if (GorunenAdEslesmesi.TryGetValue(t, out var kanonik))
        {
            return kanonik;
        }

        // PascalCase yetki modülü
        if (YetkiKodlari.ErpModuller.Contains(t, StringComparer.OrdinalIgnoreCase))
        {
            return YetkiKodlari.ErpModuller.First(m => m.Equals(t, StringComparison.OrdinalIgnoreCase));
        }

        return t;
    }
}
