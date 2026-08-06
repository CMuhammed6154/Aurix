using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — cari adres (Cari 1—N). Şube bağlamı yoktur.</summary>
public class CariAdres
{
    public int Id { get; set; }
    public int CariId { get; set; }
    /// <summary>DB VARCHAR — <see cref="CariAdresTipleri"/>.</summary>
    public string AdresTipi { get; set; } = CariAdresTipleri.Fatura;
    public string Adres { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string Ilce { get; set; } = string.Empty;
    public bool VarsayilanMi { get; set; }

    public static CariAdres Olustur(
        int cariId,
        string adresTipi,
        string? adres = null,
        string? il = null,
        string? ilce = null,
        bool varsayilanMi = false)
    {
        if (cariId <= 0)
        {
            throw new DomainDogrulamaException("Cari kimliği geçersiz.");
        }

        var tip = CariAdresTipleri.Dogrula(adresTipi);
        return new CariAdres
        {
            CariId = cariId,
            AdresTipi = tip,
            Adres = (adres ?? string.Empty).Trim(),
            Il = (il ?? string.Empty).Trim(),
            Ilce = (ilce ?? string.Empty).Trim(),
            VarsayilanMi = varsayilanMi
        };
    }

    public void Guncelle(
        string adresTipi,
        string? adres = null,
        string? il = null,
        string? ilce = null,
        bool? varsayilanMi = null)
    {
        AdresTipi = CariAdresTipleri.Dogrula(adresTipi);
        Adres = (adres ?? string.Empty).Trim();
        Il = (il ?? string.Empty).Trim();
        Ilce = (ilce ?? string.Empty).Trim();
        if (varsayilanMi.HasValue)
        {
            VarsayilanMi = varsayilanMi.Value;
        }
    }
}
