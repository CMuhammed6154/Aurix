namespace Aurix.Domain.Entities;

/// <summary>Merkez DB — sistem ve kullanıcı bildirimleri</summary>
public class Bildirim
{
    public Guid Id { get; set; }
    public int? FirmaId { get; set; }
    public int? KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    /// <summary>Bilgi | Basari | Uyari | Hata | Sistem</summary>
    public string BildirimTuru { get; set; } = "Bilgi";
    public bool OkunduMu { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? OkunmaTarihi { get; set; }
    public bool AktifMi { get; set; } = true;
    /// <summary>true: Admin panelinden gönderildi (yönetim listesinde görünür). false: firma içi duyuru.</summary>
    public bool AdminKaynakliMi { get; set; }
    /// <summary>true: Elle kaydedilen duyuru (firma/admin duyuru formu). false: sistem olayı (listeye girmez).</summary>
    public bool DuyuruMu { get; set; }

    public Firma? Firma { get; set; }
}
