using Aurix.Domain.Common;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>
/// Firma DB — stok hareketi (geçmiş kayıt).
/// Fiziksel UPDATE/DELETE yok; bakiye değişiminin kaynağıdır.
/// </summary>
public class StokHareket : ISubeBaglamli
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public int UrunId { get; set; }
    /// <summary>DB VARCHAR — <see cref="StokHareketTipleri"/>.</summary>
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    /// <summary>Hareket anındaki ürün ayarı (Urun.AyarId kopyası).</summary>
    public int? AyarId { get; set; }
    /// <summary>Hareket öncesi şube bakiyesi (miktar).</summary>
    public decimal? OncekiStok { get; set; }
    /// <summary>Hareket sonrası şube bakiyesi (miktar).</summary>
    public decimal? SonrakiStok { get; set; }
    /// <summary>Transfer vb. eş hareket bağlantısı.</summary>
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    /// <summary>DB VARCHAR — <see cref="StokHareketKaynakTipleri"/>.</summary>
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Hareketin TRY birim maliyeti (C-18). Giriş hareketlerinde (örn. AlisGirisi) belge
    /// kaleminden hesaplanıp verilir; çıkış hareketlerinde <see cref="Stok.MaliyetliHareketUygula"/>
    /// tarafından işlem anındaki ağırlıklı ortalama ile doldurulur. Dondurulmuş kayıttır, sonradan
    /// güncellenmez.
    /// </summary>
    public decimal? BirimMaliyet { get; set; }
    /// <summary>BirimMaliyet × Miktar. <see cref="MaliyetSonucunuAta"/> ile set edilir.</summary>
    public decimal? ToplamMaliyet { get; set; }
    /// <summary>Has/altın maliyet bileşeni (TRY, satır toplamı) — yalnızca alış kaynaklı girişlerde.</summary>
    public decimal? HasMaliyeti { get; set; }
    /// <summary>İşçilik maliyet bileşeni (TRY, satır toplamı).</summary>
    public decimal? IscilikMaliyeti { get; set; }
    /// <summary>Taş maliyet bileşeni (TRY, satır toplamı).</summary>
    public decimal? TasMaliyeti { get; set; }
    /// <summary>Diğer ek maliyet bileşeni (TRY, satır toplamı).</summary>
    public decimal? DigerMaliyet { get; set; }
    /// <summary>Dövizli alışta TRY'ye çevrimde kullanılan kur (işlem anındaki) — yalnızca audit.</summary>
    public decimal? KurDegeri { get; set; }

    public static StokHareket Olustur(
        int firmaId,
        int subeId,
        int urunId,
        string hareketTipi,
        decimal miktar,
        DateTime hareketTarihi,
        int olusturanKullaniciId,
        decimal? gram = null,
        decimal? hasGram = null,
        string? aciklama = null,
        string? kaynakTipi = null,
        int? kaynakId = null,
        bool urunAktifMi = true,
        int? ayarId = null,
        int? ilgiliHareketId = null,
        decimal? birimMaliyet = null,
        decimal? hasMaliyeti = null,
        decimal? iscilikMaliyeti = null,
        decimal? tasMaliyeti = null,
        decimal? digerMaliyet = null,
        decimal? kurDegeri = null)
    {
        StokHareketKurallari.BaglamDogrula(firmaId, subeId, urunId, olusturanKullaniciId);
        StokHareketKurallari.YeniHareketIcinUrunAktifOlmali(urunAktifMi);
        var tip = StokHareketTipleri.Dogrula(hareketTipi);
        StokHareketKurallari.HareketMiktarlariniDogrula(miktar, gram, hasGram);
        StokHareketKurallari.AciklamaDogrula(aciklama);

        if (hareketTarihi == default)
        {
            throw new DomainDogrulamaException("Hareket tarihi zorunludur.");
        }

        if (birimMaliyet is < 0 || hasMaliyeti is < 0 || iscilikMaliyeti is < 0 ||
            tasMaliyeti is < 0 || digerMaliyet is < 0 || kurDegeri is < 0)
        {
            throw new DomainDogrulamaException("Maliyet bileşenleri negatif olamaz.");
        }

        if (ayarId is <= 0)
        {
            ayarId = null;
        }

        if (ilgiliHareketId is <= 0)
        {
            ilgiliHareketId = null;
        }

        var kaynak = string.IsNullOrWhiteSpace(kaynakTipi)
            ? StokHareketKaynakTipleri.Manuel
            : kaynakTipi.Trim();

        return new StokHareket
        {
            FirmaId = firmaId,
            SubeId = subeId,
            UrunId = urunId,
            HareketTipi = tip,
            Miktar = miktar,
            Gram = gram,
            HasGram = hasGram,
            AyarId = ayarId,
            IlgiliHareketId = ilgiliHareketId,
            HareketTarihi = hareketTarihi,
            Aciklama = (aciklama ?? string.Empty).Trim(),
            KaynakTipi = kaynak,
            KaynakId = kaynakId,
            OlusturanKullaniciId = olusturanKullaniciId,
            OlusturmaTarihi = DateTime.UtcNow,
            BirimMaliyet = birimMaliyet,
            HasMaliyeti = hasMaliyeti,
            IscilikMaliyeti = iscilikMaliyeti,
            TasMaliyeti = tasMaliyeti,
            DigerMaliyet = digerMaliyet,
            KurDegeri = kurDegeri
        };
    }

    /// <summary>
    /// <see cref="Stok.MaliyetliHareketUygula"/>'nın döndürdüğü nihai birim maliyeti hareket
    /// satırına yazar (ToplamMaliyet otomatik hesaplanır). Maliyet bilinmiyorsa null kalır.
    /// </summary>
    public void MaliyetSonucunuAta(decimal? uygulananBirimMaliyet)
    {
        BirimMaliyet = uygulananBirimMaliyet;
        ToplamMaliyet = uygulananBirimMaliyet is decimal b
            ? StokMaliyetKurallari.Yuvarla(b * Miktar)
            : null;
    }

    public void BakiyeAnliklariniAta(decimal oncekiStok, decimal sonrakiStok)
    {
        OncekiStok = oncekiStok;
        SonrakiStok = sonrakiStok;
    }

    public void IlgiliHareketBagla(int ilgiliHareketId)
    {
        if (ilgiliHareketId <= 0)
        {
            throw new DomainDogrulamaException("İlgili hareket kimliği geçersiz.");
        }

        IlgiliHareketId = ilgiliHareketId;
    }

    public void CalismaBaglamiUyumuDogrula(int calismaFirmaId, int calismaSubeId) =>
        ErpKayitKurallari.CalismaBaglamiUyumuDogrula(this, calismaFirmaId, calismaSubeId);
}
