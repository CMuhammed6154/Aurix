using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — fiyat listesine özel ürün fiyatı (C7 §5). Bir listede bir ürün için en fazla
/// bir satır bulunur (tekil kısıt repository seviyesinde korunur); satırdaki üç alandan
/// (SabitSatisFiyati / KarOrani / KarTutari) tam olarak biri set edilmiş olmalıdır — hangisi
/// doluysa fiyatlandırma yöntemi ona göre belirlenir (merkezi motora o tip ile devredilir).
/// IscilikTutari bağımsız bir override'dır (işçilik politikası) ve üçüyle birlikte kullanılabilir.
/// </summary>
public class FiyatListesiUrun
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int FiyatListesiId { get; set; }
    public int UrunId { get; set; }
    public decimal? SabitSatisFiyati { get; set; }
    public decimal? KarOrani { get; set; }
    public decimal? KarTutari { get; set; }
    /// <summary>İşçilik politikası — set edilmişse ürünün kendi işçilik tutarı yerine bu kullanılır.</summary>
    public decimal? IscilikTutari { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static FiyatListesiUrun Olustur(
        int firmaId,
        int fiyatListesiId,
        int urunId,
        decimal? sabitSatisFiyati,
        decimal? karOrani,
        decimal? karTutari,
        decimal? iscilikTutari,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi)
    {
        Dogrula(firmaId, fiyatListesiId, urunId, sabitSatisFiyati, karOrani, karTutari, iscilikTutari, baslangicTarihi, bitisTarihi);

        return new FiyatListesiUrun
        {
            FirmaId = firmaId,
            FiyatListesiId = fiyatListesiId,
            UrunId = urunId,
            SabitSatisFiyati = sabitSatisFiyati,
            KarOrani = karOrani,
            KarTutari = karTutari,
            IscilikTutari = iscilikTutari,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(
        decimal? sabitSatisFiyati,
        decimal? karOrani,
        decimal? karTutari,
        decimal? iscilikTutari,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi)
    {
        Dogrula(FirmaId, FiyatListesiId, UrunId, sabitSatisFiyati, karOrani, karTutari, iscilikTutari, baslangicTarihi, bitisTarihi);

        SabitSatisFiyati = sabitSatisFiyati;
        KarOrani = karOrani;
        KarTutari = karTutari;
        IscilikTutari = iscilikTutari;
        BaslangicTarihi = baslangicTarihi;
        BitisTarihi = bitisTarihi;
    }

    public void PasifeAl() => AktifMi = false;
    public void AktifeAl() => AktifMi = true;

    public bool GecerliMi(DateTime tarih)
    {
        var gun = tarih.Date;
        if (BaslangicTarihi is { } b && gun < b.Date) return false;
        if (BitisTarihi is { } s && gun > s.Date) return false;
        return true;
    }

    /// <summary>Sabit/MaliyetYuzdeKar/MaliyetSabitKar'dan hangisi dolu ise onu, değer ile birlikte döner.</summary>
    public (string Yontem, decimal Deger)? YontemVeDeger()
    {
        if (SabitSatisFiyati is { } sabit) return (FiyatListesiYontemleri.Sabit, sabit);
        if (KarOrani is { } oran) return (FiyatListesiYontemleri.MaliyetYuzdeKar, oran);
        if (KarTutari is { } tutar) return (FiyatListesiYontemleri.MaliyetSabitKar, tutar);
        return null;
    }

    private static void Dogrula(
        int firmaId, int fiyatListesiId, int urunId,
        decimal? sabitSatisFiyati, decimal? karOrani, decimal? karTutari, decimal? iscilikTutari,
        DateTime? baslangicTarihi, DateTime? bitisTarihi)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (fiyatListesiId <= 0)
        {
            throw new DomainDogrulamaException("Fiyat listesi kimliği geçersiz.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün kimliği geçersiz.");
        }

        var doluSayisi = new[] { sabitSatisFiyati, karOrani, karTutari }.Count(v => v.HasValue);
        if (doluSayisi == 0)
        {
            throw new DomainDogrulamaException(
                "Sabit satış fiyatı, kâr oranı veya kâr tutarından biri girilmelidir.");
        }

        if (doluSayisi > 1)
        {
            throw new DomainKuralIhlaliException(
                "Sabit satış fiyatı, kâr oranı ve kâr tutarından yalnızca biri girilebilir.");
        }

        if (sabitSatisFiyati is < 0)
        {
            throw new DomainDogrulamaException("Sabit satış fiyatı negatif olamaz.");
        }

        if (karOrani is < 0)
        {
            throw new DomainDogrulamaException("Kâr oranı negatif olamaz.");
        }

        if (karTutari is < 0)
        {
            throw new DomainDogrulamaException("Kâr tutarı negatif olamaz.");
        }

        if (iscilikTutari is < 0)
        {
            throw new DomainDogrulamaException("İşçilik tutarı negatif olamaz.");
        }

        if (baslangicTarihi is { } b && bitisTarihi is { } s && b.Date > s.Date)
        {
            throw new DomainDogrulamaException("Başlangıç tarihi, bitiş tarihinden sonra olamaz.");
        }
    }
}
