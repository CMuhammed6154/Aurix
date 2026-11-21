using Aurix.Domain.Entities;

namespace Aurix.Application.Interfaces;

/// <summary>
/// Firma DB Ürün veri erişimi (Dapper / tenant oturum).
/// Ürün kartı firma bazlıdır; SubeId filtresi yoktur.
/// Barkod / taş / tanım okumaları aynı repository üzerindedir.
/// </summary>
public interface IUrunRepository : IFirmaDbRepository<Urun>
{
    // —— Ürün kart ——

    /// <summary>Firma bazlı ürün listesi (arama, filtre, sayfalama).</summary>
    Task<(IReadOnlyList<Urun> Liste, int Toplam)> ListeleAsync(
        int firmaId,
        string? arama = null,
        string? urunNo = null,
        string? urunAdi = null,
        string? urunTipi = null,
        int? urunGrubuId = null,
        int? kategoriId = null,
        int? madenId = null,
        int? ayarId = null,
        string? barkod = null,
        bool? aktifMi = true,
        int limit = 50,
        int offset = 0,
        CancellationToken iptalToken = default);

    /// <summary>Bu ürünü ana ürün olarak gösteren varyantları döner (C9).</summary>
    Task<IReadOnlyList<Urun>> VaryantlariGetirAsync(
        int firmaId, int anaUrunId, CancellationToken iptalToken = default);

    Task<Urun?> GetirAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Firma bazlı ürünleri Id listesiyle tek sorguda getirir (Satış/Alış create N+1 önleme).
    /// Eksik Id'ler sonuçta yer almaz; çağıran doğrular.
    /// </summary>
    Task<IReadOnlyList<Urun>> GetirByIdsAsync(
        int firmaId,
        IReadOnlyList<int> ids,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Firma bazlı sonraki UrunNo (UR000001…).
    /// Çağıran taraf Olustur ile aynı transaction'da kullanmalıdır.
    /// </summary>
    Task<string> SonrakiUrunNoUretAsync(
        int firmaId,
        CancellationToken iptalToken = default);

    /// <summary>Yeni ürün kartı ekler; oluşan Id döner.</summary>
    Task<int> OlusturAsync(
        Urun urun,
        CancellationToken iptalToken = default);

    /// <summary>Mevcut ürün kartını günceller (FirmaId doğrulamalı). UrunNo değişmez.</summary>
    Task<bool> GuncelleAsync(
        Urun urun,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Yalnızca fiyatlandırma alanlarını günceller (C3) — SatisFiyatiTipi/Degeri ve
    /// GuncelSatisFiyati/GuncelMaliyet/FiyatGuncellemeTarihi. Kart bilgilerinin diğer
    /// alanlarına dokunmaz.
    /// </summary>
    Task<bool> FiyatGuncelleAsync(
        Urun urun,
        CancellationToken iptalToken = default);

    /// <summary>Fiyat/maliyet değişikliğini geçmişe (append-only) yazar.</summary>
    Task FiyatGecmisiEkleAsync(
        int firmaId,
        int urunId,
        string satisFiyatiTipi,
        decimal? eskiMaliyet,
        decimal? yeniMaliyet,
        decimal? eskiSatisFiyati,
        decimal? yeniSatisFiyati,
        string kaynak,
        int? olusturanKullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>Bir ürünün fiyat geçmişini en yeniden eskiye döner.</summary>
    Task<IReadOnlyList<Application.DTOs.UrunFiyatGecmisiDto>> FiyatGecmisiListeleAsync(
        int firmaId,
        int urunId,
        int limit = 50,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Toplu fiyat güncellemede dokunulabilecek (Sabit hariç — <see cref="Domain.ValueObjects.UrunSatisFiyatiTipleri.OtomatikGuncellenebilir"/>)
    /// aktif ürünleri döner.
    /// </summary>
    Task<IReadOnlyList<Urun>> OtomatikFiyatliUrunleriGetirAsync(
        int firmaId,
        CancellationToken iptalToken = default);

    /// <summary>Ürünü pasife alır.</summary>
    Task<bool> PasifYapAsync(
        int firmaId,
        int id,
        int guncelleyenKullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>Ürünü tekrar aktif eder.</summary>
    Task<bool> AktifeAlAsync(
        int firmaId,
        int id,
        int guncelleyenKullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün herhangi bir şubede stok, stok hareketi, satış/alış kalemi veya tamir kaydı var mı?
    /// (FirmaId ile sınırlı; barkod/taş/sertifika kart alt kayıtları sayılmaz.)
    /// </summary>
    Task<bool> KullanimVarMiAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünü siler (barkod/taş/sertifika CASCADE beklenir).
    /// Çağıran taraf <see cref="KullanimVarMiAsync"/> ile kullanım kontrolünü yapmalıdır.
    /// </summary>
    Task<bool> SilAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken = default);

    // —— Barkod ——

    Task<IReadOnlyList<UrunBarkod>> BarkodlariGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default);

    /// <summary>Aynı firma içinde (başka bir üründe) bu barkod kullanılıyor mu?</summary>
    Task<bool> BarkodVarMiAsync(
        int firmaId, string barkod, int? haricUrunId = null, CancellationToken iptalToken = default);

    Task<int> BarkodEkleAsync(
        int firmaId,
        UrunBarkod barkod,
        CancellationToken iptalToken = default);

    Task<bool> BarkodGuncelleAsync(
        int firmaId,
        UrunBarkod barkod,
        CancellationToken iptalToken = default);

    Task<bool> BarkodPasifYapAsync(
        int firmaId,
        int urunId,
        int barkodId,
        CancellationToken iptalToken = default);

    Task<bool> BarkodSilAsync(
        int firmaId,
        int urunId,
        int barkodId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün barkodlarını transaction içinde değiştirir (sil + ekle).
    /// </summary>
    Task BarkodlariDegistirAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunBarkod> barkodlar,
        CancellationToken iptalToken = default);

    // —— Taş satırları ——

    Task<IReadOnlyList<UrunTas>> TaslariGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default);

    Task<int> TasEkleAsync(
        int firmaId,
        UrunTas urunTas,
        CancellationToken iptalToken = default);

    Task<bool> TasGuncelleAsync(
        int firmaId,
        UrunTas urunTas,
        CancellationToken iptalToken = default);

    Task<bool> TasSilAsync(
        int firmaId,
        int urunId,
        int urunTasId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün taş satırlarını transaction içinde değiştirir (sil + ekle).
    /// </summary>
    Task TaslariGuncelleAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunTas> taslar,
        CancellationToken iptalToken = default);

    // —— Taş dışı bileşenler (altın dışı metal / diğer malzeme) ——

    Task<IReadOnlyList<UrunBilesen>> BilesenleriGetirAsync(
        int firmaId,
        int urunId,
        CancellationToken iptalToken = default);

    Task<int> BilesenEkleAsync(
        int firmaId,
        UrunBilesen bilesen,
        CancellationToken iptalToken = default);

    Task<bool> BilesenGuncelleAsync(
        int firmaId,
        UrunBilesen bilesen,
        CancellationToken iptalToken = default);

    Task<bool> BilesenSilAsync(
        int firmaId,
        int urunId,
        int bilesenId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün taş dışı bileşenlerini transaction içinde değiştirir (sil + ekle).
    /// </summary>
    Task BilesenleriGuncelleAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunBilesen> bilesenler,
        CancellationToken iptalToken = default);

    // —— Sertifika ——

    Task<IReadOnlyList<UrunSertifika>> SertifikalariGetirAsync(
        int firmaId,
        int urunId,
        bool? aktifMi = null,
        CancellationToken iptalToken = default);

    Task<UrunSertifika?> SertifikaGetirAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default);

    Task<int> SertifikaEkleAsync(
        int firmaId,
        UrunSertifika sertifika,
        CancellationToken iptalToken = default);

    Task<bool> SertifikaGuncelleAsync(
        int firmaId,
        UrunSertifika sertifika,
        CancellationToken iptalToken = default);

    Task<bool> SertifikaPasifYapAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default);

    Task<bool> SertifikaAktifeAlAsync(
        int firmaId,
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün sertifikalarını transaction içinde değiştirir (sil + ekle).
    /// </summary>
    Task SertifikalariDegistirAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunSertifika> sertifikalar,
        CancellationToken iptalToken = default);

    // —— Tanımlar (okuma) ——

    Task<IReadOnlyList<UrunGrubu>> UrunGruplariniGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<UrunGrubu?> UrunGrubuGetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    Task<bool> UrunGrubuKodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default);

