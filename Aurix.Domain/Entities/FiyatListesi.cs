using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — fiyat listesi (C7). Firma bazında birden fazla bağımsız fiyat listesi; biri
/// varsayılan olarak işaretlenebilir (tekil kısıt repository seviyesinde korunur).
/// </summary>
public class FiyatListesi
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = "TRY";
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
    public bool VarsayilanMi { get; set; }
    /// <summary>Bkz. <see cref="FiyatListesiYontemleri"/> — bu listedeki ürün özel fiyatı olmayan tüm ürünlere uygulanır.</summary>
    public string FiyatlandirmaYontemi { get; set; } = FiyatListesiYontemleri.Sabit;
    /// <summary>Yönteme göre: Sabit→satış fiyatı, MaliyetYuzdeKar→kâr oranı (%), MaliyetSabitKar→kâr tutarı. Otomatik/Manuel için kullanılmaz.</summary>
    public decimal? FiyatlandirmaDegeri { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static FiyatListesi Olustur(
        int firmaId,
        string ad,
        string? aciklama = null,
        string? paraBirimi = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        bool varsayilanMi = false,
        string? fiyatlandirmaYontemi = null,
        decimal? fiyatlandirmaDegeri = null)
    {
        Dogrula(firmaId, ad, baslangicTarihi, bitisTarihi);
        var yontem = FiyatListesiYontemleri.Dogrula(fiyatlandirmaYontemi);
        DegerDogrula(yontem, fiyatlandirmaDegeri);

        return new FiyatListesi
        {
            FirmaId = firmaId,
            Ad = ad.Trim(),
            Aciklama = (aciklama ?? string.Empty).Trim(),
            ParaBirimi = string.IsNullOrWhiteSpace(paraBirimi) ? "TRY" : paraBirimi.Trim().ToUpperInvariant(),
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            AktifMi = true,
            VarsayilanMi = varsayilanMi,
            FiyatlandirmaYontemi = yontem,
            FiyatlandirmaDegeri = fiyatlandirmaDegeri,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(
        string ad,
        string? aciklama,
        string? paraBirimi,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi,
        bool varsayilanMi,
        string? fiyatlandirmaYontemi,
        decimal? fiyatlandirmaDegeri)
    {
        Dogrula(FirmaId, ad, baslangicTarihi, bitisTarihi);
        var yontem = FiyatListesiYontemleri.Dogrula(fiyatlandirmaYontemi);
        DegerDogrula(yontem, fiyatlandirmaDegeri);

        Ad = ad.Trim();
        Aciklama = (aciklama ?? string.Empty).Trim();
        ParaBirimi = string.IsNullOrWhiteSpace(paraBirimi) ? "TRY" : paraBirimi.Trim().ToUpperInvariant();
        BaslangicTarihi = baslangicTarihi;
        BitisTarihi = bitisTarihi;
        VarsayilanMi = varsayilanMi;
        FiyatlandirmaYontemi = yontem;
        FiyatlandirmaDegeri = fiyatlandirmaDegeri;
    }

    public void PasifeAl() => AktifMi = false;
    public void AktifeAl() => AktifMi = true;

    /// <summary>Belirtilen tarihte (tarih kısmı) geçerlilik aralığında mı — C7 §10 sunucu tarafı kontrol.</summary>
    public bool GecerliMi(DateTime tarih)
    {
        var gun = tarih.Date;
        if (BaslangicTarihi is { } b && gun < b.Date) return false;
        if (BitisTarihi is { } s && gun > s.Date) return false;
        return true;
    }

    private static void Dogrula(int firmaId, string ad, DateTime? baslangicTarihi, DateTime? bitisTarihi)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Fiyat listesi adı zorunludur.");
        }

        if (baslangicTarihi is { } b && bitisTarihi is { } s && b.Date > s.Date)
        {
            throw new DomainDogrulamaException("Başlangıç tarihi, bitiş tarihinden sonra olamaz.");
        }
    }

    private static void DegerDogrula(string yontem, decimal? deger)
    {
        if (yontem is FiyatListesiYontemleri.Otomatik or FiyatListesiYontemleri.Manuel)
        {
            return;
        }

        if (deger is null)
        {
            throw new DomainDogrulamaException("Seçilen fiyatlandırma yöntemi için değer girilmelidir.");
        }

        if (yontem == FiyatListesiYontemleri.Sabit && deger < 0)
        {
            throw new DomainDogrulamaException("Sabit fiyat negatif olamaz.");
        }

        if (yontem is FiyatListesiYontemleri.MaliyetYuzdeKar or FiyatListesiYontemleri.MaliyetSabitKar && deger < 0)
        {
            throw new DomainDogrulamaException("Kâr oranı/tutarı negatif olamaz.");
        }
    }
}
