using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — ürün kartı (kuyumcu ERP).
/// Firma bazlıdır; şubeye ait değildir. UrunNo sistem tarafından üretilir.
/// Muhasebe entegrasyon alanları hazırdır. Şube stok bakiyesi <c>Stok</c> tablosunda UrunId ile tutulur.
/// </summary>
public class Urun : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    /// <summary>Sistem üretimi — örn. UR000001. Kullanıcı değiştirmez.</summary>
    public string UrunNo { get; set; } = string.Empty;
    public string UrunAdi { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="UrunTipleri"/>.</summary>
    public string UrunTipi { get; set; } = UrunTipleri.Taki;

    public int? UrunGrubuId { get; set; }
    public int? MarkaId { get; set; }
    public int? BirimId { get; set; }
    public int? MadenId { get; set; }
    public int? AyarId { get; set; }

    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public string IscilikTuru { get; set; } = string.Empty;
    public decimal? IscilikTutari { get; set; }

    public string Aciklama { get; set; } = string.Empty;

    public string MuhasebeKodu { get; set; } = string.Empty;
    public string DisSistemId { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="UrunEntegrasyonDurumlari"/>.</summary>
    public string EntegrasyonDurumu { get; set; } = UrunEntegrasyonDurumlari.Eslesmedi;

    public bool AktifMi { get; set; } = true;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    public UrunTipi Tip => ValueObjects.UrunTipi.Olustur(UrunTipi);

    /// <summary>Yeni ürün kartı. UrunNo servis/repository tarafından atanır.</summary>
    public static Urun Olustur(
        int firmaId,
        string urunNo,
        string urunAdi,
        string urunTipi,
        int olusturanKullaniciId,
        int? urunGrubuId = null,
        int? markaId = null,
        int? birimId = null,
        int? madenId = null,
        int? ayarId = null,
        int? ayarMadenId = null,
        decimal? gram = null,
        decimal? hasGram = null,
        string? iscilikTuru = null,
        decimal? iscilikTutari = null,
        string? aciklama = null,
        string? muhasebeKodu = null,
        string? disSistemId = null,
        string? entegrasyonDurumu = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (olusturanKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Oluşturan kullanıcı kimliği geçersiz.");
        }

        UrunKurallari.UrunNoDogrula(urunNo);
        UrunKurallari.UrunAdiDogrula(urunAdi);
        var tip = ValueObjects.UrunTipi.Olustur(urunTipi);

        var iscilik = (iscilikTuru ?? string.Empty).Trim();
        UrunKurallari.TipIcinAlanlariNormalizeEt(
            tip,
            ref madenId,
            ref ayarId,
            ref gram,
            ref hasGram,
            ref iscilik,
            ref iscilikTutari);

        UrunKurallari.GramHasIscilikDogrula(gram, hasGram, iscilikTutari, iscilik);
        UrunKurallari.MadenAyarUyumuDogrula(madenId, ayarId, ayarMadenId);
        PozitifIdDogrula(urunGrubuId, "Ürün grubu");
        PozitifIdDogrula(markaId, "Marka");
        PozitifIdDogrula(birimId, "Birim");
        PozitifIdDogrula(madenId, "Maden");
        PozitifIdDogrula(ayarId, "Ayar");

        return new Urun
        {
            FirmaId = firmaId,
            UrunNo = urunNo.Trim(),
            UrunAdi = urunAdi.Trim(),
            UrunTipi = tip.Deger,
            UrunGrubuId = urunGrubuId,
            MarkaId = markaId,
            BirimId = birimId,
            MadenId = madenId,
            AyarId = ayarId,
            Gram = gram,
            HasGram = hasGram,
            IscilikTuru = iscilik,
            IscilikTutari = iscilikTutari,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            MuhasebeKodu = (muhasebeKodu ?? string.Empty).Trim(),
            DisSistemId = (disSistemId ?? string.Empty).Trim(),
            EntegrasyonDurumu = UrunEntegrasyonDurumlari.Dogrula(entegrasyonDurumu),
            AktifMi = true,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    /// <summary>Kart bilgilerini günceller. UrunNo değiştirilemez.</summary>
    public void BilgileriGuncelle(
        string urunAdi,
        string urunTipi,
        int guncelleyenKullaniciId,
        int? urunGrubuId = null,
        int? markaId = null,
        int? birimId = null,
        int? madenId = null,
        int? ayarId = null,
        int? ayarMadenId = null,
        decimal? gram = null,
        decimal? hasGram = null,
        string? iscilikTuru = null,
        decimal? iscilikTutari = null,
        string? aciklama = null,
        string? muhasebeKodu = null,
        string? disSistemId = null,
        string? entegrasyonDurumu = null)
    {
        UrunKurallari.IslemIcinAktifOlmali(this);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        UrunKurallari.UrunAdiDogrula(urunAdi);
        var tip = ValueObjects.UrunTipi.Olustur(urunTipi);

        var iscilik = (iscilikTuru ?? string.Empty).Trim();
        UrunKurallari.TipIcinAlanlariNormalizeEt(
            tip,
            ref madenId,
            ref ayarId,
            ref gram,
            ref hasGram,
            ref iscilik,
            ref iscilikTutari);

        UrunKurallari.GramHasIscilikDogrula(gram, hasGram, iscilikTutari, iscilik);
        UrunKurallari.MadenAyarUyumuDogrula(madenId, ayarId, ayarMadenId);
        PozitifIdDogrula(urunGrubuId, "Ürün grubu");
        PozitifIdDogrula(markaId, "Marka");
        PozitifIdDogrula(birimId, "Birim");
        PozitifIdDogrula(madenId, "Maden");
        PozitifIdDogrula(ayarId, "Ayar");

        UrunAdi = urunAdi.Trim();
        UrunTipi = tip.Deger;
        UrunGrubuId = urunGrubuId;
        MarkaId = markaId;
        BirimId = birimId;
        MadenId = madenId;
        AyarId = ayarId;
        Gram = gram;
        HasGram = hasGram;
        IscilikTuru = iscilik;
        IscilikTutari = iscilikTutari;
        Aciklama = (aciklama ?? string.Empty).Trim();
        MuhasebeKodu = (muhasebeKodu ?? string.Empty).Trim();
        DisSistemId = (disSistemId ?? string.Empty).Trim();
        EntegrasyonDurumu = UrunEntegrasyonDurumlari.Dogrula(entegrasyonDurumu);
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void PasifeAl(int guncelleyenKullaniciId)
    {
        if (!AktifMi)
        {
            return;
        }

        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        AktifMi = false;
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void AktifeAl(int guncelleyenKullaniciId)
    {
        if (AktifMi)
        {
            return;
        }

        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        AktifMi = true;
        GuncelleyenKullaniciId = guncelleyenKullaniciId;
        GuncellemeTarihi = DateTime.UtcNow;
    }

    public void FirmaUyumuDogrula(int calismaFirmaId) =>
        UrunKurallari.FirmaUyumuDogrula(this, calismaFirmaId);

    private static void PozitifIdDogrula(int? id, string alanAdi)
    {
        if (id is <= 0)
        {
            throw new DomainDogrulamaException($"{alanAdi} kimliği geçersiz.");
        }
    }
}
