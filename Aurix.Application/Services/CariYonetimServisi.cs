using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Aurix.Application.Services;

/// <summary>
/// Cari iş akışı. Domain kuralları + repository; Infrastructure'a bağımlı değil.
/// </summary>
public sealed class CariYonetimServisi : ICariYonetimServisi
{
    private readonly ICariRepository _cariRepository;
    private readonly ICariGrubuRepository _cariGrubuRepository;
    private readonly IFiyatListesiRepository _fiyatListesiRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CariYonetimServisi(
        ICariRepository cariRepository,
        ICariGrubuRepository cariGrubuRepository,
        IFiyatListesiRepository fiyatListesiRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _cariRepository = cariRepository;
        _cariGrubuRepository = cariGrubuRepository;
        _fiyatListesiRepository = fiyatListesiRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<CariListeDto>> ListeleAsync(
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
        bool? musteriMi = null,
        bool? tedarikciMi = null,
        int sayfa = 1,
        int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _cariRepository.ListeleAsync(
            ctx.FirmaId,
            arama,
            cariTipi,
            aktifMi,
            musteriMi,
            tedarikciMi,
            b,
            (s - 1) * b,
            iptalToken);

        var grupAdlari = await GrupAdlariYukleAsync(ctx.FirmaId, iptalToken);
        var dtoListe = liste.Select(c => CariListeDtoMap(c, grupAdlari)).ToList();

        if (dtoListe.Count > 0)
        {
            var idler = dtoListe.Select(d => d.Id).ToList();
            var bakiyeler = await _cariRepository.TopluNetBakiyeHesaplaAsync(ctx.FirmaId, idler, iptalToken);
            foreach (var d in dtoListe)
            {
                d.Bakiye = bakiyeler.TryGetValue(d.Id, out var net) ? net : 0m;
            }
        }

        return SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);
    }

    public async Task<CariDetayDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var cari = await _cariRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (cari is null)
        {
            return null;
        }

        var adresler = await _cariRepository.AdresleriGetirAsync(ctx.FirmaId, id, iptalToken);
        var yetkililer = await _cariRepository.YetkilileriGetirAsync(ctx.FirmaId, id, iptalToken);
        var (borc, alacak) = await _cariRepository.BakiyeHesaplaAsync(ctx.FirmaId, id, iptalToken: iptalToken);

        var grupAdlari = await GrupAdlariYukleAsync(ctx.FirmaId, iptalToken);
        var cariDto = await CariDtoMapAsync(cari, grupAdlari, ctx.FirmaId, iptalToken);
        cariDto.Bakiye = borc - alacak;

