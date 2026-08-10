using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — ürün sertifika satırı (Urun 1—N).
/// Firma kapsamı; SubeId yoktur. Belge içeriği Merkez DosyaBilgileri üzerinden Guid ile referanslanır.
/// </summary>
public class UrunSertifika : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int UrunId { get; set; }
    public string SertifikaNo { get; set; } = string.Empty;
    public string SertifikaTuru { get; set; } = string.Empty;
    public string SertifikaKurumu { get; set; } = string.Empty;
    public DateTime? SertifikaTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>Merkez DosyaBilgileri.Id — binary gömülmez.</summary>
    public Guid? DosyaId { get; set; }
    /// <summary>Gösterim için orijinal dosya adı (denormalize).</summary>
    public string BelgeAdi { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static UrunSertifika Olustur(
        int firmaId,
        int urunId,
        string sertifikaNo,
        string? sertifikaTuru = null,
        string? sertifikaKurumu = null,
        DateTime? sertifikaTarihi = null,
        string? aciklama = null,
        Guid? dosyaId = null,
        string? belgeAdi = null)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (urunId <= 0)
        {
            throw new DomainDogrulamaException("Ürün kimliği geçersiz.");
        }

        UrunKurallari.SertifikaSatiriDogrula(
            sertifikaNo,
            sertifikaTuru,
            sertifikaKurumu,
            sertifikaTarihi,
            aciklama,
            belgeAdi);

        return new UrunSertifika
        {
            FirmaId = firmaId,
            UrunId = urunId,
            SertifikaNo = sertifikaNo.Trim(),
            SertifikaTuru = (sertifikaTuru ?? string.Empty).Trim(),
            SertifikaKurumu = (sertifikaKurumu ?? string.Empty).Trim(),
            SertifikaTarihi = sertifikaTarihi?.Date,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            DosyaId = dosyaId,
            BelgeAdi = (belgeAdi ?? string.Empty).Trim(),
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(
        string sertifikaNo,
        string? sertifikaTuru = null,
        string? sertifikaKurumu = null,
        DateTime? sertifikaTarihi = null,
        string? aciklama = null,
        Guid? dosyaId = null,
        string? belgeAdi = null,
        bool dosyaGuncelle = true)
    {
        UrunKurallari.SertifikaSatiriDogrula(
            sertifikaNo,
            sertifikaTuru,
            sertifikaKurumu,
            sertifikaTarihi,
            aciklama,
            belgeAdi);

        SertifikaNo = sertifikaNo.Trim();
        SertifikaTuru = (sertifikaTuru ?? string.Empty).Trim();
        SertifikaKurumu = (sertifikaKurumu ?? string.Empty).Trim();
        SertifikaTarihi = sertifikaTarihi?.Date;
        Aciklama = (aciklama ?? string.Empty).Trim();

        if (dosyaGuncelle)
        {
            DosyaId = dosyaId;
            BelgeAdi = (belgeAdi ?? string.Empty).Trim();
        }
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
