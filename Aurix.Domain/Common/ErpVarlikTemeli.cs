using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Common;

/// <summary>
/// Firma DB ERP varlıklarının ortak temeli.
/// Cari / Stok / Satış vb. modül entity'leri buradan türer; Merkez DB entity'leri etkilemez.
/// </summary>
public abstract class ErpVarlikTemeli : IAktiflikDurumlu, IDenetimBilgili
{
    public int Id { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public int? OlusturanKullaniciId { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }

    /// <summary>Yeni kayıt için oluşturma denetim alanlarını yazar.</summary>
    public void OlusturmaBilgisiAta(int kullaniciId, DateTime? tarih = null)
    {
        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Oluşturan kullanıcı kimliği geçersiz.");
        }

        OlusturanKullaniciId = kullaniciId;
        OlusturmaTarihi = tarih ?? DateTime.UtcNow;
        GuncellemeTarihi = null;
        GuncelleyenKullaniciId = null;
    }

    /// <summary>Güncelleme denetim alanlarını yazar.</summary>
    public void GuncellemeBilgisiAta(int kullaniciId, DateTime? tarih = null)
    {
        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Güncelleyen kullanıcı kimliği geçersiz.");
        }

        GuncelleyenKullaniciId = kullaniciId;
        GuncellemeTarihi = tarih ?? DateTime.UtcNow;
    }

    public void AktifYap() => AktifMi = true;

    public void PasifYap() => AktifMi = false;
}

/// <summary>Firma kapsamında, şube bağımsız ERP kaydı (firma geneli tanımlar).</summary>
public abstract class FirmaErpVarlikTemeli : ErpVarlikTemeli, IFirmaBaglamli
{
    public int FirmaId { get; set; }

    public void FirmaBaglamiAta(int firmaId)
    {
        if (firmaId <= 0)
        {
            throw new DomainDogrulamaException("Firma kimliği geçersiz.");
        }

        FirmaId = firmaId;
    }
}

/// <summary>
/// Şube kapsamında ERP kaydı (varsayılan ERP işlem modeli).
/// FirmaId + SubeId birlikte tutulur.
/// </summary>
public abstract class SubeErpVarlikTemeli : FirmaErpVarlikTemeli, ISubeBaglamli
{
    public int SubeId { get; set; }

    public void SubeBaglamiAta(int firmaId, int subeId)
    {
        FirmaBaglamiAta(firmaId);
        if (subeId <= 0)
        {
            throw new DomainDogrulamaException("Şube kimliği geçersiz.");
        }

        SubeId = subeId;
    }
}
