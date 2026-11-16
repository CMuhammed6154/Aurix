namespace Aurix.Application.DTOs;

public sealed class StokHareketListeDto
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? OncekiStok { get; set; }
    public decimal? SonrakiStok { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public int OlusturanKullaniciId { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
    public decimal? HasMaliyeti { get; set; }
    public decimal? IscilikMaliyeti { get; set; }
    public decimal? TasMaliyeti { get; set; }
    public decimal? DigerMaliyet { get; set; }
    public decimal? KurDegeri { get; set; }
}

public sealed class StokHareketDto
{
    public int Id { get; set; }
    public int FirmaId { get; set; }
    public int SubeId { get; set; }
    public string? SubeAdi { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public string HareketTipi { get; set; } = string.Empty;
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public int? AyarId { get; set; }
    public string? AyarAdi { get; set; }
    public decimal? OncekiStok { get; set; }
    public decimal? SonrakiStok { get; set; }
    public int? IlgiliHareketId { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string KaynakTipi { get; set; } = string.Empty;
    public int? KaynakId { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public decimal? BirimMaliyet { get; set; }
    public decimal? ToplamMaliyet { get; set; }
    public decimal? HasMaliyeti { get; set; }
    public decimal? IscilikMaliyeti { get; set; }
    public decimal? TasMaliyeti { get; set; }
    public decimal? DigerMaliyet { get; set; }
    public decimal? KurDegeri { get; set; }
}

public sealed class StokHareketFiltreDto
{
    public int? UrunId { get; set; }
    public int? SubeId { get; set; }
    public string? HareketTipi { get; set; }
    public string? KaynakTipi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 20;
}

public sealed class StokHareketManuelDto
{
    public int UrunId { get; set; }
    public int SubeId { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string? Aciklama { get; set; }
    /// <summary>
    /// Manuel giriş için isteğe bağlı TRY birim maliyet (C-18). Yalnızca giriş hareketlerinde
    /// (ManuelGiris) kullanılır; verilmezse ağırlıklı ortalama maliyet değişmez.
    /// </summary>
    public decimal? BirimMaliyet { get; set; }
}

public sealed class StokTransferDto
{
    public int UrunId { get; set; }
    public int KaynakSubeId { get; set; }
    public int HedefSubeId { get; set; }
    public decimal Miktar { get; set; }
    public decimal? Gram { get; set; }
    public decimal? HasGram { get; set; }
    public DateTime HareketTarihi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class StokTransferSonucDto
{
    public StokHareketDto CikisHareket { get; set; } = null!;
    public StokHareketDto GirisHareket { get; set; } = null!;
}
