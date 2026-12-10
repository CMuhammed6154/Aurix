namespace Aurix.Application.DTOs;

/// <summary>Belirlenen eşik tutarın üstündeki alım/satım işlemlerinin MASAK incelemesine hazır listesi.</summary>
public sealed class MasakSatirDto
{
    /// <summary>Satis veya Alis.</summary>
    public string Yon { get; set; } = string.Empty;
    public int BelgeId { get; set; }
    public string BelgeNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string KarsiTaraf { get; set; } = string.Empty;
    /// <summary>T.C. kimlik no (yoksa vergi numarası).</summary>
    public string KimlikNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string ParaBirimi { get; set; } = "TRY";
    public bool HurdaMi { get; set; }
    /// <summary>Karşı tarafın kimlik bilgisi eksikse true.</summary>
    public bool KimlikEksik { get; set; }
}

public sealed class MasakRaporSonucDto
{
    public decimal Esik { get; set; }
    public int ToplamIslem { get; set; }
    public int KimlikEksikSayisi { get; set; }
    public decimal ToplamTutar { get; set; }
    public IReadOnlyList<MasakSatirDto> Satirlar { get; set; } = Array.Empty<MasakSatirDto>();
}
