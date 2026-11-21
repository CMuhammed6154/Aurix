using System.Text.RegularExpressions;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>Cari kartı (firma bazlı) iş kuralları.</summary>
public static class CariKurallari
{
    public const string CariNoOnEk = "CR";
    public const int CariNoMaxUzunluk = 20;
    public const int AdSoyadMaxUzunluk = 150;
    public const int FirmaAdiMaxUzunluk = 250;
    public const int UnvanMaxUzunluk = 250;
    public const int KisaAdiMaxUzunluk = 100;
    public const int VergiNoMaxUzunluk = 50;
    public const int TcKimlikNoUzunluk = 11;
    public const int VadeGunMax = 3650;

    public static void CariNoDogrula(string? cariNo)
    {
        if (string.IsNullOrWhiteSpace(cariNo))
        {
            throw new DomainDogrulamaException("Cari numarası zorunludur.");
        }

        var no = cariNo.Trim();
        if (no.Length > CariNoMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Cari numarası en fazla {CariNoMaxUzunluk} karakter olabilir.");
        }
    }

    /// <summary>CR000001 biçiminde cari numarası üretir.</summary>
    public static string CariNoBicimle(int sira)
    {
        if (sira <= 0)
        {
            throw new DomainDogrulamaException("Cari numara sırası geçersiz.");
        }

        return $"{CariNoOnEk}{sira:D6}";
    }

    public static void AdSoyadDogrula(string? adSoyad, bool zorunluMu)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            if (zorunluMu)
            {
                throw new DomainDogrulamaException("Şahıs tipi için ad soyad zorunludur.");
            }

            return;
        }

        if (adSoyad.Trim().Length > AdSoyadMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Ad soyad en fazla {AdSoyadMaxUzunluk} karakter olabilir.");
        }
    }

    public static void FirmaAdiDogrula(string? firmaAdi, bool zorunluMu)
    {
        if (string.IsNullOrWhiteSpace(firmaAdi))
        {
            if (zorunluMu)
            {
                throw new DomainDogrulamaException("Firma tipi için firma adı zorunludur.");
            }

            return;
        }

        if (firmaAdi.Trim().Length > FirmaAdiMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Firma adı en fazla {FirmaAdiMaxUzunluk} karakter olabilir.");
        }
    }

    public static void UnvanDogrula(string? unvan)
    {
        if (string.IsNullOrWhiteSpace(unvan))
        {
            return;
        }

        if (unvan.Trim().Length > UnvanMaxUzunluk)
        {
            throw new DomainDogrulamaException(
                $"Cari ünvanı en fazla {UnvanMaxUzunluk} karakter olabilir.");
        }
    }

    public static void CariTipiDogrula(string? cariTipi) =>
        _ = CariTipi.Olustur(cariTipi);

    /// <summary>
    /// Tip'e göre kimlik alanlarını doğrular.
    /// Kişi → AdSoyad zorunlu; Firma → FirmaAdi zorunlu; Unvan opsiyonel.
    /// </summary>
    public static void TemelAlanlariDogrula(
        string? cariTipi,
        string? adSoyad,
        string? firmaAdi,
        string? unvan)
    {
        var tip = CariTipi.Olustur(cariTipi);
        AdSoyadDogrula(adSoyad, zorunluMu: tip.KisiMi);
        FirmaAdiDogrula(firmaAdi, zorunluMu: tip.FirmaMi);
        UnvanDogrula(unvan);
    }

    /// <summary>
    /// Vergi / TCKN format kontrolü. Firma için VergiNo zorunlu değil (ileride sıkılaştırılabilir).
    /// </summary>
    public static void KimlikAlanlariniDogrula(
        string? cariTipi,
        string? vergiNumarasi,
        string? tcKimlikNo)
    {
        var tip = CariTipi.Olustur(cariTipi);

        if (!string.IsNullOrWhiteSpace(vergiNumarasi))
        {
            var vn = vergiNumarasi.Trim();
            if (vn.Length > VergiNoMaxUzunluk)
            {
                throw new DomainDogrulamaException(
                    $"Vergi numarası en fazla {VergiNoMaxUzunluk} karakter olabilir.");
            }

            if (!Regex.IsMatch(vn, @"^\d{10,11}$"))
            {
                throw new DomainDogrulamaException(
                    "Vergi numarası 10 veya 11 haneli rakam olmalıdır.");
            }
        }

        if (!string.IsNullOrWhiteSpace(tcKimlikNo))
        {
            if (!tip.KisiMi)
            {
                throw new DomainDogrulamaException(
                    "TC kimlik numarası yalnızca kişi tipi carilerde kullanılabilir.");
            }

            var tc = tcKimlikNo.Trim();
            if (tc.Length != TcKimlikNoUzunluk || !Regex.IsMatch(tc, @"^\d{11}$"))
            {
                throw new DomainDogrulamaException(
                    "TC kimlik numarası 11 haneli rakam olmalıdır.");
            }
        }
    }

    public static void TicariAlanlariDogrula(decimal? riskLimiti, int? vadeGun, decimal? ozelIndirimOrani = null)
    {
        if (riskLimiti is < 0)
        {
            throw new DomainDogrulamaException("Risk limiti negatif olamaz.");
        }

        if (vadeGun is < 0 or > VadeGunMax)
        {
            throw new DomainDogrulamaException(
                $"Vade gün 0–{VadeGunMax} aralığında olmalıdır.");
        }

        if (ozelIndirimOrani is < 0 or > 100)
        {
            throw new DomainDogrulamaException("Özel indirim oranı 0-100 aralığında olmalıdır.");
        }
    }

    public static void FirmaUyumuDogrula(Cari cari, int calismaFirmaId)
    {
        ArgumentNullException.ThrowIfNull(cari);
        ErpKayitKurallari.FirmaUyumuDogrula(cari, calismaFirmaId);
    }

    public static void IslemIcinAktifOlmali(Cari cari) =>
        AktiflikKurallari.IslemIcinAktifOlmali(cari, "Cari");

    /// <summary>
    /// Cari hareket, satış, alış, kasa veya tamir kaydı olan cari fiziksel silinemez.
    /// </summary>
    public static void SilinebilirOlmali(bool kullanimVarMi)
    {
        if (kullanimVarMi)
        {
            throw new DomainKuralIhlaliException(
                "Bu cari ticari işlemlerde kullanıldığı için silinemez. Cariyi pasif hale getirebilirsiniz.");
        }
    }
}