    Task<int> UrunGrubuEkleAsync(UrunGrubu kayit, CancellationToken iptalToken = default);

    Task<bool> UrunGrubuGuncelleAsync(UrunGrubu kayit, CancellationToken iptalToken = default);

    /// <summary>Firma içinde bu gruba bağlı ürün var mı (fiziksel silme engeli).</summary>
    Task<bool> UrunGrubuKullaniliyorMuAsync(int firmaId, int urunGrubuId, CancellationToken iptalToken = default);

    Task<IReadOnlyList<Maden>> MadenleriGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<Ayar>> AyarlariGetirAsync(
        int firmaId,
        int? madenId = null,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<Ayar?> AyarGetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    /// <summary>Aynı firma + maden içinde (büyük/küçük harf duyarsız) mükerrer ayar kodu var mı?</summary>
    Task<bool> AyarKoduVarMiAsync(
        int firmaId, int madenId, string kod, int? haricId = null, CancellationToken iptalToken = default);

    Task<int> AyarOlusturAsync(Ayar ayar, CancellationToken iptalToken = default);

    /// <summary>VarsayilanMi true ise aynı madendeki diğer ayarların varsayılanlığını temizler.</summary>
    Task<bool> AyarGuncelleAsync(Ayar ayar, CancellationToken iptalToken = default);

    Task<IReadOnlyList<Birim>> BirimleriGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<IReadOnlyList<Marka>> MarkalariGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<Marka?> MarkaGetirAsync(int firmaId, int id, CancellationToken iptalToken = default);

    /// <summary>Firma içinde bu markaya bağlı ürün var mı (fiziksel silme engeli).</summary>
    Task<bool> MarkaKullaniliyorMuAsync(int firmaId, int markaId, CancellationToken iptalToken = default);

    Task<bool> MarkaKodVarMiAsync(
        int firmaId,
        string kod,
        int? haricId = null,
        CancellationToken iptalToken = default);

    Task<int> MarkaEkleAsync(Marka kayit, CancellationToken iptalToken = default);

    Task<bool> MarkaGuncelleAsync(Marka kayit, CancellationToken iptalToken = default);

    Task<IReadOnlyList<Tas>> TasTurleriniGetirAsync(
        int firmaId,
        bool? aktifMi = true,
        CancellationToken iptalToken = default);
}
