namespace Aurix.Application.DTOs;

/// <summary>Panelde gösterilen türetilmiş uyarı (kayıt tutulmaz; her çağrıda hesaplanır).</summary>
public sealed class UyariDto
{
    public string Tur { get; set; } = string.Empty;
    /// <summary>Bilgi | Uyari | Kritik</summary>
    public string Seviye { get; set; } = "Bilgi";
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    /// <summary>İstemci yolu (ör. /firma/kasa/cek-senet).</summary>
    public string? Yol { get; set; }
}
