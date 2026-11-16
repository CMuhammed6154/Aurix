namespace Aurix.Domain.Entities;

/// <summary>
/// Merkez DB — admin refresh token (C-19). Düz metin saklanmaz; TokenHash SHA-256.
/// Fiziksel UPDATE sadece KullanildiMi/IptalEdildiMi bayrakları için (rotation/reuse detection).
/// </summary>
public class SistemYoneticisiRefreshToken
{
    public int Id { get; set; }
    public int SistemYoneticisiId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime BitisTarihi { get; set; }
    public bool KullanildiMi { get; set; }
    public bool IptalEdildiMi { get; set; }

    public SistemYoneticisi? SistemYoneticisi { get; set; }
}
