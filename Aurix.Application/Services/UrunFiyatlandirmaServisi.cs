using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Application.Services;

/// <summary>
/// Ürün maliyet + satış fiyatı + kârlılık (C3) — merkezi hesaplama motorunu (C1) ve
/// kur altyapısını (C2) kullanır. Maliyet hesabı Has kuru ALIŞ, otomatik satış fiyatı
/// Has kuru SATIŞ tarafı üzerinden kurulur.
/// </summary>
public interface IUrunFiyatlandirmaServisi
{
    Task<UrunMaliyetFiyatDto> HesaplaAsync(int urunId, CancellationToken iptalToken = default);

    /// <summary>
    /// Ürünün kendi SatisFiyatiTipi/Degeri'ni göz ardı ederek verilen yöntem+değer (ve istenirse
    /// işçilik tutarı override'ı) ile anlık fiyat hesaplar — kalıcı yazmaz (C7, fiyat listesi
    /// önizleme/çözümlemesi için). <paramref name="satisFiyatiTipi"/> merkezi motorun kabul
    /// ettiği (<see cref="Aurix.Domain.ValueObjects.UrunSatisFiyatiTipleri"/>) bir değer olmalıdır.
    /// </summary>
    Task<UrunMaliyetFiyatDto> HesaplaOzelAsync(
        int urunId,
        string satisFiyatiTipi,
        decimal? satisFiyatiDegeri,
        decimal? iscilikTutariOverride = null,
        CancellationToken iptalToken = default);

    /// <summary>Kullanıcı onayıyla fiyat tipini/değerini değiştirir ve sonucu kalıcı yazar.</summary>
    Task<UrunDto> FiyatGuncelleAsync(
        int urunId, UrunFiyatGuncelleDto dto, CancellationToken iptalToken = default);

    /// <summary>
    /// Otomatik/MaliyetYuzdeKar/MaliyetSabitKar tipli aktif ürünleri güncel kur ve maliyetle
    /// yeniden hesaplar. Sabit (manuel) tipli ürünlere dokunmaz.
    /// </summary>
    Task<UrunTopluFiyatGuncelleSonucDto> TopluGuncelleAsync(CancellationToken iptalToken = default);

    Task<IReadOnlyList<UrunFiyatGecmisiDto>> GecmisGetirAsync(int urunId, CancellationToken iptalToken = default);
}

public sealed class UrunFiyatlandirmaServisi : IUrunFiyatlandirmaServisi
{
    private readonly IUrunRepository _urunRepository;
    private readonly IUrunYonetimServisi _urunYonetimServisi;
    private readonly IKurRepository _kurRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public UrunFiyatlandirmaServisi(
        IUrunRepository urunRepository,
        IUrunYonetimServisi urunYonetimServisi,
        IKurRepository kurRepository,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _urunRepository = urunRepository;
        _urunYonetimServisi = urunYonetimServisi;
        _kurRepository = kurRepository;
        _calismaContext = calismaContext;
    }

