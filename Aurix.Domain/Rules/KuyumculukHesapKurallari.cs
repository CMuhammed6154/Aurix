using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Domain.Rules;

/// <summary>
/// Merkezi kuyumculuk hesaplama motoru (C1 — AŞAMA 1).
/// Gram/Milyem/HasGram, işçilik ve kalem toplamı hesaplamalarının TEK kaynağı.
/// Ürün, Alış, Satış ve Stok bu kuralları kullanır; aynı formül birden fazla yerde
/// yeniden yazılmaz. Has gram hesabı için <see cref="KurKurallari.HasHesapla"/> kullanılır
/// (tek doğruluk kaynağı — burada tekrar yazılmaz).
/// </summary>
public static class KuyumculukHesapKurallari
{
    public const int ParaHassasiyet = 2;
    public const int GramHassasiyet = 4;

    /// <summary>Tüm parasal (TRY) tutarlar için merkezi yuvarlama.</summary>
    public static decimal ParaYuvarla(decimal tutar) =>
        Math.Round(tutar, ParaHassasiyet, MidpointRounding.AwayFromZero);

    /// <summary>Tüm gram/has gram değerleri için merkezi yuvarlama.</summary>
    public static decimal GramYuvarla(decimal deger) =>
        Math.Round(deger, GramHassasiyet, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Has gram = Gram × Milyem. Gram veya milyem yoksa (adet ürün / ayarsız) null döner.
    /// Tek doğruluk kaynağı <see cref="KurKurallari.HasHesapla"/> — burada sadece null-safe sarmalanır.
    /// </summary>
    public static decimal? HasGramHesapla(decimal? gram, decimal? milyem)
    {
        if (!gram.HasValue || !milyem.HasValue)
        {
            return null;
        }

        return KurKurallari.HasHesapla(gram.Value, milyem.Value);
    }

    /// <summary>1 karat (taş ağırlık birimi) kaç gramdır — gemolojik standart sabit.</summary>
    public const decimal KaratGramKatsayisi = 0.2m;

    /// <summary>
    /// Net Altın Gramı = Brüt Gram − Taş Gramı − Altın Dışı Bileşen Gramı (C4).
    /// Taş + diğer bileşen, brüt gramdan büyük olamaz (fiziksel olarak imkânsız).
    /// </summary>
    public static decimal NetAltinGramHesapla(decimal brutGram, decimal tasGram, decimal digerBilesenGram)
    {
        if (brutGram < 0)
        {
            throw new DomainDogrulamaException("Brüt gram negatif olamaz.");
        }

        if (tasGram < 0)
        {
            throw new DomainDogrulamaException("Taş gramı negatif olamaz.");
        }

        if (digerBilesenGram < 0)
        {
            throw new DomainDogrulamaException("Diğer bileşen gramı negatif olamaz.");
        }

        var net = GramYuvarla(brutGram - tasGram - digerBilesenGram);
        if (net < 0)
        {
            throw new DomainKuralIhlaliException(
                "Taş ve diğer bileşen gramı toplamı brüt gramdan büyük olamaz.");
        }

        return net;
    }

    /// <summary>Bir taş satırının toplam ağırlığı (gram) = Adet × Karat × 0.2 (C4).</summary>
    public static decimal TasGramHesapla(int adet, decimal karat)
    {
        if (adet < 0)
        {
            throw new DomainDogrulamaException("Taş adedi negatif olamaz.");
        }

        if (karat < 0)
        {
            throw new DomainDogrulamaException("Karat negatif olamaz.");
        }

        return GramYuvarla(adet * karat * KaratGramKatsayisi);
    }

    /// <summary>
    /// Fire miktarını (gram) hesaplar (C4) — Yüzde: net gramın yüzdesi; GramBazli/Islem: sabit
    /// gram. "Yok" tipinde her zaman 0 döner (fire takibi yapılmıyor demektir).
    /// </summary>
    public static decimal FireMiktariHesapla(string fireHesapTipi, decimal fireDegeri, decimal netGram)
    {
        var tip = FireHesapTipleri.Dogrula(fireHesapTipi);
        if (fireDegeri < 0)
        {
            throw new DomainDogrulamaException("Fire değeri negatif olamaz.");
        }

        if (netGram < 0)
        {
            throw new DomainDogrulamaException("Net gram negatif olamaz.");
        }

        return tip switch
        {
            FireHesapTipleri.Yok => 0m,
            FireHesapTipleri.Yuzde => GramYuvarla(netGram * fireDegeri / 100m),
            FireHesapTipleri.GramBazli => GramYuvarla(fireDegeri),
            FireHesapTipleri.Islem => GramYuvarla(fireDegeri),
            _ => throw new DomainDogrulamaException("Fire hesap tipi geçersiz.")
        };
    }

    /// <summary>
    /// Fire maliyetini (TRY) hesaplar — kaybolan/eklenen gramın has karşılığı × has kuru.
    /// Fire miktarından (gram) ve net ürün ağırlığından (gram) bilinçli olarak ayrı tutulur.
    /// </summary>
    public static decimal FireMaliyetiHesapla(decimal fireGram, decimal milyem, decimal hasKuru)
    {
        if (fireGram < 0)
        {
            throw new DomainDogrulamaException("Fire gramı negatif olamaz.");
        }

        if (hasKuru < 0)
        {
            throw new DomainDogrulamaException("Has kuru negatif olamaz.");
        }

        if (fireGram == 0)
        {
            return 0m;
        }

        var fireHasGram = HasGramHesapla(fireGram, milyem) ?? 0m;
        return ParaYuvarla(fireHasGram * hasKuru);
    }

    /// <summary>
    /// Kullanıcının elle girdiği has gram, hesaplanan değerle çelişiyorsa reddeder.
    /// Milyem bilinmiyorsa (adet ürün, ayar seçilmemiş) kontrol yapılmaz — kullanıcı değeri kalır.
    /// Tolerans, ondalık yuvarlama farklarını (±0.0001 g) emer; gerçek tutarsızlıkları geçirmez.
    /// </summary>
    public static void HasGramTutarliligniDogrula(decimal? gram, decimal? girilenHasGram, decimal? milyem)
    {
        if (!girilenHasGram.HasValue)
        {
            return;
        }

        var hesaplanan = HasGramHesapla(gram, milyem);
        if (!hesaplanan.HasValue)
        {
            return;
        }

        if (Math.Abs(hesaplanan.Value - girilenHasGram.Value) > 0.0001m)
        {
            throw new DomainKuralIhlaliException(
                $"Girilen has gram ({girilenHasGram.Value}) hesaplanan değerle " +
                $"({hesaplanan.Value}) uyuşmuyor.");
        }
    }

    /// <summary>
    /// Birim başına işçilik tutarını hesaplar (DB'de hâlâ tek bir "IscilikTutari" — TRY/birim —
    /// olarak saklanır; şema değişmez). <paramref name="birimGram"/> GramBasi tipinde zorunludur.
    /// </summary>
    public static decimal IscilikTutariHesapla(
        string hesapTipi,
        decimal deger,
        decimal? birimGram,
        decimal birimFiyat)
    {
        var tip = IscilikHesapTipleri.Dogrula(hesapTipi);
        if (deger < 0)
        {
            throw new DomainDogrulamaException("İşçilik değeri negatif olamaz.");
        }

        if (birimFiyat < 0)
        {
            throw new DomainDogrulamaException("Birim fiyat negatif olamaz.");
        }

        return tip switch
        {
            IscilikHesapTipleri.Sabit => ParaYuvarla(deger),
            IscilikHesapTipleri.GramBasi => birimGram is > 0
                ? ParaYuvarla(deger * birimGram.Value)
                : throw new DomainDogrulamaException(
                    "Gram başına işçilik hesaplanabilmesi için ürünün gram bilgisi gereklidir."),
            IscilikHesapTipleri.Yuzde => ParaYuvarla(birimFiyat * (deger / 100m)),
            _ => throw new DomainDogrulamaException("İşçilik hesap tipi geçersiz.")
        };
    }

    /// <summary>
    /// Kalem gram/has gram girdilerini doğrular (Alış/Satış kalemi, stok hareketi — tek kaynak).
    /// </summary>
    public static void KalemGramHasDogrula(decimal miktar, decimal? gram, decimal? hasGram)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Miktar sıfırdan büyük olmalıdır.");
        }

