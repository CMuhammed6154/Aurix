namespace Aurix.Domain.Entities;

/// <summary>
/// Merkez DB — dosya metadata. Fiziksel içerik dosya sisteminde tutulur.
/// </summary>
public class DosyaBilgisi
{
    public Guid Id { get; set; }
    public int FirmaId { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string OrjinalDosyaAdi { get; set; } = string.Empty;
    /// <summary>Kök dizine göreli yol (örn. uploads/firmalar/1/logo/xxx.png)</summary>
    public string DosyaYolu { get; set; } = string.Empty;
    public string DosyaUzantisi { get; set; } = string.Empty;
    public long DosyaBoyutu { get; set; }
    /// <summary>logo | dokuman | resim | yedek</summary>
    public string DosyaTuru { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public int? YukleyenKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public bool AktifMi { get; set; } = true;

    public Firma? Firma { get; set; }
}
