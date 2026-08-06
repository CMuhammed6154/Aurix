using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — kurumsal cari yetkilisi (Cari 1—N). Şube bağlamı yoktur.</summary>
public class CariYetkili
{
    public int Id { get; set; }
    public int CariId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;

    public static CariYetkili Olustur(
        int cariId,
        string adSoyad,
        string? telefon = null,
        string? email = null,
        string? aciklama = null)
    {
        if (cariId <= 0)
        {
            throw new DomainDogrulamaException("Cari kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            throw new DomainDogrulamaException("Yetkili ad soyad zorunludur.");
        }

        if (adSoyad.Trim().Length > 150)
        {
            throw new DomainDogrulamaException("Yetkili ad soyad en fazla 150 karakter olabilir.");
        }

        return new CariYetkili
        {
            CariId = cariId,
            AdSoyad = adSoyad.Trim(),
            Telefon = (telefon ?? string.Empty).Trim(),
            Email = (email ?? string.Empty).Trim(),
            Aciklama = (aciklama ?? string.Empty).Trim()
        };
    }

    public void Guncelle(
        string adSoyad,
        string? telefon = null,
        string? email = null,
        string? aciklama = null)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            throw new DomainDogrulamaException("Yetkili ad soyad zorunludur.");
        }

        AdSoyad = adSoyad.Trim();
        Telefon = (telefon ?? string.Empty).Trim();
        Email = (email ?? string.Empty).Trim();
        Aciklama = (aciklama ?? string.Empty).Trim();
    }
}
