using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — müşteri / tedarikçi kartı.
/// Firma bazlıdır; şubeye ait değildir. Tüm şubeler aynı kartı kullanır.
/// </summary>
public class Cari : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public string CariKodu { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="CariTipleri"/>.</summary>
    public string CariTipi { get; set; } = CariTipleri.Musteri;
    public string VergiDairesi { get; set; } = string.Empty;
    public string VergiNumarasi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    public CariTipi Tip => ValueObjects.CariTipi.Olustur(CariTipi);

    public bool MusteriIslemineUygunMu => Tip.MusteriIslemineUygunMu;
    public bool TedarikciIslemineUygunMu => Tip.TedarikciIslemineUygunMu;

    /// <summary>Yeni cari kartı oluşturur (firma bazlı; şube atanmaz).</summary>
    public static Cari Olustur(
        int firmaId,
        string cariKodu,
        string unvan,
        string cariTipi,
        int olusturanKullaniciId,
        string? vergiDairesi = null,
        string? vergiNumarasi = null,
        string? telefon = null,
        string? email = null,
        string? aciklama = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (olusturanKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Oluşturan kullanıcı kimliği geçersiz.");
        }

        var tip = ValueObjects.CariTipi.Olustur(cariTipi);
        CariKurallari.TemelAlanlariDogrula(cariKodu, unvan, tip.Deger);

        return new Cari
        {
            FirmaId = firmaId,
            CariKodu = cariKodu.Trim(),
            Unvan = unvan.Trim(),
            CariTipi = tip.Deger,
            VergiDairesi = (vergiDairesi ?? string.Empty).Trim(),
            VergiNumarasi = (vergiNumarasi ?? string.Empty).Trim(),
            Telefon = (telefon ?? string.Empty).Trim(),
            Email = (email ?? string.Empty).Trim(),
            Aciklama = (aciklama ?? string.Empty).Trim(),
            AktifMi = true,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void BilgileriGuncelle(
        string cariKodu,
        string unvan,
        string cariTipi,
        int guncelleyenKullaniciId,
        string? vergiDairesi = null,
        string? vergiNumarasi = null,
        string? telefon = null,
        string? email = null,
        string? aciklama = null)
    {
        CariKurallari.IslemIcinAktifOlmali(this);
        if (guncelleyenKullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        var tip = ValueObjects.CariTipi.Olustur(cariTipi);
        CariKurallari.TemelAlanlariDogrula(cariKodu, unvan, tip.Deger);

        CariKodu = cariKodu.Trim();
        Unvan = unvan.Trim();
        CariTipi = tip.Deger;
        VergiDairesi = (vergiDairesi ?? string.Empty).Trim();
        VergiNumarasi = (vergiNumarasi ?? string.Empty).Trim();
        Telefon = (telefon ?? string.Empty).Trim();
        Email = (email ?? string.Empty).Trim();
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
