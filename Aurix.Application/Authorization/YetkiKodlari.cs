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
        /// <summary>Şubeler arası transfer.</summary>
        public const string Transfer = "Stok.Transfer";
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
        /// <summary>Tamamlanmış satışı iptal (stok/kasa ters hareket).</summary>
        public const string Iptal = "Satis.Iptal";
    }

    public static class Alis
    {
        public const string Goruntule = "Alis.Goruntule";
        public const string Ekle = "Alis.Ekle";
        public const string Guncelle = "Alis.Guncelle";
        public const string Sil = "Alis.Sil";
        public const string Olustur = "Alis.Olustur";
        /// <summary>Tamamlanmış alışı iptal (stok/kasa ters hareket).</summary>
        public const string Iptal = "Alis.Iptal";
    }

    public static class Kasa
    {
        public const string Goruntule = "Kasa.Goruntule";
        public const string Ekle = "Kasa.Ekle";
        public const string Guncelle = "Kasa.Guncelle";
        public const string Sil = "Kasa.Sil";
        /// <summary>Kasa hareket geçmişi görüntüleme.</summary>
        public const string HareketGoruntule = "Kasa.HareketGoruntule";
        /// <summary>Kasa giriş/çıkış/tahsilat/ödeme hareketi.</summary>
        public const string Hareket = "Kasa.Hareket";
        /// <summary>Kasalar arası transfer.</summary>
        public const string Transfer = "Kasa.Transfer";
    }

    public static class Banka
    {
        public const string Goruntule = "Banka.Goruntule";
        public const string Ekle = "Banka.Ekle";
        public const string Guncelle = "Banka.Guncelle";
        public const string Sil = "Banka.Sil";
        /// <summary>Banka hesabı hareket geçmişi görüntüleme.</summary>
        public const string HareketGoruntule = "Banka.HareketGoruntule";
        /// <summary>Gelen/giden havale, tahsilat, ödeme, açılış, düzeltme hareketi.</summary>
        public const string Hareket = "Banka.Hareket";
        /// <summary>Banka hesapları arası transfer.</summary>
        public const string Transfer = "Banka.Transfer";
    }

    public static class Kur
    {
        public const string Goruntule = "Kur.Goruntule";
        public const string Ekle = "Kur.Ekle";
        public const string Guncelle = "Kur.Guncelle";
        public const string Sil = "Kur.Sil";
        /// <summary>Kur geçmişi listesi.</summary>
        public const string GecmisGoruntule = "Kur.GecmisGoruntule";
    }

    public static class Rapor
    {
        public const string Goruntule = "Rapor.Goruntule";
        public const string Satis = "Rapor.Satis";
        public const string Alis = "Rapor.Alis";
        public const string Kasa = "Rapor.Kasa";
        public const string Stok = "Rapor.Stok";
        public const string Cari = "Rapor.Cari";
        public const string Urun = "Rapor.Urun";
        public const string Tamir = "Rapor.Tamir";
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
        "Cari", "Stok", "Alis", "Satis", "Kasa", "Banka", "Kur", "Rapor", "Urun", "Tamir", "Dashboard", "Ayarlar"
    ];

    /// <summary>Temel ERP yetki kataloğu (dokümantasyon / test / seed doğrulama).</summary>
    public static IReadOnlyList<string> ErpYetkiKatalogu { get; } =
    [
        Cari.Goruntule, Cari.Ekle, Cari.Guncelle, Cari.Sil,
        Cari.PasifYap, Cari.HareketGoruntule, Cari.HareketEkle, Cari.HareketDuzenle,
        Stok.Goruntule, Stok.Ekle, Stok.Guncelle, Stok.Sil, Stok.Hareket, Stok.Giris, Stok.Cikis, Stok.Transfer,
        Urun.Goruntule, Urun.Ekle, Urun.Guncelle, Urun.Sil, Urun.PasifYap,
        Tamir.Goruntule, Tamir.Ekle, Tamir.Guncelle, Tamir.Sil, Tamir.DurumGuncelle, Tamir.TeslimEt,
        Alis.Goruntule, Alis.Ekle, Alis.Guncelle, Alis.Sil, Alis.Olustur, Alis.Iptal,
        Satis.Goruntule, Satis.Ekle, Satis.Guncelle, Satis.Sil, Satis.Olustur, Satis.Iptal,
        Kasa.Goruntule, Kasa.Ekle, Kasa.Guncelle, Kasa.Sil,
        Kasa.HareketGoruntule, Kasa.Hareket, Kasa.Transfer,
        Banka.Goruntule, Banka.Ekle, Banka.Guncelle, Banka.Sil,
        Banka.HareketGoruntule, Banka.Hareket, Banka.Transfer,
        Kur.Goruntule, Kur.Ekle, Kur.Guncelle, Kur.Sil, Kur.GecmisGoruntule,
        Rapor.Goruntule, Rapor.Satis, Rapor.Alis, Rapor.Kasa, Rapor.Stok, Rapor.Cari, Rapor.Urun, Rapor.Tamir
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

            if (sayfa == "KASA")
            {
                yield return Kasa.HareketGoruntule;
            }

            if (sayfa == "BANKA")
            {
                yield return Banka.HareketGoruntule;
            }

            if (sayfa == "KUR")
            {
                yield return Kur.GecmisGoruntule;
            }

            if (sayfa == "RAPOR")
            {
                yield return Rapor.Satis;
                yield return Rapor.Alis;
                yield return Rapor.Kasa;
                yield return Rapor.Stok;
                yield return Rapor.Cari;
                yield return Rapor.Urun;
                yield return Rapor.Tamir;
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
                yield return Stok.Transfer;
            }

            if (sayfa == "KASA")
            {
                yield return Kasa.Hareket;
                yield return Kasa.Transfer;
            }

            if (sayfa == "BANKA")
            {
                yield return Banka.Hareket;
                yield return Banka.Transfer;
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

            if (sayfa == "SATIS")
            {
                yield return Satis.Iptal;
            }

            if (sayfa == "ALIS")
            {
                yield return Alis.Iptal;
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
                if (modul.Equals("Rapor", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Rapor.Satis;
                    yield return Rapor.Alis;
                    yield return Rapor.Kasa;
                    yield return Rapor.Stok;
                    yield return Rapor.Cari;
                    yield return Rapor.Urun;
                    yield return Rapor.Tamir;
                }
            }
            else if (modul.Equals("Rapor", StringComparison.OrdinalIgnoreCase) &&
                     aksiyon is "Satis" or "Alis" or "Kasa" or "Stok" or "Cari" or "Urun" or "Tamir")
            {
                yield return Rapor.Goruntule;
                yield return "RAPOR_GORUNTULE";
            }
            else if (aksiyon is "Ekle" or "Guncelle" or "Sil" or "Hareket" or "Giris" or "Cikis" or "Transfer" or "Olustur"
                     or "PasifYap" or "HareketGoruntule" or "HareketEkle" or "HareketDuzenle"
                     or "DurumGuncelle" or "TeslimEt" or "Iptal" or "GecmisGoruntule")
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
                    yield return Stok.Transfer;
                }

                if (modul.Equals("Kasa", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Kasa.Hareket;
                    yield return Kasa.Transfer;
                    yield return Kasa.HareketGoruntule;
                    if (aksiyon.Equals("HareketGoruntule", StringComparison.OrdinalIgnoreCase))
                    {
                        yield return Kasa.Goruntule;
                        yield return $"{sayfa}_GORUNTULE";
                    }
                }

                if (modul.Equals("Banka", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Banka.Hareket;
                    yield return Banka.Transfer;
                    yield return Banka.HareketGoruntule;
                    if (aksiyon.Equals("HareketGoruntule", StringComparison.OrdinalIgnoreCase))
                    {
                        yield return Banka.Goruntule;
                        yield return $"{sayfa}_GORUNTULE";
                    }
                }

                if (modul.Equals("Kur", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Kur.GecmisGoruntule;
                    if (aksiyon.Equals("GecmisGoruntule", StringComparison.OrdinalIgnoreCase))
                    {
                        yield return Kur.Goruntule;
                        yield return $"{sayfa}_GORUNTULE";
                    }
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

                if (modul.Equals("Satis", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Satis.Iptal;
                }

                if (modul.Equals("Alis", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Alis.Iptal;
                }
            }

            yield break;
        }

        if (kod.EndsWith("_GORUNTULE", StringComparison.OrdinalIgnoreCase))
        {
            var sayfa = kod[..^"_GORUNTULE".Length];
            yield return $"{SayfaModulAdi(sayfa)}.Goruntule";
            if (sayfa.Equals("KUR", StringComparison.OrdinalIgnoreCase))
            {
                yield return Kur.GecmisGoruntule;
            }

            if (sayfa.Equals("BANKA", StringComparison.OrdinalIgnoreCase))
            {
                yield return Banka.HareketGoruntule;
            }

            if (sayfa.Equals("RAPOR", StringComparison.OrdinalIgnoreCase))
            {
                yield return Rapor.Satis;
                yield return Rapor.Alis;
                yield return Rapor.Kasa;
                yield return Rapor.Stok;
                yield return Rapor.Cari;
                yield return Rapor.Urun;
                yield return Rapor.Tamir;
            }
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

            if (sayfa.Equals("KASA", StringComparison.OrdinalIgnoreCase))
            {
                yield return Kasa.Hareket;
                yield return Kasa.Transfer;
                yield return Kasa.HareketGoruntule;
            }

            if (sayfa.Equals("BANKA", StringComparison.OrdinalIgnoreCase))
            {
                yield return Banka.Hareket;
                yield return Banka.Transfer;
                yield return Banka.HareketGoruntule;
            }

            if (sayfa.Equals("KUR", StringComparison.OrdinalIgnoreCase))
            {
                yield return Kur.GecmisGoruntule;
            }

            if (sayfa is "SATIS" or "ALIS")
            {
                yield return $"{modul}.Olustur";
            }

            if (sayfa.Equals("SATIS", StringComparison.OrdinalIgnoreCase))
            {
                yield return Satis.Iptal;
            }

            if (sayfa.Equals("ALIS", StringComparison.OrdinalIgnoreCase))
            {
                yield return Alis.Iptal;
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
            "BANKA" => "Banka",
            "KUR" => "Kur",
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
            "BANKA" => "BANKA",
            "KUR" => "KUR",
            "RAPOR" => "RAPOR",
            "DASHBOARD" => "DASHBOARD",
            "AYARLAR" => "AYARLAR",
            _ => modul.ToUpperInvariant()
        };
    }
}
