using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;

namespace Aurix.Application.Services;

/// <summary>
/// Cari iş akışı. Domain kuralları + repository; Infrastructure'a bağımlı değil.
/// </summary>
public sealed class CariYonetimServisi : ICariYonetimServisi
{
    private readonly ICariRepository _cariRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public CariYonetimServisi(
        ICariRepository cariRepository,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _cariRepository = cariRepository;
        _calismaContext = calismaContext;
    }

    public async Task<SayfalamaYanit<CariListeDto>> ListeleAsync(
        string? arama = null,
        string? cariTipi = null,
        bool? aktifMi = true,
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
            b,
            (s - 1) * b,
            iptalToken);

        var dtoListe = liste.Select(CariListeDtoMap).ToList();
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

        return new CariDetayDto
        {
            Cari = CariDtoMap(cari),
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
            await CariKoduBenzersizMiAsync(ctx.FirmaId, dto.CariKodu.Trim(), haricId: null, iptalToken);

            var cari = Cari.Olustur(
                ctx.FirmaId,
                dto.CariKodu,
                dto.Unvan,
                dto.CariTipi,
                ctx.KullaniciId,
                dto.VergiDairesi,
                dto.VergiNumarasi,
                dto.Telefon,
                dto.Email,
                dto.Aciklama);

            await _cariRepository.EkleAsync(cari, iptalToken);
            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, cari.Id, iptalToken)
                ?? throw new AurixBusinessException("Cari oluşturuldu ancak okunamadı.");
            return CariDtoMap(kayit);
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
            await CariKoduBenzersizMiAsync(ctx.FirmaId, dto.CariKodu.Trim(), haricId: id, iptalToken);

            cari.BilgileriGuncelle(
                dto.CariKodu,
                dto.Unvan,
                dto.CariTipi,
                ctx.KullaniciId,
                dto.VergiDairesi,
                dto.VergiNumarasi,
                dto.Telefon,
                dto.Email,
                dto.Aciklama);

            var ok = await _cariRepository.GuncelleAsync(cari, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Cari güncellenemedi.");
            }

            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            return CariDtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariDto> PasifYapAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var cari = await CariGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            cari.PasifeAl(ctx.KullaniciId);
            var ok = await _cariRepository.GuncelleAsync(cari, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Cari pasife alınamadı.");
            }

            var kayit = await _cariRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            return CariDtoMap(kayit);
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

    public async Task<SayfalamaYanit<CariHareketDto>> HareketleriListeleAsync(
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
        return SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);
    }

    // —— yardımcılar ——

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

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

    private async Task CariKoduBenzersizMiAsync(
        int firmaId,
        string cariKodu,
        int? haricId,
        CancellationToken iptalToken)
    {
        var (liste, _) = await _cariRepository.ListeleAsync(
            firmaId,
            arama: cariKodu,
            cariTipi: null,
            aktifMi: null,
            limit: 50,
            offset: 0,
            iptalToken);

        var cakisan = liste.FirstOrDefault(c =>
            string.Equals(c.CariKodu, cariKodu, StringComparison.OrdinalIgnoreCase) &&
            (!haricId.HasValue || c.Id != haricId.Value));

        if (cakisan is not null)
        {
            throw new AurixConflictException("Bu cari kodu firmada zaten kullanılıyor.");
        }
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

    private static CariListeDto CariListeDtoMap(Cari c) => new()
    {
        Id = c.Id,
        CariKodu = c.CariKodu,
        Unvan = c.Unvan,
        CariTipi = c.CariTipi,
        Telefon = c.Telefon,
        VergiNumarasi = c.VergiNumarasi,
        AktifMi = c.AktifMi
    };

    private static CariDto CariDtoMap(Cari c) => new()
    {
        Id = c.Id,
        FirmaId = c.FirmaId,
        CariKodu = c.CariKodu,
        Unvan = c.Unvan,
        CariTipi = c.CariTipi,
        VergiDairesi = c.VergiDairesi,
        VergiNumarasi = c.VergiNumarasi,
        Telefon = c.Telefon,
        Email = c.Email,
        Aciklama = c.Aciklama,
        AktifMi = c.AktifMi,
        OlusturanKullaniciId = c.OlusturanKullaniciId,
        OlusturmaTarihi = c.OlusturmaTarihi,
        GuncelleyenKullaniciId = c.GuncelleyenKullaniciId,
        GuncellemeTarihi = c.GuncellemeTarihi
    };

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
