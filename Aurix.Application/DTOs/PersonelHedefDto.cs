namespace Aurix.Application.DTOs;

public sealed class PersonelHedefDto
{
    public int KullaniciId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public decimal? HedefTutar { get; set; }
    public decimal? PrimOrani { get; set; }
    /// <summary>Dönem içindeki tamamlanmış TRY satış toplamı (satışı oluşturan kullanıcıya göre).</summary>
    public decimal GerceklesenTutar { get; set; }
    public int SatisAdedi { get; set; }
    /// <summary>Gerçekleşen × prim oranı (hedef tanımlıysa ve hedef tutturulduysa; tanımsızsa 0).</summary>
    public decimal PrimTutari { get; set; }
    public decimal? HedefYuzdesi { get; set; }
}

public sealed class PersonelHedefKaydetDto
{
    public int KullaniciId { get; set; }
    /// <summary>YYYY-MM biçiminde dönem.</summary>
    public string Donem { get; set; } = string.Empty;
    public decimal HedefTutar { get; set; }
    public decimal PrimOrani { get; set; }
}
