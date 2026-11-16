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
        ("AU", "14", "14 Ayar", 0.585000m),
        ("AU", "18", "18 Ayar", 0.750000m),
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
}
