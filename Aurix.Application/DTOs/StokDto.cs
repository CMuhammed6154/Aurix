namespace Aurix.Application.DTOs;

public sealed class StokListeDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    /// <summary>Ağırlıklı ortalama birim maliyet (TRY/adet, C-18).</summary>
    public decimal BirimMaliyet { get; set; }
    /// <summary>Ürün kartındaki kritik stok eşiği (null = tanımsız).</summary>
    public decimal? KritikStokMiktari { get; set; }
}

public sealed class KritikEsikGuncelleDto
{
    /// <summary>null veya boş = eşiği kaldır; 0 veya üzeri değer.</summary>
    public decimal? KritikStokMiktari { get; set; }
}

public sealed class StokDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public bool UrunAktifMi { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public decimal BirimMaliyet { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }
}

public sealed class StokFiltreDto
{
    public string? Arama { get; set; }
    public int? SubeId { get; set; }
    public int? UrunId { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

/// <summary>Ürünün yetkili şubelerdeki bakiyeleri + toplam.</summary>
public sealed class StokUrunOzetDto
{
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal ToplamMiktar { get; set; }
    public decimal? ToplamGram { get; set; }
    public decimal? ToplamHasGram { get; set; }
    public IReadOnlyList<StokListeDto> SubeBakiyeleri { get; set; } = Array.Empty<StokListeDto>();
}
