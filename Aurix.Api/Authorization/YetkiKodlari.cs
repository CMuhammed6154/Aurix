namespace Aurix.Api.Authorization;

/// <summary>
/// Ortak yetki kodları. V1 modülleri Module.Action biçimini kullanır.
/// Geriye uyumluluk: Sayfa tabanlı CARI_GORUNTULE / CARI_DUZENLE eşdeğer kabul edilir.
/// </summary>
public static class YetkiKodlari
{
    public static class Cari
    {
        public const string Goruntule = "Cari.Goruntule";
        public const string Ekle = "Cari.Ekle";
        public const string Guncelle = "Cari.Guncelle";
        public const string Sil = "Cari.Sil";
    }

    public static class Stok
    {
        public const string Goruntule = "Stok.Goruntule";
        public const string Ekle = "Stok.Ekle";
        public const string Guncelle = "Stok.Guncelle";
        public const string Sil = "Stok.Sil";
    }

    public static class Urun
    {
        public const string Goruntule = "Urun.Goruntule";
        public const string Ekle = "Urun.Ekle";
        public const string Guncelle = "Urun.Guncelle";
        public const string Sil = "Urun.Sil";
    }

    public static class Satis
    {
        public const string Goruntule = "Satis.Goruntule";
        public const string Ekle = "Satis.Ekle";
        public const string Guncelle = "Satis.Guncelle";
        public const string Sil = "Satis.Sil";
    }

    public static class Alis
    {
        public const string Goruntule = "Alis.Goruntule";
        public const string Ekle = "Alis.Ekle";
        public const string Guncelle = "Alis.Guncelle";
        public const string Sil = "Alis.Sil";
    }

    public static class Kasa
    {
        public const string Goruntule = "Kasa.Goruntule";
        public const string Ekle = "Kasa.Ekle";
        public const string Guncelle = "Kasa.Guncelle";
        public const string Sil = "Kasa.Sil";
    }

    public static class Rapor
    {
        public const string Goruntule = "Rapor.Goruntule";
    }

    public static class Dashboard
    {
        public const string Goruntule = "Dashboard.Goruntule";
    }

    public static class Ayarlar
    {
        public const string Goruntule = "Ayarlar.Goruntule";
        public const string Ekle = "Ayarlar.Ekle";
        public const string Guncelle = "Ayarlar.Guncelle";
        public const string Sil = "Ayarlar.Sil";
    }

    /// <summary>Sayfa (RolSayfaYetki) → JWT claim listesi (V1 + legacy).</summary>
    public static IEnumerable<string> SayfadanUret(string sayfaKodu, bool gorebilirMi, bool degistirebilirMi)
    {
        var modul = SayfaModulAdi(sayfaKodu);
        var sayfa = sayfaKodu.Trim().ToUpperInvariant();

        if (gorebilirMi)
        {
            yield return $"{modul}.Goruntule";
            yield return $"{sayfa}_GORUNTULE";
        }

        if (degistirebilirMi)
        {
            yield return $"{modul}.Ekle";
            yield return $"{modul}.Guncelle";
            yield return $"{modul}.Sil";
            yield return $"{sayfa}_DUZENLE";
        }
    }

    /// <summary>Bir yetki kodunun eşdeğerlerini (kendisi dahil) döner.</summary>
    public static IEnumerable<string> Esdegerler(string yetkiKodu)
    {
        if (string.IsNullOrWhiteSpace(yetkiKodu))
        {
            yield break;
        }

        var kod = yetkiKodu.Trim();
        yield return kod;

        var nokta = kod.IndexOf('.');
        if (nokta > 0)
        {
            var modul = kod[..nokta];
            var aksiyon = kod[(nokta + 1)..];
            var sayfa = ModulSayfaKodu(modul);

            if (aksiyon.Equals("Goruntule", StringComparison.OrdinalIgnoreCase))
            {
                yield return $"{sayfa}_GORUNTULE";
            }
            else if (aksiyon is "Ekle" or "Guncelle" or "Sil")
            {
                yield return $"{sayfa}_DUZENLE";
                yield return $"{modul}.Ekle";
                yield return $"{modul}.Guncelle";
                yield return $"{modul}.Sil";
            }

            yield break;
        }

        if (kod.EndsWith("_GORUNTULE", StringComparison.OrdinalIgnoreCase))
        {
            var sayfa = kod[..^"_GORUNTULE".Length];
            yield return $"{SayfaModulAdi(sayfa)}.Goruntule";
        }
        else if (kod.EndsWith("_DUZENLE", StringComparison.OrdinalIgnoreCase))
        {
            var sayfa = kod[..^"_DUZENLE".Length];
            var modul = SayfaModulAdi(sayfa);
            yield return $"{modul}.Ekle";
            yield return $"{modul}.Guncelle";
            yield return $"{modul}.Sil";
        }
    }

    private static string SayfaModulAdi(string sayfaKodu)
    {
        if (string.IsNullOrWhiteSpace(sayfaKodu))
        {
            return "Bilinmeyen";
        }

        var temiz = sayfaKodu.Trim();
        return temiz.ToUpperInvariant() switch
        {
            "CARI" => "Cari",
            "STOK" => "Stok",
            "URUN" => "Urun",
            "SATIS" => "Satis",
            "ALIS" => "Alis",
            "KASA" => "Kasa",
            "RAPOR" => "Rapor",
            "DASHBOARD" => "Dashboard",
            "AYARLAR" => "Ayarlar",
            _ => char.ToUpperInvariant(temiz[0]) + temiz[1..].ToLowerInvariant()
        };
    }

    private static string ModulSayfaKodu(string modul)
    {
        return modul.Trim().ToUpperInvariant() switch
        {
            "CARI" => "CARI",
            "STOK" => "STOK",
            "URUN" => "URUN",
            "SATIS" => "SATIS",
            "ALIS" => "ALIS",
            "KASA" => "KASA",
            "RAPOR" => "RAPOR",
            "DASHBOARD" => "DASHBOARD",
            "AYARLAR" => "AYARLAR",
            _ => modul.ToUpperInvariant()
        };
    }
}
