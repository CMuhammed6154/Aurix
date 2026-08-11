namespace Aurix.Application.Authorization;

/// <summary>
/// Ortak yetki kodları. V1: <c>Modul.Islem</c> (örn. Cari.Goruntule).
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
        /// <summary>Aktif/pasif; Guncelle/Sil ile eşdeğer kabul edilir.</summary>
        public const string PasifYap = "Cari.PasifYap";
        public const string HareketGoruntule = "Cari.HareketGoruntule";
        public const string HareketEkle = "Cari.HareketEkle";
        public const string HareketDuzenle = "Cari.HareketDuzenle";
    }

    public static class Stok
    {
        public const string Goruntule = "Stok.Goruntule";
        public const string Ekle = "Stok.Ekle";
        public const string Guncelle = "Stok.Guncelle";
        public const string Sil = "Stok.Sil";
        /// <summary>Stok giriş/çıkış hareketi (Degistir ile birlikte JWT'ye yazılır).</summary>
        public const string Hareket = "Stok.Hareket";
        /// <summary>Manuel stok girişi; <see cref="Hareket"/> / STOK_DUZENLE ile eşdeğer.</summary>
        public const string Giris = "Stok.Giris";
        /// <summary>Manuel stok çıkışı; <see cref="Hareket"/> / STOK_DUZENLE ile eşdeğer.</summary>
        public const string Cikis = "Stok.Cikis";
    }

    public static class Urun
    {
        public const string Goruntule = "Urun.Goruntule";
        public const string Ekle = "Urun.Ekle";
        public const string Guncelle = "Urun.Guncelle";
        public const string Sil = "Urun.Sil";
        /// <summary>Aktif/pasif; Guncelle/Sil ile eşdeğer kabul edilir.</summary>
        public const string PasifYap = "Urun.PasifYap";
    }

    public static class Tamir
    {
        public const string Goruntule = "Tamir.Goruntule";
        public const string Ekle = "Tamir.Ekle";
        public const string Guncelle = "Tamir.Guncelle";
        public const string Sil = "Tamir.Sil";
        public const string DurumGuncelle = "Tamir.DurumGuncelle";
        public const string TeslimEt = "Tamir.TeslimEt";
    }

    public static class Satis
    {
        public const string Goruntule = "Satis.Goruntule";
        public const string Ekle = "Satis.Ekle";
        public const string Guncelle = "Satis.Guncelle";
        public const string Sil = "Satis.Sil";
        /// <summary>Satış belgesi oluşturma (Ekle ile eşdeğer; API'de tercih edilen kod).</summary>
        public const string Olustur = "Satis.Olustur";
    }

    public static class Alis
    {
        public const string Goruntule = "Alis.Goruntule";
        public const string Ekle = "Alis.Ekle";
        public const string Guncelle = "Alis.Guncelle";
        public const string Sil = "Alis.Sil";
        public const string Olustur = "Alis.Olustur";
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

    /// <summary>V1 ERP modül adları (Yetki + Lisans eşlemesi).</summary>
    public static readonly string[] ErpModuller =
    [
        "Cari", "Stok", "Alis", "Satis", "Kasa", "Rapor", "Urun", "Tamir", "Dashboard", "Ayarlar"
    ];

    /// <summary>Temel ERP yetki kataloğu (dokümantasyon / test / seed doğrulama).</summary>
    public static IReadOnlyList<string> ErpYetkiKatalogu { get; } =
    [
        Cari.Goruntule, Cari.Ekle, Cari.Guncelle, Cari.Sil,
        Cari.PasifYap, Cari.HareketGoruntule, Cari.HareketEkle, Cari.HareketDuzenle,
        Stok.Goruntule, Stok.Ekle, Stok.Guncelle, Stok.Sil, Stok.Hareket, Stok.Giris, Stok.Cikis,
        Urun.Goruntule, Urun.Ekle, Urun.Guncelle, Urun.Sil, Urun.PasifYap,
        Tamir.Goruntule, Tamir.Ekle, Tamir.Guncelle, Tamir.Sil, Tamir.DurumGuncelle, Tamir.TeslimEt,
        Alis.Goruntule, Alis.Ekle, Alis.Guncelle, Alis.Sil, Alis.Olustur,
        Satis.Goruntule, Satis.Ekle, Satis.Guncelle, Satis.Sil, Satis.Olustur,
        Kasa.Goruntule, Kasa.Ekle, Kasa.Guncelle, Kasa.Sil,
        Rapor.Goruntule
    ];

    /// <summary>Sayfa (RolSayfaYetki) → JWT claim listesi (V1 + legacy).</summary>
    public static IEnumerable<string> SayfadanUret(string sayfaKodu, bool gorebilirMi, bool degistirebilirMi)
    {
        var modul = SayfaModulAdi(sayfaKodu);
        var sayfa = sayfaKodu.Trim().ToUpperInvariant();

        if (gorebilirMi)
        {
            yield return $"{modul}.Goruntule";
            yield return $"{sayfa}_GORUNTULE";
            if (sayfa == "CARI")
            {
                yield return Cari.HareketGoruntule;
            }
        }

        if (degistirebilirMi)
        {
            yield return $"{modul}.Ekle";
            yield return $"{modul}.Guncelle";
            yield return $"{modul}.Sil";
            yield return $"{sayfa}_DUZENLE";

            if (sayfa == "STOK")
            {
                yield return Stok.Hareket;
                yield return Stok.Giris;
                yield return Stok.Cikis;
            }

            if (sayfa == "CARI")
            {
                yield return Cari.PasifYap;
                yield return Cari.HareketEkle;
                yield return Cari.HareketDuzenle;
            }

            if (sayfa == "URUN")
            {
                yield return Urun.PasifYap;
            }

            if (sayfa == "TAMIR")
            {
                yield return Tamir.DurumGuncelle;
                yield return Tamir.TeslimEt;
            }

            if (sayfa is "SATIS" or "ALIS")
            {
                yield return $"{modul}.Olustur";
            }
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
            else if (aksiyon is "Ekle" or "Guncelle" or "Sil" or "Hareket" or "Giris" or "Cikis" or "Olustur"
                     or "PasifYap" or "HareketGoruntule" or "HareketEkle" or "HareketDuzenle"
                     or "DurumGuncelle" or "TeslimEt")
            {
                yield return $"{sayfa}_DUZENLE";
                yield return $"{modul}.Ekle";
                yield return $"{modul}.Guncelle";
                yield return $"{modul}.Sil";
                if (modul.Equals("Stok", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Stok.Hareket;
                    yield return Stok.Giris;
                    yield return Stok.Cikis;
                }

                if (modul.Equals("Cari", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Cari.PasifYap;
                    yield return Cari.HareketGoruntule;
                    yield return Cari.HareketEkle;
                    yield return Cari.HareketDuzenle;
                    if (aksiyon.Equals("HareketGoruntule", StringComparison.OrdinalIgnoreCase))
                    {
                        yield return Cari.Goruntule;
                        yield return $"{sayfa}_GORUNTULE";
                    }
                }

                if (modul.Equals("Urun", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Urun.PasifYap;
                }

                if (modul.Equals("Tamir", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Tamir.DurumGuncelle;
                    yield return Tamir.TeslimEt;
                }

                if (modul.Equals("Satis", StringComparison.OrdinalIgnoreCase) ||
                    modul.Equals("Alis", StringComparison.OrdinalIgnoreCase))
                {
                    yield return $"{modul}.Olustur";
                }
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
            if (sayfa.Equals("STOK", StringComparison.OrdinalIgnoreCase))
            {
                yield return Stok.Hareket;
            }

            if (sayfa is "SATIS" or "ALIS")
            {
                yield return $"{modul}.Olustur";
            }
        }
    }

    /// <summary>Yetki kodundan ERP/lisans modül adını çıkarır (Cari.Ekle → Cari).</summary>
    public static string? ModulAdiAl(string? yetkiKodu)
    {
        if (string.IsNullOrWhiteSpace(yetkiKodu))
        {
            return null;
        }

        var kod = yetkiKodu.Trim();
        var nokta = kod.IndexOf('.');
        if (nokta > 0)
        {
            return kod[..nokta];
        }

        if (kod.EndsWith("_GORUNTULE", StringComparison.OrdinalIgnoreCase))
        {
            return SayfaModulAdi(kod[..^"_GORUNTULE".Length]);
        }

        if (kod.EndsWith("_DUZENLE", StringComparison.OrdinalIgnoreCase))
        {
            return SayfaModulAdi(kod[..^"_DUZENLE".Length]);
        }

        return null;
    }

    public static string SayfaModulAdi(string sayfaKodu)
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
            "TAMIR" => "Tamir",
            "SATIS" => "Satis",
            "ALIS" => "Alis",
            "KASA" => "Kasa",
            "RAPOR" => "Rapor",
            "DASHBOARD" => "Dashboard",
            "AYARLAR" => "Ayarlar",
            _ => char.ToUpperInvariant(temiz[0]) + temiz[1..].ToLowerInvariant()
        };
    }

    public static string ModulSayfaKodu(string modul)
    {
        return modul.Trim().ToUpperInvariant() switch
        {
            "CARI" => "CARI",
            "STOK" => "STOK",
            "URUN" => "URUN",
            "TAMIR" => "TAMIR",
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
