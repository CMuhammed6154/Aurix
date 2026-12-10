using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

/// <summary>
/// Stok bakiyesi ve stok hareketleri. Şube yetkisi JWT SubeId claim'lerinden.
/// Manuel giriş/çıkış, şube transferi; alış/satış kaynak tipleri sonraki maddelerde bağlanır.
/// </summary>
public sealed class StokYonetimServisi : IStokYonetimServisi
{
    private readonly IStokRepository _stokRepository;
    private readonly IUrunRepository _urunRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StokYonetimServisi(
        IStokRepository stokRepository,
        IUrunRepository urunRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _stokRepository = stokRepository;
        _urunRepository = urunRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<StokListeDto>> ListeleAsync(
        StokFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new StokFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<StokListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);

        var (liste, toplam) = await _stokRepository.ListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.Arama,
            subeId,
            filtre.UrunId,
            b,
            (s - 1) * b,
            iptalToken);

        return SayfalamaYardimcisi.Olustur(liste.Select(ListeDtoMap).ToList(), toplam, s, b);
    }

    public async Task<StokDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _stokRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return DetayDtoMap(satir);
    }

    public async Task<StokDto?> BakiyeGetirAsync(
        int subeId,
        int urunId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        SubeYetkisiniDogrula(subeId);

        if (urunId <= 0)
        {
            throw new AurixValidationException("Ürün zorunludur.");
        }

        var urun = await _urunRepository.GetirAsync(ctx.FirmaId, urunId, iptalToken);
        if (urun is null)
        {
            return null;
        }

        var mevcut = await _stokRepository.GetirSubeUrunAsync(ctx.FirmaId, subeId, urunId, iptalToken);
        if (mevcut is not null)
        {
            var detay = await _stokRepository.GetirAsync(ctx.FirmaId, mevcut.Id, iptalToken);
            if (detay is not null)
            {
                return DetayDtoMap(detay);
            }
        }

        return new StokDto
        {
            Id = 0,
            FirmaId = ctx.FirmaId,
            SubeId = subeId,
            UrunId = urun.Id,
            UrunNo = urun.UrunNo,
            UrunAdi = urun.UrunAdi,
            UrunAktifMi = urun.AktifMi,
            Miktar = 0,
            Gram = null,
            HasGram = null,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };
    }

    public async Task KritikEsikAyarlaAsync(
        int urunId,
        decimal? kritikStokMiktari,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        if (kritikStokMiktari is < 0)
        {
            throw new AurixValidationException("Kritik stok eşiği negatif olamaz.");
        }

        if (urunId <= 0 || !await _stokRepository.KritikEsikGuncelleAsync(
                ctx.FirmaId, urunId, kritikStokMiktari, iptalToken))
        {
            throw new AurixNotFoundException("Ürün bulunamadı.");
        }
    }

    public async Task<StokUrunOzetDto?> UrunOzetGetirAsync(
        int urunId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        if (urunId <= 0 || yetkili.Count == 0)
        {
            return null;
        }

        var urun = await _urunRepository.GetirAsync(ctx.FirmaId, urunId, iptalToken);
        if (urun is null)
        {
            return null;
        }

        var bakiyeler = await _stokRepository.UrunSubeBakiyeleriAsync(
            ctx.FirmaId, yetkili, urunId, iptalToken);
        var dtoListe = bakiyeler.Select(ListeDtoMap).ToList();

        return new StokUrunOzetDto
        {
            UrunId = urun.Id,
            UrunNo = urun.UrunNo,
            UrunAdi = urun.UrunAdi,
            ToplamMiktar = dtoListe.Sum(x => x.Miktar),
            ToplamGram = dtoListe.Any(x => x.Gram.HasValue)
                ? dtoListe.Sum(x => x.Gram ?? 0)
                : null,
            ToplamHasGram = dtoListe.Any(x => x.HasGram.HasValue)
                ? dtoListe.Sum(x => x.HasGram ?? 0)
                : null,
            SubeBakiyeleri = dtoListe
        };
    }

    public async Task<SayfalamaYanit<StokHareketListeDto>> HareketListeleAsync(
        StokHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new StokHareketFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<StokHareketListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var bitis = filtre.BitisTarihi?.Date.AddDays(1);

        var (liste, toplam) = await _stokRepository.HareketleriListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.UrunId,
            subeId,
            filtre.HareketTipi,
            filtre.KaynakTipi,
            filtre.BaslangicTarihi,
            bitis,
            b,
            (s - 1) * b,
            iptalToken);

        return SayfalamaYardimcisi.Olustur(liste.Select(HareketListeDtoMap).ToList(), toplam, s, b);
    }

    public async Task<StokHareketDto?> HareketGetirAsync(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _stokRepository.HareketGetirAsync(ctx.FirmaId, hareketId, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return HareketDetayDtoMap(satir);
    }

    public Task<StokHareketDto> ManuelGirisAsync(
        StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        ManuelHareketAsync(dto, StokHareketTipleri.ManuelGiris, iptalToken);

    public Task<StokHareketDto> ManuelCikisAsync(
        StokHareketManuelDto dto,
        CancellationToken iptalToken = default) =>
        ManuelHareketAsync(dto, StokHareketTipleri.ManuelCikis, iptalToken);

    public async Task<StokTransferSonucDto> TransferAsync(
        StokTransferDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            StokHareketKurallari.TransferSubeleriDogrula(dto.KaynakSubeId, dto.HedefSubeId);
            AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(
                ctx, KullaniciAl(), dto.KaynakSubeId, dto.HedefSubeId);

            if (!await _stokRepository.SubeVarMiAsync(dto.KaynakSubeId, iptalToken) ||
                !await _stokRepository.SubeVarMiAsync(dto.HedefSubeId, iptalToken))
            {
                throw new AurixValidationException("Kaynak veya hedef şube bulunamadı.");
            }

            var urun = await _urunRepository.GetirAsync(ctx.FirmaId, dto.UrunId, iptalToken)
                ?? throw new AurixValidationException("Ürün bulunamadı.");

            // Transfer edilen malın maliyeti kaynak şubenin güncel ağırlıklı ortalamasıdır;
            // hedef şube bu maliyeti kendi ortalamasıyla harmanlar (C-18 madde 9).
            var kaynakStok = await _stokRepository.GetirSubeUrunAsync(
                ctx.FirmaId, dto.KaynakSubeId, dto.UrunId, iptalToken);
            var transferBirimMaliyeti = kaynakStok?.BirimMaliyet ?? 0;

            var cikis = StokHareket.Olustur(
                ctx.FirmaId,
                dto.KaynakSubeId,
                dto.UrunId,
                StokHareketTipleri.TransferCikisi,
                dto.Miktar,
                dto.HareketTarihi,
                ctx.KullaniciId,
                dto.Gram,
                dto.HasGram,
                dto.Aciklama,
                StokHareketKaynakTipleri.SubeTransfer,
                kaynakId: null,
                urunAktifMi: urun.AktifMi,
                ayarId: urun.AyarId);

            var giris = StokHareket.Olustur(
                ctx.FirmaId,
                dto.HedefSubeId,
                dto.UrunId,
                StokHareketTipleri.TransferGirisi,
                dto.Miktar,
                dto.HareketTarihi,
                ctx.KullaniciId,
                dto.Gram,
                dto.HasGram,
                dto.Aciklama,
                StokHareketKaynakTipleri.SubeTransfer,
                kaynakId: null,
                urunAktifMi: urun.AktifMi,
                ayarId: urun.AyarId,
                birimMaliyet: transferBirimMaliyeti);

            var (cikisId, girisId) = await _stokRepository.TransferUygulaAsync(cikis, giris, iptalToken);

            // KaynakId = çıkış hareketi (grup referansı)
            // IlgiliHareketId zaten repository'de bağlandı
            var cikisDto = await _stokRepository.HareketGetirAsync(ctx.FirmaId, cikisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer çıkışı okunamadı.");
            var girisDto = await _stokRepository.HareketGetirAsync(ctx.FirmaId, girisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer girişi okunamadı.");

            return new StokTransferSonucDto
            {
                CikisHareket = HareketDetayDtoMap(cikisDto),
                GirisHareket = HareketDetayDtoMap(girisDto)
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixBusinessException(ex.Message);
        }
    }

    public async Task<StokHareketDto> KaynakliHareketUygulaAsync(
        int subeId,
        int urunId,
        string hareketTipi,
        string kaynakTipi,
        int kaynakId,
        decimal miktar,
        DateTime hareketTarihi,
        decimal? gram = null,
        decimal? hasGram = null,
        string? aciklama = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), subeId);

        try
        {
            if (!await _stokRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            var urun = await _urunRepository.GetirAsync(ctx.FirmaId, urunId, iptalToken)
                ?? throw new AurixValidationException("Ürün bulunamadı.");

            var hareket = StokHareket.Olustur(
                ctx.FirmaId,
                subeId,
                urunId,
                hareketTipi,
                miktar,
                hareketTarihi,
                ctx.KullaniciId,
                gram,
                hasGram,
                aciklama,
                kaynakTipi,
                kaynakId,
                urun.AktifMi,
                urun.AyarId);

            var id = await _stokRepository.HareketUygulaAsync(hareket, iptalToken);
            var kayit = await _stokRepository.HareketGetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Stok hareketi oluşturuldu ancak okunamadı.");
            return HareketDetayDtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixBusinessException(ex.Message);
        }
    }

    public Task<bool> KaynakHareketVarMiAsync(
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        return _stokRepository.KaynakHareketVarMiAsync(
            ctx.FirmaId, kaynakTipi, kaynakId, hareketTipi, iptalToken);
    }

    public async Task<StokHareketDto?> KaynakHareketGetirAsync(
        string kaynakTipi,
        int kaynakId,
        string hareketTipi,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var kayit = await _stokRepository.KaynakHareketGetirAsync(
            ctx.FirmaId, kaynakTipi, kaynakId, hareketTipi, iptalToken);
        return kayit is null ? null : HareketDetayDtoMap(kayit);
    }

    private async Task<StokHareketDto> ManuelHareketAsync(
        StokHareketManuelDto dto,
        string hareketTipi,
        CancellationToken iptalToken)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _stokRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            var urun = await _urunRepository.GetirAsync(ctx.FirmaId, dto.UrunId, iptalToken)
                ?? throw new AurixValidationException("Ürün bulunamadı.");

            var hareket = StokHareket.Olustur(
                ctx.FirmaId,
                subeId,
                dto.UrunId,
                hareketTipi,
                dto.Miktar,
                dto.HareketTarihi,
                ctx.KullaniciId,
                dto.Gram,
                dto.HasGram,
                dto.Aciklama,
                StokHareketKaynakTipleri.Manuel,
                kaynakId: null,
                urunAktifMi: urun.AktifMi,
                ayarId: urun.AyarId,
                birimMaliyet: dto.BirimMaliyet);

            var id = await _stokRepository.HareketUygulaAsync(hareket, iptalToken);
            var kayit = await _stokRepository.HareketGetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Stok hareketi oluşturuldu ancak okunamadı.");
            return HareketDetayDtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixBusinessException(ex.Message);
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private ClaimsPrincipal? KullaniciAl() => _httpContextAccessor.HttpContext?.User;

    private IReadOnlyList<int> YetkiliSubeleriAl()
    {
        var yetkili = KimlikYardimcisi.SubeIdleriAl(KullaniciAl());
        return yetkili.Count > 0 ? yetkili : Array.Empty<int>();
    }

    private void SubeYetkisiniDogrula(int subeId)
    {
        if (!KimlikYardimcisi.SubeYetkisiVarMi(KullaniciAl(), subeId))
        {
            throw new AurixSubeException(
                HataKodlari.SubeYetki,
                "Bu şube için yetkiniz yok.",
                403);
        }
    }

    private static int? SubeFiltresiCoz(IReadOnlyList<int> yetkili, int? subeId)
    {
        if (subeId is null or <= 0)
        {
            return null;
        }

        if (!yetkili.Contains(subeId.Value))
        {
            throw new AurixSubeException(
                HataKodlari.SubeYetki,
                "Seçilen şube için yetkiniz yok.",
                403);
        }

        return subeId.Value;
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };

    private static StokListeDto ListeDtoMap(StokListeSatir s) => new()
    {
        Id = s.Id,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        Miktar = s.Miktar,
        Gram = s.Gram,
        HasGram = s.HasGram,
        BirimMaliyet = s.BirimMaliyet,
        KritikStokMiktari = s.KritikStokMiktari
    };

    private static StokDto DetayDtoMap(StokDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        UrunAktifMi = s.UrunAktifMi,
        Miktar = s.Miktar,
        Gram = s.Gram,
        HasGram = s.HasGram,
        BirimMaliyet = s.BirimMaliyet,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi,
        GuncellemeTarihi = s.GuncellemeTarihi
    };

    private static StokHareketListeDto HareketListeDtoMap(StokHareketListeSatir s) => new()
    {
        Id = s.Id,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        HareketTipi = s.HareketTipi,
        Miktar = s.Miktar,
        Gram = s.Gram,
        HasGram = s.HasGram,
        AyarId = s.AyarId,
        AyarAdi = s.AyarAdi,
        OncekiStok = s.OncekiStok,
        SonrakiStok = s.SonrakiStok,
        IlgiliHareketId = s.IlgiliHareketId,
        HareketTarihi = s.HareketTarihi,
        KaynakTipi = s.KaynakTipi,
        KaynakId = s.KaynakId,
        Aciklama = s.Aciklama,
        OlusturanKullaniciId = s.OlusturanKullaniciId,
        BirimMaliyet = s.BirimMaliyet,
        ToplamMaliyet = s.ToplamMaliyet,
        HasMaliyeti = s.HasMaliyeti,
        IscilikMaliyeti = s.IscilikMaliyeti,
        TasMaliyeti = s.TasMaliyeti,
        DigerMaliyet = s.DigerMaliyet,
        KurDegeri = s.KurDegeri
    };

    private static StokHareketDto HareketDetayDtoMap(StokHareketDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        HareketTipi = s.HareketTipi,
        Miktar = s.Miktar,
        Gram = s.Gram,
        HasGram = s.HasGram,
        AyarId = s.AyarId,
        AyarAdi = s.AyarAdi,
        OncekiStok = s.OncekiStok,
        SonrakiStok = s.SonrakiStok,
        IlgiliHareketId = s.IlgiliHareketId,
        HareketTarihi = s.HareketTarihi,
        Aciklama = s.Aciklama,
        KaynakTipi = s.KaynakTipi,
        KaynakId = s.KaynakId,
        OlusturanKullaniciId = s.OlusturanKullaniciId,
        OlusturmaTarihi = s.OlusturmaTarihi,
        BirimMaliyet = s.BirimMaliyet,
        ToplamMaliyet = s.ToplamMaliyet,
        HasMaliyeti = s.HasMaliyeti,
        IscilikMaliyeti = s.IscilikMaliyeti,
        TasMaliyeti = s.TasMaliyeti,
        DigerMaliyet = s.DigerMaliyet,
        KurDegeri = s.KurDegeri
    };
}
