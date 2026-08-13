using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — cari kartı (kişi / firma).
/// Firma bazlıdır; şubeye ait değildir. CariNo sistem tarafından üretilir.
/// Muhasebe entegrasyon alanları (MuhasebeKodu, DisSistemId, EntegrasyonDurumu) hazırdır.
/// </summary>
public class Cari : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    /// <summary>Sistem üretimi — örn. CR000001. Kullanıcı değiştirmez.</summary>
    public string CariNo { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="CariTipleri"/> (Kisi | Firma). Kimlik tipi.</summary>
    public string CariTipi { get; set; } = CariTipleri.Kisi;
    /// <summary>Ticari rol: müşteri. Tedarikçi ile birlikte seçilebilir; ikisi de false = Diğer.</summary>
    public bool MusteriMi { get; set; } = true;
    /// <summary>Ticari rol: tedarikçi.</summary>
    public bool TedarikciMi { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string FirmaAdi { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string KisaAdi { get; set; } = string.Empty;

    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public string TcKimlikNo { get; set; } = string.Empty;

    public string Telefon { get; set; } = string.Empty;
    public string Telefon2 { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WebSitesi { get; set; } = string.Empty;

    public string MuhasebeKodu { get; set; } = string.Empty;
    public string DisSistemId { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="CariEntegrasyonDurumlari"/>.</summary>
    public string EntegrasyonDurumu { get; set; } = CariEntegrasyonDurumlari.Eslesmedi;

    /// <summary>Firma tanımı <see cref="CariGrubu"/> Id; boş/null = grup seçilmemiş.</summary>
    public int? CariGrubuId { get; set; }
    public string OzelKod1 { get; set; } = string.Empty;
    public string OzelKod2 { get; set; } = string.Empty;
    public decimal? RiskLimiti { get; set; }
    public int? VadeGun { get; set; }

    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    public CariTipi Tip => ValueObjects.CariTipi.Olustur(CariTipi);

    /// <summary>Müşteri / Tedarikçi / Müşteri+Tedarikçi / Diğer.</summary>
    public string TicariRolEtiket
    {
        get
        {
            if (MusteriMi && TedarikciMi)
            {
                return "Müşteri / Tedarikçi";
            }

            if (MusteriMi)
            {
                return "Müşteri";
            }

            if (TedarikciMi)
            {
                return "Tedarikçi";
            }

            return "Diğer";
        }
    }

    /// <summary>
    /// Listelerde gösterilecek ad.
    /// Öncelik: KisaAdi → (Kişi: AdSoyad / Firma: FirmaAdi → Unvan) → CariNo.
    /// </summary>
    public string GorunenAd
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(KisaAdi))
            {
                return KisaAdi.Trim();
            }

            if (Tip.KisiMi)
            {
                return string.IsNullOrWhiteSpace(AdSoyad) ? CariNo : AdSoyad.Trim();
            }

            if (!string.IsNullOrWhiteSpace(FirmaAdi))
            {
                return FirmaAdi.Trim();
            }

            if (!string.IsNullOrWhiteSpace(Unvan))
            {
                return Unvan.Trim();
            }

            return CariNo;
        }
    }

    /// <summary>Yeni cari kartı. CariNo servis/repository tarafından atanır.</summary>
    public static Cari Olustur(
        int firmaId,
        string cariNo,
        string cariTipi,
        int olusturanKullaniciId,
        string? adSoyad = null,
        string? firmaAdi = null,
        string? unvan = null,
        string? kisaAdi = null,
        string? vergiDairesi = null,
        string? vergiNumarasi = null,
        string? tcKimlikNo = null,
        string? telefon = null,
        string? telefon2 = null,
        string? email = null,
        string? webSitesi = null,
        string? muhasebeKodu = null,
        string? disSistemId = null,
        string? entegrasyonDurumu = null,
        int? cariGrubuId = null,
        string? ozelKod1 = null,
        string? ozelKod2 = null,
        decimal? riskLimiti = null,
        int? vadeGun = null,
        string? aciklama = null,
        bool musteriMi = true,
        bool tedarikciMi = false)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (olusturanKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Oluşturan kullanıcı kimliği geçersiz.");
        }

        CariKurallari.CariNoDogrula(cariNo);
        var tip = ValueObjects.CariTipi.Olustur(cariTipi);
        CariKurallari.TemelAlanlariDogrula(tip.Deger, adSoyad, firmaAdi, unvan);
        CariKurallari.KimlikAlanlariniDogrula(tip.Deger, vergiNumarasi, tcKimlikNo);
        CariKurallari.TicariAlanlariDogrula(riskLimiti, vadeGun);

        return new Cari
        {
            FirmaId = firmaId,
            CariNo = cariNo.Trim(),
            CariTipi = tip.Deger,
            MusteriMi = musteriMi,
            TedarikciMi = tedarikciMi,
            AdSoyad = tip.KisiMi ? (adSoyad ?? string.Empty).Trim() : string.Empty,
            FirmaAdi = tip.FirmaMi ? (firmaAdi ?? string.Empty).Trim() : string.Empty,
            Unvan = tip.FirmaMi ? (unvan ?? string.Empty).Trim() : string.Empty,
            KisaAdi = (kisaAdi ?? string.Empty).Trim(),
            VergiDairesi = (vergiDairesi ?? string.Empty).Trim(),
            VergiNumarasi = tip.FirmaMi ? (vergiNumarasi ?? string.Empty).Trim() : string.Empty,
            TcKimlikNo = tip.KisiMi ? (tcKimlikNo ?? string.Empty).Trim() : string.Empty,
            Telefon = (telefon ?? string.Empty).Trim(),
            Telefon2 = (telefon2 ?? string.Empty).Trim(),
            Email = (email ?? string.Empty).Trim(),
            WebSitesi = (webSitesi ?? string.Empty).Trim(),
            MuhasebeKodu = (muhasebeKodu ?? string.Empty).Trim(),
            DisSistemId = (disSistemId ?? string.Empty).Trim(),
            EntegrasyonDurumu = CariEntegrasyonDurumlari.Dogrula(entegrasyonDurumu),
            CariGrubuId = cariGrubuId is > 0 ? cariGrubuId : null,
            OzelKod1 = (ozelKod1 ?? string.Empty).Trim(),
            OzelKod2 = (ozelKod2 ?? string.Empty).Trim(),
            RiskLimiti = riskLimiti,
            VadeGun = vadeGun,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            AktifMi = true,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    /// <summary>Kart bilgilerini günceller. CariNo değiştirilemez.</summary>
    public void BilgileriGuncelle(
        string cariTipi,
        int guncelleyenKullaniciId,
        string? adSoyad = null,
        string? firmaAdi = null,
        string? unvan = null,
        string? kisaAdi = null,
        string? vergiDairesi = null,
        string? vergiNumarasi = null,
        string? tcKimlikNo = null,
        string? telefon = null,
        string? telefon2 = null,
        string? email = null,
        string? webSitesi = null,
        string? muhasebeKodu = null,
        string? disSistemId = null,
        string? entegrasyonDurumu = null,
        int? cariGrubuId = null,
        string? ozelKod1 = null,
        string? ozelKod2 = null,
        decimal? riskLimiti = null,
        int? vadeGun = null,
        string? aciklama = null,
        bool musteriMi = true,
        bool tedarikciMi = false)
    {
        CariKurallari.IslemIcinAktifOlmali(this);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        var tip = ValueObjects.CariTipi.Olustur(cariTipi);
        CariKurallari.TemelAlanlariDogrula(tip.Deger, adSoyad, firmaAdi, unvan);
        CariKurallari.KimlikAlanlariniDogrula(tip.Deger, vergiNumarasi, tcKimlikNo);
        CariKurallari.TicariAlanlariDogrula(riskLimiti, vadeGun);

        CariTipi = tip.Deger;
        MusteriMi = musteriMi;
        TedarikciMi = tedarikciMi;
        AdSoyad = tip.KisiMi ? (adSoyad ?? string.Empty).Trim() : string.Empty;
        FirmaAdi = tip.FirmaMi ? (firmaAdi ?? string.Empty).Trim() : string.Empty;
        Unvan = tip.FirmaMi ? (unvan ?? string.Empty).Trim() : string.Empty;
        KisaAdi = (kisaAdi ?? string.Empty).Trim();
        VergiDairesi = (vergiDairesi ?? string.Empty).Trim();
        VergiNumarasi = tip.FirmaMi ? (vergiNumarasi ?? string.Empty).Trim() : string.Empty;
        TcKimlikNo = tip.KisiMi ? (tcKimlikNo ?? string.Empty).Trim() : string.Empty;
        Telefon = (telefon ?? string.Empty).Trim();
        Telefon2 = (telefon2 ?? string.Empty).Trim();
        Email = (email ?? string.Empty).Trim();
        WebSitesi = (webSitesi ?? string.Empty).Trim();
        MuhasebeKodu = (muhasebeKodu ?? string.Empty).Trim();
        DisSistemId = (disSistemId ?? string.Empty).Trim();
        EntegrasyonDurumu = CariEntegrasyonDurumlari.Dogrula(entegrasyonDurumu);
        CariGrubuId = cariGrubuId is > 0 ? cariGrubuId : null;
        OzelKod1 = (ozelKod1 ?? string.Empty).Trim();
        OzelKod2 = (ozelKod2 ?? string.Empty).Trim();
        RiskLimiti = riskLimiti;
        VadeGun = vadeGun;
        Aciklama = (aciklama ?? string.Empty).Trim();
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
        CariKurallari.FirmaUyumuDogrula(this, calismaFirmaId);
}
