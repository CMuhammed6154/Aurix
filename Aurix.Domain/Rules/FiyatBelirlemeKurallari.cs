using Aurix.Domain.Exceptions;

namespace Aurix.Domain.Rules;

/// <summary>Bir fiyat adayı — kaynağı (bkz. <see cref="FiyatKaynaklari"/>) ve varsa hesaplanmış değeri.</summary>
public sealed record FiyatAdayi(string Kaynak, decimal? Fiyat);

/// <summary>Fiyatlandırmada bir kuralın hangi önceliğe ait olduğunu adlandırır (C7 §6).</summary>
public static class FiyatKaynaklari
{
    /// <summary>1 — Yetkili kullanıcı tarafından belge üzerinde girilmiş manuel fiyat.</summary>
    public const string Manuel = "Manuel";
    /// <summary>2 — Müşteriye ve ürüne özel fiyat.</summary>
    public const string MusteriUrunOzel = "MusteriUrunOzel";
    /// <summary>3 — Müşteriye atanmış fiyat listesi.</summary>
    public const string MusteriFiyatListesi = "MusteriFiyatListesi";
    /// <summary>4 — Şubeye atanmış fiyat listesi.</summary>
    public const string SubeFiyatListesi = "SubeFiyatListesi";
    /// <summary>5 — Firma varsayılan fiyat listesi.</summary>
    public const string FirmaVarsayilanFiyatListesi = "FirmaVarsayilanFiyatListesi";
    /// <summary>6 — C3 kapsamındaki mevcut standart (ürün kartı) fiyatlandırması.</summary>
    public const string StandartFiyatlandirma = "StandartFiyatlandirma";

    /// <summary>C7 §6 öncelik sırası — en yüksek öncelik ilk sırada.</summary>
    public static readonly IReadOnlyList<string> OncelikSirasi =
    [
        Manuel,
        MusteriUrunOzel,
        MusteriFiyatListesi,
        SubeFiyatListesi,
        FirmaVarsayilanFiyatListesi,
        StandartFiyatlandirma
    ];
}

/// <summary>
/// Merkezi, test edilebilir fiyat belirleme kuralları (C7 §6). Hangi adayın "kazandığını" seçer
/// ve müşteri indirimini uygular — gerçek fiyat hesaplamaları (has kuru, maliyet, kâr) her zaman
/// merkezi kuyumculuk hesaplama motorundan (<see cref="KuyumculukHesapKurallari"/>) geçer; bu
/// sınıf sadece öncelik/seçim ve indirim mantığını barındırır.
/// </summary>
public static class FiyatBelirlemeKurallari
{
    /// <summary>
    /// Öncelik sırasına göre geçerli (Fiyat'ı null olmayan) ilk adayı döner.
    /// Hiçbir aday geçerli değilse (StandartFiyatlandirma her zaman bir değer taşımalıdır) hata fırlatır.
    /// </summary>
    public static FiyatAdayi Sec(IReadOnlyList<FiyatAdayi> adaylar)
    {
        if (adaylar is null || adaylar.Count == 0)
        {
            throw new DomainKuralIhlaliException("Fiyat belirlenemedi; aday bulunamadı.");
        }

        foreach (var kaynak in FiyatKaynaklari.OncelikSirasi)
        {
            var aday = adaylar.FirstOrDefault(a => a.Kaynak == kaynak && a.Fiyat.HasValue);
            if (aday is not null)
            {
                return aday;
            }
        }

        throw new DomainKuralIhlaliException("Fiyat belirlenemedi; geçerli hiçbir aday yok.");
    }

    /// <summary>
    /// Manuel ve müşteri+ürüne özel fiyat zaten müşteriye has bir anlaşmadır — indirim bunların
    /// üzerine tekrar uygulanmaz. Diğer tüm kaynaklarda (fiyat listesi / standart) indirim geçerlidir.
    /// </summary>
    public static bool IndirimUygulanabilirMi(string kaynak) =>
        kaynak is not (FiyatKaynaklari.Manuel or FiyatKaynaklari.MusteriUrunOzel);

    /// <summary>Müşteri özel indirim oranını (%) fiyata uygular — kaynak uygun değilse dokunmaz.</summary>
    public static decimal IndirimUygula(decimal fiyat, decimal? indirimOrani, string kaynak)
    {
        if (fiyat < 0)
        {
            throw new DomainDogrulamaException("Fiyat negatif olamaz.");
        }

        if (indirimOrani is not > 0 || !IndirimUygulanabilirMi(kaynak))
        {
            return fiyat;
        }

        if (indirimOrani > 100)
        {
            throw new DomainDogrulamaException("İndirim oranı 100'den büyük olamaz.");
        }

        return KuyumculukHesapKurallari.ParaYuvarla(fiyat * (1 - (indirimOrani.Value / 100m)));
    }
}
