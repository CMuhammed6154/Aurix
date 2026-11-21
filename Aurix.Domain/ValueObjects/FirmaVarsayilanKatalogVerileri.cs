namespace Aurix.Domain.ValueObjects;

/// <summary>
/// Her firma için zorunlu, jenerik sistem katalog tanımları (C-23) — Birim/Maden/Ayar/Taş.
/// İŞLETMEYE ÖZEL VERİ DEĞİLDİR: hiçbir firma/müşteri/ürün/cari bilgisi içermez, yalnızca
/// kuyumculuk ERP'sinin çalışması için her firmada aynı şekilde bulunması gereken referans
/// kataloglardır (migration 020_Urun ile aynı varsayılanlar; bu sınıf onun yapılandırılmış,
/// tekrar kullanılabilir kaynağıdır — bkz. <see cref="Aurix.Infrastructure.FirmaDatabase.FirmaSemaOlusturucu.VarsayilanKatalogVerileriniEkleAsync"/>).
/// </summary>
public static class FirmaVarsayilanKatalogVerileri
{
    public static readonly (string Kod, string Ad)[] Birimler =
    [
        ("AD", "Adet"),
        ("GR", "Gram"),
        ("KG", "Kilogram")
    ];

    public static readonly (string Kod, string Ad)[] Madenler =
    [
        ("AU", "Altın"),
        ("AG", "Gümüş"),
        ("PT", "Platin")
    ];

    public static readonly (string MadenKod, string Kod, string Ad, decimal Milyem)[] Ayarlar =
    [
        ("AU", "8", "8 Ayar", 0.333000m),
        ("AU", "9", "9 Ayar", 0.375000m),
        ("AU", "10", "10 Ayar", 0.417000m),
        ("AU", "14", "14 Ayar", 0.585000m),
        ("AU", "18", "18 Ayar", 0.750000m),
        ("AU", "21", "21 Ayar", 0.875000m),
        ("AU", "22", "22 Ayar", 0.916000m),
        ("AU", "24", "24 Ayar", 0.999000m),
        ("AG", "925", "925 Ayar", 0.925000m),
        ("PT", "950", "950 Ayar", 0.950000m)
    ];

    public static readonly (string Kod, string Ad)[] Taslar =
    [
        ("PRL", "Pırlanta"),
        ("YKT", "Yakut"),
        ("ZMR", "Zümrüt"),
        ("SFR", "Safir")
    ];

    /// <summary>
    /// C9 ek taş kodu — migration 020_Urun'a dahil DEĞİLDİR (şimdi metni dondurulmuş), bu nedenle
    /// <see cref="Taslar"/>'dan ayrı tutulur; <see cref="Aurix.Infrastructure.FirmaDatabase.FirmaSemaOlusturucu"/>
    /// yeni firmalar için bunu kendi idempotent INSERT'iyle ekler (bkz. migration 103_UrunKuyumcuKartiVeBilesenler).
    /// </summary>
    public static readonly (string Kod, string Ad)[] TaslarEk =
    [
        ("DIGER", "Diğer Değerli Taş")
    ];

    /// <summary>
    /// Kuyumcu ürün kategorileri (C9) — UrunGrubu ağacının kök (UstGrupId=NULL) düğümleri
    /// olarak tutulur; ayrı bir "Kategori" tablosu açılmaz (C4/UrunGrubu altyapısı yeniden kullanılır).
    /// </summary>
    public static readonly (string Kod, string Ad)[] Kategoriler =
    [
        ("YUZUK", "Yüzük"),
        ("KOLYE", "Kolye"),
        ("BILEKLIK", "Bileklik"),
        ("BILEZIK", "Bilezik"),
        ("KUPE", "Küpe"),
        ("ZINCIR", "Zincir"),
        ("SET", "Set"),
        ("ALYANS", "Alyans"),
        ("DIGER", "Diğer")
    ];
}