        if (gram is < 0)
        {
            throw new DomainDogrulamaException("Gram negatif olamaz.");
        }

        if (hasGram is < 0)
        {
            throw new DomainDogrulamaException("Has gram negatif olamaz.");
        }

        if (hasGram.HasValue && !gram.HasValue)
        {
            throw new DomainDogrulamaException("Has gram girildiğinde gram zorunludur.");
        }

        if (gram.HasValue && hasGram.HasValue && hasGram.Value > gram.Value)
        {
            throw new DomainDogrulamaException("Has gram, gram değerinden büyük olamaz.");
        }
    }

    /// <summary>Taş ve diğer ek maliyet bileşenleri negatif olamaz (Ürün kartı, Alış kalemi — tek kaynak).</summary>
    public static void MaliyetBilesenleriDogrula(decimal tasMaliyeti, decimal digerMaliyet)
    {
        if (tasMaliyeti < 0)
        {
            throw new DomainDogrulamaException("Taş maliyeti negatif olamaz.");
        }

        if (digerMaliyet < 0)
        {
            throw new DomainDogrulamaException("Diğer maliyet negatif olamaz.");
        }
    }

    /// <summary>
    /// Kalem brüt toplamı: mal tutarı + işçilik + taş + diğer ek maliyet (hepsi birim × miktar).
    /// Satış kalemlerinde taş/diğer bulunmaz; çağıran taraf 0 geçer.
    /// </summary>
    public static decimal KalemBrutToplamHesapla(
        decimal miktar,
        decimal birimFiyat,
        decimal iscilikTutari,
        decimal tasMaliyeti = 0,
        decimal digerMaliyet = 0)
    {
        if (miktar <= 0)
        {
            throw new DomainDogrulamaException("Miktar sıfırdan büyük olmalıdır.");
        }

        if (birimFiyat < 0)
        {
            throw new DomainDogrulamaException("Birim fiyat negatif olamaz.");
        }

        if (iscilikTutari < 0)
        {
            throw new DomainDogrulamaException("İşçilik tutarı negatif olamaz.");
        }

        MaliyetBilesenleriDogrula(tasMaliyeti, digerMaliyet);

        var malTutari = ParaYuvarla(miktar * birimFiyat);
        var iscilikToplami = ParaYuvarla(miktar * iscilikTutari);
        var tasToplami = ParaYuvarla(miktar * tasMaliyeti);
        var digerToplami = ParaYuvarla(miktar * digerMaliyet);
        return ParaYuvarla(malTutari + iscilikToplami + tasToplami + digerToplami);
    }

    /// <summary>Brüt toplama satır indirimi ve KDV'yi uygular (net satır toplamı).</summary>
    public static decimal KalemNetToplamHesapla(
        decimal brutToplam,
        decimal indirimTutari,
        decimal? kdvOrani)
    {
        if (indirimTutari < 0)
        {
            throw new DomainDogrulamaException("İndirim tutarı negatif olamaz.");
        }

        if (indirimTutari > brutToplam)
        {
            throw new DomainKuralIhlaliException("Satır indirimi satır tutarından büyük olamaz.");
        }

        var net = ParaYuvarla(brutToplam - indirimTutari);
        if (kdvOrani is > 0)
        {
            if (kdvOrani > 100)
            {
                throw new DomainDogrulamaException("KDV oranı geçersiz.");
            }

            net = ParaYuvarla(net * (1 + (kdvOrani.Value / 100m)));
        }

        return net;
    }

    /// <summary>Belge ara/genel toplamı (kalem toplamları − belge indirimi).</summary>
    public static (decimal AraToplam, decimal GenelToplam) BelgeToplamiHesapla(
        IReadOnlyList<decimal> satirToplamlari,
        decimal belgeIndirimTutari,
        string bosKalemHatasi)
    {
        if (satirToplamlari.Count == 0)
        {
            throw new DomainDogrulamaException(bosKalemHatasi);
        }

        if (belgeIndirimTutari < 0)
        {
            throw new DomainDogrulamaException("Belge indirimi negatif olamaz.");
        }

        var ara = ParaYuvarla(satirToplamlari.Sum());
        if (belgeIndirimTutari > ara)
        {
            throw new DomainKuralIhlaliException("Belge indirimi ara toplamdan büyük olamaz.");
        }

        var genel = ParaYuvarla(ara - belgeIndirimTutari);
        if (genel < 0)
        {
            throw new DomainKuralIhlaliException("Genel toplam negatif olamaz.");
        }

        return (ara, genel);
    }

    /// <summary>
    /// Ürün satış fiyatını seçilen yönteme göre hesaplar (C3). Sabit → doğrudan sabitFiyat;
    /// Otomatik → otomatikFiyat (çağıran taraf has kuru × has gram + işçilik + taş/diğer'den
    /// önceden hesaplar — bu motor kur'a erişmez); MaliyetYuzdeKar/MaliyetSabitKar → maliyet
    /// üzerinden türetilir.
    /// </summary>
    public static decimal SatisFiyatiHesapla(
        string tip,
        decimal maliyet,
        decimal? sabitFiyat = null,
        decimal? karOrani = null,
        decimal? karTutari = null,
        decimal? otomatikFiyat = null)
    {
        var t = UrunSatisFiyatiTipleri.Dogrula(tip);
        if (maliyet < 0)
        {
            throw new DomainDogrulamaException("Maliyet negatif olamaz.");
        }

        return t switch
        {
            UrunSatisFiyatiTipleri.Sabit => sabitFiyat is >= 0
                ? ParaYuvarla(sabitFiyat.Value)
                : throw new DomainDogrulamaException("Sabit fiyat tipi için fiyat girilmelidir."),
            UrunSatisFiyatiTipleri.Otomatik => otomatikFiyat is >= 0
                ? ParaYuvarla(otomatikFiyat.Value)
                : throw new DomainDogrulamaException("Otomatik fiyat hesaplanamadı."),
            UrunSatisFiyatiTipleri.MaliyetYuzdeKar => karOrani.HasValue
                ? ParaYuvarla(maliyet * (1 + (karOrani.Value / 100m)))
                : throw new DomainDogrulamaException("Kâr oranı girilmelidir."),
            UrunSatisFiyatiTipleri.MaliyetSabitKar => karTutari.HasValue
                ? ParaYuvarla(maliyet + karTutari.Value)
                : throw new DomainDogrulamaException("Kâr tutarı girilmelidir."),
            _ => throw new DomainDogrulamaException("Satış fiyatı tipi geçersiz.")
        };
    }

    /// <summary>
    /// Brüt kâr tutarı, kâr marjı (satış üzerinden %) ve kâr oranı (maliyet üzerinden %) —
    /// maliyet ve satış fiyatı aynı para birimi (TRY) üzerinden karşılaştırılabilir olmalıdır.
    /// </summary>
    public static (decimal BrutKar, decimal KarMarjiYuzde, decimal KarOraniYuzde) KarHesapla(
        decimal maliyet, decimal satisFiyati)
    {
        if (maliyet < 0)
        {
            throw new DomainDogrulamaException("Maliyet negatif olamaz.");
        }

        if (satisFiyati < 0)
        {
            throw new DomainDogrulamaException("Satış fiyatı negatif olamaz.");
        }

        var brutKar = ParaYuvarla(satisFiyati - maliyet);
        var karMarji = satisFiyati > 0 ? Math.Round(brutKar / satisFiyati * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        var karOrani = maliyet > 0 ? Math.Round(brutKar / maliyet * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        return (brutKar, karMarji, karOrani);
    }

    /// <summary>
    /// Cari yoksa ödeme = genel toplam (peşin). Cari varsa 0 ≤ ödeme ≤ genel (veresiye/kısmi/peşin).
    /// </summary>
    public static void OdemeToplamiDogrula(decimal genelToplam, decimal odemeToplami, int? cariId)
    {
        var genel = ParaYuvarla(genelToplam);
        var odeme = ParaYuvarla(odemeToplami);
        if (odeme < 0)
        {
            throw new DomainDogrulamaException("Ödeme toplamı negatif olamaz.");
        }

        if (odeme > genel)
        {
            throw new DomainKuralIhlaliException("Ödeme toplamı genel toplamı aşamaz.");
        }

        if (cariId is > 0)
        {
            return;
        }

        if (odeme != genel)
        {
            throw new DomainKuralIhlaliException("Ödeme toplamı genel toplam ile eşit olmalıdır.");
        }
    }
}