    public async Task<UrunMaliyetFiyatDto> HesaplaAsync(int urunId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            return await HesaplaIcAsync(
                ctx.FirmaId, urun, urun.SatisFiyatiTipi, urun.SatisFiyatiDegeri, iscilikOverride: null, iptalToken);
        }
        catch (DomainException ex)
        {
            throw new AurixValidationException(ex.Message);
        }
    }

    public async Task<UrunMaliyetFiyatDto> HesaplaOzelAsync(
        int urunId,
        string satisFiyatiTipi,
        decimal? satisFiyatiDegeri,
        decimal? iscilikTutariOverride = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            return await HesaplaIcAsync(
                ctx.FirmaId, urun, satisFiyatiTipi, satisFiyatiDegeri, iscilikTutariOverride, iptalToken);
        }
        catch (DomainException ex)
        {
            throw new AurixValidationException(ex.Message);
        }
    }

    public async Task<UrunDto> FiyatGuncelleAsync(
        int urunId, UrunFiyatGuncelleDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            var eskiMaliyet = urun.GuncelMaliyet;
            var eskiSatisFiyati = urun.GuncelSatisFiyati;

            var sonuc = await HesaplaIcAsync(
                ctx.FirmaId, urun, dto.SatisFiyatiTipi, dto.SatisFiyatiDegeri, iscilikOverride: null, iptalToken);

            urun.SatisFiyatiTipi = UrunSatisFiyatiTipleri.Dogrula(dto.SatisFiyatiTipi);
            urun.SatisFiyatiDegeri = dto.SatisFiyatiDegeri;
            urun.FiyatGuncelle(sonuc.SatisFiyati, sonuc.ToplamMaliyet, ctx.KullaniciId);

            var ok = await _urunRepository.FiyatGuncelleAsync(urun, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Ürün fiyatı güncellenemedi.");
            }

            await _urunRepository.FiyatGecmisiEkleAsync(
                ctx.FirmaId, urun.Id, urun.SatisFiyatiTipi,
                eskiMaliyet, sonuc.ToplamMaliyet, eskiSatisFiyati, sonuc.SatisFiyati,
                "Manuel", ctx.KullaniciId, iptalToken);

            var detay = await _urunYonetimServisi.GetirAsync(urunId, iptalToken)
                ?? throw new AurixBusinessException("Ürün fiyatı güncellendi ancak okunamadı.");
            return detay.Urun;
        }
        catch (DomainException ex)
        {
            throw new AurixValidationException(ex.Message);
        }
    }

    public async Task<UrunTopluFiyatGuncelleSonucDto> TopluGuncelleAsync(CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var sonuc = new UrunTopluFiyatGuncelleSonucDto();

        var urunler = await _urunRepository.OtomatikFiyatliUrunleriGetirAsync(ctx.FirmaId, iptalToken);
        foreach (var urun in urunler)
        {
            if (iptalToken.IsCancellationRequested) break;

            try
            {
                var eskiMaliyet = urun.GuncelMaliyet;
                var eskiSatisFiyati = urun.GuncelSatisFiyati;

                var hesap = await HesaplaIcAsync(
                    ctx.FirmaId, urun, urun.SatisFiyatiTipi, urun.SatisFiyatiDegeri, iscilikOverride: null, iptalToken);

                urun.FiyatGuncelle(hesap.SatisFiyati, hesap.ToplamMaliyet, ctx.KullaniciId);
                var ok = await _urunRepository.FiyatGuncelleAsync(urun, iptalToken);
                if (!ok)
                {
                    sonuc.AtlananSayisi++;
                    continue;
                }

                await _urunRepository.FiyatGecmisiEkleAsync(
                    ctx.FirmaId, urun.Id, urun.SatisFiyatiTipi,
                    eskiMaliyet, hesap.ToplamMaliyet, eskiSatisFiyati, hesap.SatisFiyati,
                    "TopluGuncelleme", ctx.KullaniciId, iptalToken);
                sonuc.GuncellenenSayisi++;
            }
            catch (DomainException)
            {
                sonuc.HataliSayisi++;
            }
        }

        return sonuc;
    }

    public async Task<IReadOnlyList<UrunFiyatGecmisiDto>> GecmisGetirAsync(
        int urunId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        return await _urunRepository.FiyatGecmisiListeleAsync(ctx.FirmaId, urunId, 50, iptalToken);
    }

    private async Task<UrunMaliyetFiyatDto> HesaplaIcAsync(
        int firmaId, Urun urun, string satisFiyatiTipi, decimal? satisFiyatiDegeri,
        decimal? iscilikOverride, CancellationToken ct)
    {
        decimal? milyem = null;
        if (urun.AyarId is > 0)
        {
            milyem = await _kurRepository.AyarMilyemGetirAsync(firmaId, urun.AyarId.Value, ct);
        }

        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(urun.Gram, milyem);

        var hasKur = await _kurRepository.GuncelGetirAsync(firmaId, "HAS", KurTurleri.Altin, null, ct);
        decimal? hasKuruAlis = hasKur?.Alis;
        decimal? hasKuruSatis = hasKur?.Satis;

        var altinMaliyeti = hasGram is > 0 && hasKuruAlis is > 0
            ? KuyumculukHesapKurallari.ParaYuvarla(hasGram.Value * hasKuruAlis.Value)
            : 0m;
        var altinSatisDegeri = hasGram is > 0 && hasKuruSatis is > 0
            ? KuyumculukHesapKurallari.ParaYuvarla(hasGram.Value * hasKuruSatis.Value)
            : 0m;

        // Fire — yalnızca "Maliyet" veya "Uretim" aşaması seçiliyse burada (tek yerde) uygulanır;
        // "Alis" aşaması AlisYonetimServisi'nde ayrıca uygulanır — bir ürün aynı anda yalnızca TEK
        // aşamaya sahip olabileceğinden (FireAsamasi) aynı fire iki kez uygulanamaz.
        var fireBuradaUygulanirMi =
            urun.FireAsamasi is FireAsamalari.Maliyet or FireAsamalari.Uretim;
        var fireMiktari = fireBuradaUygulanirMi && milyem.HasValue
            ? KuyumculukHesapKurallari.FireMiktariHesapla(urun.FireHesapTipi, urun.FireDegeri ?? 0m, urun.Gram ?? 0m)
            : 0m;
        var fireMaliyeti = fireMiktari > 0 && milyem.HasValue && hasKuruAlis is > 0
            ? KuyumculukHesapKurallari.FireMaliyetiHesapla(fireMiktari, milyem.Value, hasKuruAlis.Value)
            : 0m;

        var iscilik = iscilikOverride ?? urun.IscilikTutari ?? 0m;
        var toplamMaliyet = KuyumculukHesapKurallari.ParaYuvarla(
            KuyumculukHesapKurallari.KalemBrutToplamHesapla(
                1m, altinMaliyeti, iscilik, urun.TasMaliyeti, urun.DigerMaliyet) + fireMaliyeti);
        var otomatikFiyat = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, altinSatisDegeri, iscilik, urun.TasMaliyeti, urun.DigerMaliyet);

        var satisFiyati = KuyumculukHesapKurallari.SatisFiyatiHesapla(
            satisFiyatiTipi, toplamMaliyet,
            sabitFiyat: satisFiyatiDegeri,
            karOrani: satisFiyatiDegeri,
            karTutari: satisFiyatiDegeri,
            otomatikFiyat: otomatikFiyat);

        var (brutKar, karMarji, karOrani) = KuyumculukHesapKurallari.KarHesapla(toplamMaliyet, satisFiyati);

        return new UrunMaliyetFiyatDto
        {
            UrunId = urun.Id,
            BrutGram = urun.BrutGram,
            TasGram = urun.TasGram,
            DigerBilesenGram = urun.DigerBilesenGram,
            Gram = urun.Gram,
            Milyem = milyem,
            HasGram = hasGram,
            HasKuruAlis = hasKuruAlis,
            HasKuruSatis = hasKuruSatis,
            AltinMaliyeti = altinMaliyeti,
            IscilikMaliyeti = KuyumculukHesapKurallari.ParaYuvarla(iscilik),
            TasMaliyeti = urun.TasMaliyeti,
            DigerMaliyet = urun.DigerMaliyet,
            FireMiktariGram = fireMiktari,
            FireMaliyeti = fireMaliyeti,
            ToplamMaliyet = toplamMaliyet,
            SatisFiyatiTipi = UrunSatisFiyatiTipleri.Dogrula(satisFiyatiTipi),
            SatisFiyati = satisFiyati,
            BrutKar = brutKar,
            KarMarjiYuzde = karMarji,
            KarOraniYuzde = karOrani
        };
    }

    private async Task<Urun> UrunGetirVeyaHataAsync(int firmaId, int urunId, CancellationToken ct) =>
        await _urunRepository.GetirAsync(firmaId, urunId, ct)
            ?? throw new AurixNotFoundException("Ürün bulunamadı.");

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();
}
