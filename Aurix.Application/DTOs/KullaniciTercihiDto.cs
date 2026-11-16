namespace Aurix.Application.DTOs;

/// <summary>Kullanıcının arayüz tercihi (tema, yoğunluk).</summary>
public class KullaniciTercihiDto
{
    public int KullaniciId { get; set; }
    public string Tema { get; set; } = string.Empty;
    public string Yogunluk { get; set; } = string.Empty;
}

/// <summary>Tercih güncelleme isteği.</summary>
public class KullaniciTercihiGuncelleDto
{
    public string Tema { get; set; } = string.Empty;
    public string Yogunluk { get; set; } = string.Empty;
}
