namespace Aurix.Application.DTOs;

public sealed class FiyatListesiDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string ParaBirimi { get; set; } = string.Empty;
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; }
    public bool VarsayilanMi { get; set; }
    public string FiyatlandirmaYontemi { get; set; } = string.Empty;
    public decimal? FiyatlandirmaDegeri { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
}

public sealed class FiyatListesiOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool VarsayilanMi { get; set; }
    public string? FiyatlandirmaYontemi { get; set; }
    public decimal? FiyatlandirmaDegeri { get; set; }
}

public sealed class FiyatListesiGuncelleDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string? ParaBirimi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
    public bool VarsayilanMi { get; set; }
    public string? FiyatlandirmaYontemi { get; set; }
    public decimal? FiyatlandirmaDegeri { get; set; }
}

public sealed class FiyatListesiUrunDto
{
    public int Id { get; set; }
    public int FiyatListesiId { get; set; }
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal? SabitSatisFiyati { get; set; }
    public decimal? KarOrani { get; set; }
    public decimal? KarTutari { get; set; }
    public decimal? IscilikTutari { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; }
}

public sealed class FiyatListesiUrunOlusturDto
{
    public int UrunId { get; set; }
    public decimal? SabitSatisFiyati { get; set; }
    public decimal? KarOrani { get; set; }
    public decimal? KarTutari { get; set; }
    public decimal? IscilikTutari { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
}

public sealed class FiyatListesiUrunGuncelleDto
{
    public decimal? SabitSatisFiyati { get; set; }
    public decimal? KarOrani { get; set; }
    public decimal? KarTutari { get; set; }
    public decimal? IscilikTutari { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
}

/// <summary>Bir fiyat listesinin, listedeki her ürün için önizlemesi (C7 §9).</summary>
public sealed class FiyatListesiOnizlemeSatirDto
{
    public int UrunId { get; set; }
    public string? UrunNo { get; set; }
    public string? UrunAdi { get; set; }
    public decimal Fiyat { get; set; }
    /// <summary>Bu ürüne özel bir satır mı uygulandı, yoksa listenin genel yöntemi mi.</summary>
    public bool UrunOzelMi { get; set; }
}

/// <summary>C7 §6-7 — merkezi fiyat belirleme servisinin sonucu.</summary>
public sealed class FiyatSonucDto
{
    public int UrunId { get; set; }
    public decimal Fiyat { get; set; }
    /// <summary>İndirim öncesi fiyat (indirim uygulanmadıysa Fiyat ile aynıdır).</summary>
    public decimal IndirimOncesiFiyat { get; set; }
    /// <summary>Bkz. <see cref="Aurix.Domain.Rules.FiyatKaynaklari"/> — fiyatın hangi kurala göre oluştuğu.</summary>
    public string Kaynak { get; set; } = string.Empty;
    public string KaynakEtiketi { get; set; } = string.Empty;
    public int? FiyatListesiId { get; set; }
    public string? FiyatListesiAdi { get; set; }
    public decimal? UygulananIndirimOrani { get; set; }
}

public sealed class FiyatBelirleIstekDto
{
    public int UrunId { get; set; }
    public int? CariId { get; set; }
    public int? SubeId { get; set; }
    /// <summary>Yetkili kullanıcı tarafından girilen manuel fiyat — doluysa her şeyin önüne geçer.</summary>
    public decimal? ManuelFiyat { get; set; }
}
