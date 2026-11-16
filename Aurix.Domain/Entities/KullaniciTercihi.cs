using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Entities;

/// <summary>Firma DB — kullanıcıya özel arayüz tercihi (tema, yoğunluk). Kullanıcı başına bir kayıt.</summary>
public class KullaniciTercihi
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public string Tema { get; set; } = KullaniciTemalari.KlasikAltin;
    public string Yogunluk { get; set; } = KullaniciYogunluklari.Normal;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? GuncellemeTarihi { get; set; }

    public static KullaniciTercihi Olustur(int kullaniciId, string? tema = null, string? yogunluk = null)
    {
        if (kullaniciId <= 0)
        {
            throw new DomainDogrulamaException("Kullanıcı kimliği geçersiz.");
        }

        return new KullaniciTercihi
        {
            KullaniciId = kullaniciId,
            Tema = KullaniciTemalari.Dogrula(tema ?? KullaniciTemalari.KlasikAltin),
            Yogunluk = KullaniciYogunluklari.Dogrula(yogunluk ?? KullaniciYogunluklari.Normal)
        };
    }

    public void Guncelle(string tema, string yogunluk)
    {
        Tema = KullaniciTemalari.Dogrula(tema);
        Yogunluk = KullaniciYogunluklari.Dogrula(yogunluk);
        GuncellemeTarihi = DateTime.UtcNow;
    }
}