        return new CariDetayDto
        {
            Cari = cariDto,
            Adresler = adresler.Select(AdresDtoMap).ToList(),
            Yetkililer = yetkililer.Select(YetkiliDtoMap).ToList()
        };
    }

    public async Task<CariDto> OlusturAsync(CariOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var cariNo = await _cariRepository.SonrakiCariNoUretAsync(ctx.FirmaId, iptalToken);
            await CariGrubuDogrulaAsync(ctx.FirmaId, dto.CariGrubuId, yeniKayitIcinAktifOlmali: true, iptalToken);
            await FiyatListesiDogrulaAsync(ctx.FirmaId, dto.FiyatListesiId, iptalToken);

            var cari = Cari.Olustur(
                ctx.FirmaId,
                cariNo,
                dto.CariTipi,
                ctx.KullaniciId,
                dto.AdSoyad,
                dto.FirmaAdi,
                dto.Unvan,
                dto.KisaAdi,
                dto.VergiDairesi,
                dto.VergiNumarasi,
                dto.TcKimlikNo,
                dto.Telefon,
                dto.Telefon2,
                dto.Email,
                dto.WebSitesi,
                dto.CariGrubuId,
                dto.OzelKod1,
                dto.OzelKod2,
                dto.RiskLimiti,
                dto.VadeGun,
                dto.Aciklama,
                dto.MusteriMi,
                dto.TedarikciMi,
                dto.FiyatListesiId,
                dto.OzelIndirimOrani);

            await _cariRepository.EkleAsync(cari, iptalToken);
            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, cari.Id, iptalToken)
                ?? throw new AurixBusinessException("Cari oluşturuldu ancak okunamadı.");
            var grupAdlari = await GrupAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return await CariDtoMapAsync(kayit, grupAdlari, ctx.FirmaId, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariDto> GuncelleAsync(
        int id,
        CariGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            await CariGrubuDogrulaAsync(ctx.FirmaId, dto.CariGrubuId, yeniKayitIcinAktifOlmali: false, iptalToken);
            await FiyatListesiDogrulaAsync(ctx.FirmaId, dto.FiyatListesiId, iptalToken);

            cari.BilgileriGuncelle(
                dto.CariTipi,
                ctx.KullaniciId,
                dto.AdSoyad,
                dto.FirmaAdi,
                dto.Unvan,
                dto.KisaAdi,
                dto.VergiDairesi,
                dto.VergiNumarasi,
                dto.TcKimlikNo,
                dto.Telefon,
                dto.Telefon2,
                dto.Email,
                dto.WebSitesi,
                dto.CariGrubuId,
                dto.OzelKod1,
                dto.OzelKod2,
                dto.RiskLimiti,
                dto.VadeGun,
                dto.Aciklama,
                dto.MusteriMi,
                dto.TedarikciMi,
                dto.FiyatListesiId,
                dto.OzelIndirimOrani);

            var ok = await _cariRepository.GuncelleAsync(cari, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Cari güncellenemedi.");
            }

            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            var grupAdlari = await GrupAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return await CariDtoMapAsync(kayit, grupAdlari, ctx.FirmaId, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariDto> PasifYapAsync(int id, CancellationToken iptalToken = default)
    {
        return await AktifPasifAyarlaAsync(id, aktifMi: false, iptalToken);
    }

    public async Task<CariDto> AktifPasifAyarlaAsync(
        int id,
        bool aktifMi,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            if (aktifMi)
            {
                cari.AktifeAl(ctx.KullaniciId);
            }
            else
            {
                cari.PasifeAl(ctx.KullaniciId);
            }

            var ok = await _cariRepository.GuncelleAsync(cari, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Cari durum güncellenemedi.");
            }

            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            var grupAdlari = await GrupAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return await CariDtoMapAsync(kayit, grupAdlari, ctx.FirmaId, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task SilAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await CariGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            var kullanimVar = await _cariRepository.KullanimVarMiAsync(ctx.FirmaId, id, iptalToken);
            CariKurallari.SilinebilirOlmali(kullanimVar);

            var ok = await _cariRepository.SilAsync(ctx.FirmaId, id, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Cari silinemedi.");
            }
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<CariAdresDto>> AdresListeleAsync(
        int cariId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);
        var liste = await _cariRepository.AdresleriGetirAsync(ctx.FirmaId, cariId, iptalToken);
        return liste.Select(AdresDtoMap).ToList();
    }

    public async Task<CariAdresDto> AdresEkleAsync(
        int cariId,
        CariAdresOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var adres = CariAdres.Olustur(
                cariId,
                dto.AdresTipi,
                dto.Adres,
                dto.Il,
                dto.Ilce,
                dto.VarsayilanMi);

            await _cariRepository.AdresEkleAsync(ctx.FirmaId, adres, iptalToken);
            return AdresDtoMap(adres);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixNotFoundException(ex.Message);
        }
    }

    public async Task<CariAdresDto> AdresGuncelleAsync(
        int cariId,
        int adresId,
        CariAdresGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var adres = CariAdres.Olustur(cariId, dto.AdresTipi, dto.Adres, dto.Il, dto.Ilce, dto.VarsayilanMi);
            adres.Id = adresId;

            var ok = await _cariRepository.AdresGuncelleAsync(ctx.FirmaId, adres, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Adres bulunamadı.");
            }

            return AdresDtoMap(adres);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task AdresSilAsync(int cariId, int adresId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var ok = await _cariRepository.AdresSilAsync(ctx.FirmaId, cariId, adresId, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Adres bulunamadı.");
            }
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<CariYetkiliDto>> YetkiliListeleAsync(
        int cariId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);
        var liste = await _cariRepository.YetkilileriGetirAsync(ctx.FirmaId, cariId, iptalToken);
        return liste.Select(YetkiliDtoMap).ToList();
    }

    public async Task<CariYetkiliDto> YetkiliEkleAsync(
        int cariId,
        CariYetkiliOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var yetkili = CariYetkili.Olustur(cariId, dto.AdSoyad, dto.Telefon, dto.Email, dto.Aciklama);
            await _cariRepository.YetkiliEkleAsync(ctx.FirmaId, yetkili, iptalToken);
            return YetkiliDtoMap(yetkili);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixNotFoundException(ex.Message);
        }
    }

    public async Task<CariYetkiliDto> YetkiliGuncelleAsync(
        int cariId,
        int yetkiliId,
        CariYetkiliGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var yetkili = CariYetkili.Olustur(cariId, dto.AdSoyad, dto.Telefon, dto.Email, dto.Aciklama);
            yetkili.Id = yetkiliId;

            var ok = await _cariRepository.YetkiliGuncelleAsync(ctx.FirmaId, yetkili, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Yetkili bulunamadı.");
            }

            return YetkiliDtoMap(yetkili);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task YetkiliSilAsync(int cariId, int yetkiliId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);
            var ok = await _cariRepository.YetkiliSilAsync(ctx.FirmaId, cariId, yetkiliId, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Yetkili bulunamadı.");
            }
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariHareketSayfaDto> HareketleriListeleAsync(
        int? cariId = null,
        int? subeId = null,
        DateTime? baslangicTarihi = null,
        DateTime? bitisTarihi = null,
        string? hareketTipi = null,
        int sayfa = 1,
        int sayfaBoyutu = 20,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var hedefSubeId = SubeFiltresiCoz(ctx, subeId);

        if (cariId is > 0)
        {
            await CariGetirVeyaHataAsync(ctx.FirmaId, cariId.Value, iptalToken);
        }

        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _cariRepository.HareketleriListeleAsync(
            ctx.FirmaId,
            cariId,
            hedefSubeId,
            baslangicTarihi,
            bitisTarihi,
            hareketTipi,
            b,
            (s - 1) * b,
            iptalToken);

        var dtoListe = liste.Select(HareketDtoMap).ToList();
        var sayfaYanit = SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);

        var bakiye = new CariBakiyeDto();
        if (cariId is > 0)
        {
            var (borc, alacak) = await _cariRepository.BakiyeHesaplaAsync(
                ctx.FirmaId,
                cariId.Value,
                hedefSubeId,
                baslangicTarihi,
                bitisTarihi,
                hareketTipi,
                iptalToken);
            bakiye = new CariBakiyeDto { ToplamBorc = borc, ToplamAlacak = alacak, NetBakiye = borc - alacak };
        }

        return new CariHareketSayfaDto
        {
            ToplamKayit = sayfaYanit.ToplamKayit,
            Sayfa = sayfaYanit.Sayfa,
            SayfaBoyutu = sayfaYanit.SayfaBoyutu,
            ToplamSayfa = sayfaYanit.ToplamSayfa,
            Veriler = sayfaYanit.Veriler,
            Bakiye = bakiye
        };
    }

    public async Task<CariHareketDto> HareketEkleAsync(
        int cariId,
        CariHareketOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        // Şube-bağımlı yazma: aktif şube + JWT yetki (body SubeId yok; defense-in-depth)
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), ctx.AktifSubeId);
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, cariId, iptalToken);

        try
        {
            CariKurallari.IslemIcinAktifOlmali(cari);

            var hareket = CariHareket.Olustur(
                ctx.FirmaId,
                ctx.AktifSubeId,
                cariId,
                dto.HareketTarihi,
                dto.HareketTipi,
                dto.Borc,
                dto.Alacak,
                ctx.KullaniciId,
                dto.Aciklama,
                kaynakTipi: "Manuel");

            hareket.AktifCariIcinDogrula(cari);

            await _cariRepository.HareketEkleAsync(hareket, iptalToken);
            return HareketDtoMap(hareket);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    // —— yardımcılar ——

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private ClaimsPrincipal? KullaniciAl() => _httpContextAccessor.HttpContext?.User;

    /// <summary>
    /// Hareket şube filtresi: null → aktif şube; farklı şube → yetki hatası.
    /// </summary>
    private static int SubeFiltresiCoz(FirmaCalismaContext ctx, int? subeId)
    {
        if (subeId is null)
        {
            return ctx.AktifSubeId;
        }

        if (subeId.Value != ctx.AktifSubeId)
        {
            throw new AurixSubeException(
                HataKodlari.SubeYetki,
                "Seçilen şube için yetkiniz yok veya aktif şube ile uyuşmuyor.",
                403);
        }

        return subeId.Value;
    }

    private async Task<Cari> CariGetirVeyaHataAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken)
    {
        var cari = await _cariRepository.GetirAsync(firmaId, id, iptalToken);
        if (cari is null)
        {
            throw new AurixNotFoundException("Cari bulunamadı.");
        }

        return cari;
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException when ex.Kod == DomainHataKodlari.PasifKayit
                => new AurixBusinessException(ex.Message, HataKodlari.Business),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };

    private static CariListeDto CariListeDtoMap(
        Cari c,
        IReadOnlyDictionary<int, string> grupAdlari) => new()
    {
        Id = c.Id,
        CariNo = c.CariNo,
        CariTipi = c.CariTipi,
        MusteriMi = c.MusteriMi,
        TedarikciMi = c.TedarikciMi,
        TicariRolEtiket = c.TicariRolEtiket,
        GorunenAd = c.GorunenAd,
        AdSoyad = c.AdSoyad,
        FirmaAdi = c.FirmaAdi,
        Unvan = c.Unvan,
        KisaAdi = c.KisaAdi,
        Telefon = c.Telefon,
        Email = c.Email,
        VergiNumarasi = c.VergiNumarasi,
        CariGrubuId = c.CariGrubuId,
        CariGrubuAdi = GrupAdiAl(grupAdlari, c.CariGrubuId),
        AktifMi = c.AktifMi
    };

    private async Task<CariDto> CariDtoMapAsync(
        Cari c,
        IReadOnlyDictionary<int, string> grupAdlari,
        int firmaId,
        CancellationToken iptalToken)
    {
        string? fiyatListesiAdi = null;
        if (c.FiyatListesiId is > 0)
        {
            var fl = await _fiyatListesiRepository.GetirAsync(firmaId, c.FiyatListesiId.Value, iptalToken);
            fiyatListesiAdi = fl?.Ad;
        }

        return new CariDto
        {
            Id = c.Id,
            FirmaId = c.FirmaId,
            CariNo = c.CariNo,
            CariTipi = c.CariTipi,
            MusteriMi = c.MusteriMi,
            TedarikciMi = c.TedarikciMi,
            TicariRolEtiket = c.TicariRolEtiket,
            AdSoyad = c.AdSoyad,
            FirmaAdi = c.FirmaAdi,
            Unvan = c.Unvan,
            KisaAdi = c.KisaAdi,
            GorunenAd = c.GorunenAd,
            VergiDairesi = c.VergiDairesi,
            VergiNumarasi = c.VergiNumarasi,
            TcKimlikNo = c.TcKimlikNo,
            Telefon = c.Telefon,
            Telefon2 = c.Telefon2,
            Email = c.Email,
            WebSitesi = c.WebSitesi,
            CariGrubuId = c.CariGrubuId,
            CariGrubuAdi = GrupAdiAl(grupAdlari, c.CariGrubuId),
            OzelKod1 = c.OzelKod1,
            OzelKod2 = c.OzelKod2,
            RiskLimiti = c.RiskLimiti,
            VadeGun = c.VadeGun,
            FiyatListesiId = c.FiyatListesiId,
            FiyatListesiAdi = fiyatListesiAdi,
            OzelIndirimOrani = c.OzelIndirimOrani,
            Aciklama = c.Aciklama,
            AktifMi = c.AktifMi,
            OlusturanKullaniciId = c.OlusturanKullaniciId,
            OlusturmaTarihi = c.OlusturmaTarihi,
            GuncelleyenKullaniciId = c.GuncelleyenKullaniciId,
            GuncellemeTarihi = c.GuncellemeTarihi
        };
    }

    private async Task<IReadOnlyDictionary<int, string>> GrupAdlariYukleAsync(
        int firmaId,
        CancellationToken iptalToken)
    {
        var liste = await _cariGrubuRepository.ListeleAsync(firmaId, aktifMi: null, iptalToken);
        return liste.ToDictionary(g => g.Id, g => g.Ad);
    }

    private static string GrupAdiAl(IReadOnlyDictionary<int, string> sozluk, int? id) =>
        id is > 0 && sozluk.TryGetValue(id.Value, out var ad) ? ad : string.Empty;

    /// <summary>
    /// Tenant izolasyonu: grup bu firmaya ait olmalı.
    /// Yeni cari için pasif grup reddedilir; güncellemede mevcut (pasif) ilişki korunabilir.
    /// </summary>
    private async Task CariGrubuDogrulaAsync(
        int firmaId,
        int? cariGrubuId,
        bool yeniKayitIcinAktifOlmali,
        CancellationToken iptalToken)
    {
        if (cariGrubuId is null or <= 0)
        {
            return;
        }

        var grup = await _cariGrubuRepository.GetirAsync(firmaId, cariGrubuId.Value, iptalToken);
        if (grup is null)
        {
            throw new AurixValidationException("Seçilen cari grubu bulunamadı.");
        }

        if (yeniKayitIcinAktifOlmali && !grup.AktifMi)
        {
            throw new AurixValidationException("Pasif cari grubu ile yeni cari oluşturulamaz.");
        }
    }

    /// <summary>Tenant izolasyonu: fiyat listesi bu firmaya ait olmalı (C7).</summary>
    private async Task FiyatListesiDogrulaAsync(int firmaId, int? fiyatListesiId, CancellationToken iptalToken)
    {
        if (fiyatListesiId is null or <= 0)
        {
            return;
        }

        var fl = await _fiyatListesiRepository.GetirAsync(firmaId, fiyatListesiId.Value, iptalToken);
        if (fl is null)
        {
            throw new AurixValidationException("Seçilen fiyat listesi bulunamadı.");
        }
    }

    private static CariAdresDto AdresDtoMap(CariAdres a) => new()
    {
        Id = a.Id,
        CariId = a.CariId,
        AdresTipi = a.AdresTipi,
        Adres = a.Adres,
        Il = a.Il,
        Ilce = a.Ilce,
        VarsayilanMi = a.VarsayilanMi
    };

    private static CariYetkiliDto YetkiliDtoMap(CariYetkili y) => new()
    {
        Id = y.Id,
        CariId = y.CariId,
        AdSoyad = y.AdSoyad,
        Telefon = y.Telefon,
        Email = y.Email,
        Aciklama = y.Aciklama
    };

    private static CariHareketDto HareketDtoMap(CariHareket h) => new()
    {
        Id = h.Id,
        FirmaId = h.FirmaId,
        SubeId = h.SubeId,
        CariId = h.CariId,
        HareketTarihi = h.HareketTarihi,
        HareketTipi = h.HareketTipi,
        Aciklama = h.Aciklama,
        Borc = h.Borc,
        Alacak = h.Alacak,
        KaynakTipi = h.KaynakTipi,
        KaynakId = h.KaynakId,
        OlusturanKullaniciId = h.OlusturanKullaniciId,
        OlusturmaTarihi = h.OlusturmaTarihi
    };
}
