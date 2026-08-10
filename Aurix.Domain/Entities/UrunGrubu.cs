using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — ürün grubu tanımı (hiyerarşik, UstGrupId).</summary>
public class UrunGrubu : IFirmaBaglamli, IAktiflikDurumlu
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int? UstGrupId { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public int SiraNo { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public static UrunGrubu Olustur(
        int firmaId,
        string ad,
        string? kod = null,
        int? ustGrupId = null,
        int siraNo = 0)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Ürün grubu adı zorunludur.");
        }

        if (ustGrupId is <= 0)
        {
            throw new DomainDogrulamaException("Üst grup kimliği geçersiz.");
        }

        return new UrunGrubu
        {
            FirmaId = firmaId,
            Ad = ad.Trim(),
            Kod = (kod ?? string.Empty).Trim(),
            UstGrupId = ustGrupId,
            SiraNo = siraNo,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public void Guncelle(string ad, string? kod = null, int? ustGrupId = null, int? siraNo = null)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new DomainDogrulamaException("Ürün grubu adı zorunludur.");
        }

        if (ustGrupId is <= 0)
        {
            throw new DomainDogrulamaException("Üst grup kimliği geçersiz.");
        }

        if (ustGrupId.HasValue && ustGrupId.Value == Id && Id > 0)
        {
            throw new DomainDogrulamaException("Ürün grubu kendisine üst grup olamaz.");
        }

        Ad = ad.Trim();
        Kod = (kod ?? string.Empty).Trim();
        UstGrupId = ustGrupId;
        if (siraNo.HasValue)
        {
            SiraNo = siraNo.Value;
        }
    }

    public void PasifeAl() => AktifMi = false;

    public void AktifeAl() => AktifMi = true;
}
