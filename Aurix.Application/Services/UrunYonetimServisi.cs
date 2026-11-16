using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Application.Services;

/// <summary>
/// Ürün iş akışı. Domain kuralları + repository; Infrastructure'a bağımlı değil.
/// Ürün kartı firma bazlıdır (SubeId yok).
/// </summary>
public sealed class UrunYonetimServisi : IUrunYonetimServisi
{
    private readonly IUrunRepository _urunRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public UrunYonetimServisi(
        IUrunRepository urunRepository,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _urunRepository = urunRepository;
        _calismaContext = calismaContext;
    }

    public async Task<SayfalamaYanit<UrunListeDto>> ListeleAsync(
        UrunFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        filtre ??= new UrunFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        var (liste, toplam) = await _urunRepository.ListeleAsync(
            ctx.FirmaId,
            filtre.Arama,
            filtre.UrunNo,
            filtre.UrunAdi,
            filtre.UrunTipi,
            filtre.UrunGrubuId,
            filtre.MadenId,
            filtre.AyarId,
            filtre.AktifMi,
            b,
            (s - 1) * b,
            iptalToken);

        var dtoListe = new List<UrunListeDto>(liste.Count);
        if (liste.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);
        }

        var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
        foreach (var u in liste)
        {
            dtoListe.Add(UrunListeDtoMap(u, adlar));
        }

        return SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);
    }

    public async Task<UrunDetayDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var urun = await _urunRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (urun is null)
        {
            return null;
        }

        var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
        var barkodlar = await _urunRepository.BarkodlariGetirAsync(ctx.FirmaId, id, iptalToken);
        var taslar = await _urunRepository.TaslariGetirAsync(ctx.FirmaId, id, iptalToken);
        var sertifikalar = await _urunRepository.SertifikalariGetirAsync(ctx.FirmaId, id, aktifMi: null, iptalToken);

        return new UrunDetayDto
        {
            Urun = UrunDtoMap(urun, adlar),
            Barkodlar = barkodlar.Select(BarkodDtoMap).ToList(),
            Taslar = taslar.Select(t => TasDtoMap(t, adlar)).ToList(),
            Sertifikalar = sertifikalar.Select(SertifikaDtoMap).ToList()
        };
    }

    public async Task<UrunDto> OlusturAsync(UrunOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var (ayarMadenId, ayarMilyem) = await IliskileriDogrulaAsync(
                ctx.FirmaId,
                dto.UrunTipi,
                dto.UrunGrubuId,
                dto.MarkaId,
                dto.BirimId,
                dto.MadenId,
                dto.AyarId,
                dto.Taslar,
                mevcutUrunGrubuId: null,
                mevcutMarkaId: null,
                iptalToken);

            var urunNo = await _urunRepository.SonrakiUrunNoUretAsync(ctx.FirmaId, iptalToken);
            var hasGram = UrunKurallari.HasGramHesapla(dto.Gram, ayarMilyem);

            var urun = Urun.Olustur(
                ctx.FirmaId,
                urunNo,
                dto.UrunAdi,
                dto.UrunTipi,
                ctx.KullaniciId,
                dto.UrunGrubuId,
                dto.MarkaId,
                dto.BirimId,
                dto.MadenId,
                dto.AyarId,
                ayarMadenId,
                dto.Gram,
                hasGram,
                dto.IscilikTuru,
                dto.IscilikTutari,
                dto.Aciklama);

            await _urunRepository.OlusturAsync(urun, iptalToken);

            if (dto.Barkodlar is { Count: > 0 })
            {
                await BarkodlariYazAsync(ctx.FirmaId, urun.Id, dto.Barkodlar, iptalToken);
            }

            if (dto.Taslar is { Count: > 0 })
            {
                await TaslariYazAsync(ctx.FirmaId, urun.Id, dto.UrunTipi, dto.Taslar, iptalToken);
            }

            if (dto.Sertifikalar is { Count: > 0 })
            {
                await SertifikalariYazAsync(ctx.FirmaId, urun.Id, dto.Sertifikalar, iptalToken);
            }

            var kayit = await _urunRepository.GetirAsync(ctx.FirmaId, urun.Id, iptalToken)
                ?? throw new AurixBusinessException("Ürün oluşturuldu ancak okunamadı.");
            var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return UrunDtoMap(kayit, adlar);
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

    public async Task<UrunDto> GuncelleAsync(
        int id,
        UrunGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);

            var (ayarMadenId, ayarMilyem) = await IliskileriDogrulaAsync(
                ctx.FirmaId,
                dto.UrunTipi,
                dto.UrunGrubuId,
                dto.MarkaId,
                dto.BirimId,
                dto.MadenId,
                dto.AyarId,
                dto.Taslar,
                mevcutUrunGrubuId: urun.UrunGrubuId,
                mevcutMarkaId: urun.MarkaId,
                iptalToken);

            var hasGram = UrunKurallari.HasGramHesapla(dto.Gram, ayarMilyem);

            urun.BilgileriGuncelle(
                dto.UrunAdi,
                dto.UrunTipi,
                ctx.KullaniciId,
                dto.UrunGrubuId,
                dto.MarkaId,
                dto.BirimId,
                dto.MadenId,
                dto.AyarId,
                ayarMadenId,
                dto.Gram,
                hasGram,
                dto.IscilikTuru,
                dto.IscilikTutari,
                dto.Aciklama);

            var ok = await _urunRepository.GuncelleAsync(urun, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Ürün güncellenemedi.");
            }

            if (dto.Barkodlar is not null)
            {
                await BarkodlariYazAsync(ctx.FirmaId, id, dto.Barkodlar, iptalToken);
            }

            var tip = UrunTipi.Olustur(dto.UrunTipi);
            if (!tip.TasBilgisiUygunMu)
            {
                // Tip taş kabul etmiyorsa satırları temizle (orphan / tip uyumsuzluğu önlenir).
                await TaslariYazAsync(
                    ctx.FirmaId,
                    id,
                    dto.UrunTipi,
                    Array.Empty<UrunTasOlusturDto>(),
                    iptalToken);
            }
            else if (dto.Taslar is not null)
            {
                await TaslariYazAsync(ctx.FirmaId, id, dto.UrunTipi, dto.Taslar, iptalToken);
            }

            if (dto.Sertifikalar is not null)
            {
                await SertifikalariYazAsync(ctx.FirmaId, id, dto.Sertifikalar, iptalToken);
            }

            var kayit = await _urunRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return UrunDtoMap(kayit, adlar);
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

    public Task<UrunDto> PasifYapAsync(int id, CancellationToken iptalToken = default) =>
        AktifPasifAyarlaAsync(id, aktifMi: false, iptalToken);

    public async Task<UrunDto> AktifPasifAyarlaAsync(
        int id,
        bool aktifMi,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            if (aktifMi)
            {
                urun.AktifeAl(ctx.KullaniciId);
            }
            else
            {
                urun.PasifeAl(ctx.KullaniciId);
            }

            var ok = aktifMi
                ? await _urunRepository.AktifeAlAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken)
                : await _urunRepository.PasifYapAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken);

            if (!ok)
            {
                // Zaten hedef durumdaysa Guncelle ile senkronize et
                ok = await _urunRepository.GuncelleAsync(urun, iptalToken);
            }

            if (!ok)
            {
                throw new AurixNotFoundException("Ürün durum güncellenemedi.");
            }

            var kayit = await _urunRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixNotFoundException();
            var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
            return UrunDtoMap(kayit, adlar);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task SilAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);

        try
        {
            var kullanimVar = await _urunRepository.KullanimVarMiAsync(ctx.FirmaId, id, iptalToken);
            UrunKurallari.SilinebilirOlmali(kullanimVar);

            var ok = await _urunRepository.SilAsync(ctx.FirmaId, id, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Ürün silinemedi.");
            }
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<UrunBarkodDto>> BarkodListeleAsync(
        int urunId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var liste = await _urunRepository.BarkodlariGetirAsync(ctx.FirmaId, urunId, iptalToken);
        return liste.Select(BarkodDtoMap).ToList();
    }

    public async Task<IReadOnlyList<UrunBarkodDto>> BarkodlariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunBarkodOlusturDto> barkodlar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(barkodlar);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);
            await BarkodlariYazAsync(ctx.FirmaId, urunId, barkodlar, iptalToken);
            var liste = await _urunRepository.BarkodlariGetirAsync(ctx.FirmaId, urunId, iptalToken);
            return liste.Select(BarkodDtoMap).ToList();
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

    public async Task<IReadOnlyList<UrunTasDto>> TasListeleAsync(
        int urunId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
        var liste = await _urunRepository.TaslariGetirAsync(ctx.FirmaId, urunId, iptalToken);
        return liste.Select(t => TasDtoMap(t, adlar)).ToList();
    }

    public async Task<IReadOnlyList<UrunTasDto>> TaslariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunTasOlusturDto> taslar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(taslar);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);
            await IliskileriDogrulaAsync(
                ctx.FirmaId,
                urun.UrunTipi,
                urunGrubuId: null,
                markaId: null,
                birimId: null,
                madenId: null,
                ayarId: null,
                taslar,
                mevcutUrunGrubuId: null,
                mevcutMarkaId: null,
                iptalToken);
            await TaslariYazAsync(ctx.FirmaId, urunId, urun.UrunTipi, taslar, iptalToken);
            var adlar = await TanimAdlariYukleAsync(ctx.FirmaId, iptalToken);
            var liste = await _urunRepository.TaslariGetirAsync(ctx.FirmaId, urunId, iptalToken);
            return liste.Select(t => TasDtoMap(t, adlar)).ToList();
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

    public async Task<IReadOnlyList<UrunSertifikaDto>> SertifikaListeleAsync(
        int urunId,
        bool? aktifMi = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var liste = await _urunRepository.SertifikalariGetirAsync(ctx.FirmaId, urunId, aktifMi, iptalToken);
        return liste.Select(SertifikaDtoMap).ToList();
    }

    public async Task<UrunSertifikaDto?> SertifikaGetirAsync(
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var kayit = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken);
        return kayit is null ? null : SertifikaDtoMap(kayit);
    }

    public async Task<UrunSertifikaDto> SertifikaEkleAsync(
        int urunId,
        UrunSertifikaOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);
            var entity = UrunSertifika.Olustur(
                ctx.FirmaId,
                urunId,
                dto.SertifikaNo,
                dto.SertifikaTuru,
                dto.SertifikaKurumu,
                dto.SertifikaTarihi,
                dto.Aciklama,
                dto.DosyaId,
                dto.BelgeAdi);
            if (!dto.AktifMi)
            {
                entity.PasifeAl();
            }

            await _urunRepository.SertifikaEkleAsync(ctx.FirmaId, entity, iptalToken);
            var kayit = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, entity.Id, iptalToken)
                ?? throw new AurixBusinessException("Sertifika oluşturuldu ancak okunamadı.");
            return SertifikaDtoMap(kayit);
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

    public async Task<UrunSertifikaDto> SertifikaGuncelleAsync(
        int urunId,
        int sertifikaId,
        UrunSertifikaGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var mevcut = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken)
            ?? throw new AurixNotFoundException("Sertifika bulunamadı.");

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);
            mevcut.Guncelle(
                dto.SertifikaNo,
                dto.SertifikaTuru,
                dto.SertifikaKurumu,
                dto.SertifikaTarihi,
                dto.Aciklama,
                dto.DosyaId,
                dto.BelgeAdi,
                dto.DosyaGuncelle);

            var ok = await _urunRepository.SertifikaGuncelleAsync(ctx.FirmaId, mevcut, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Sertifika güncellenemedi.");
            }

            var kayit = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken)
                ?? throw new AurixNotFoundException("Sertifika bulunamadı.");
            return SertifikaDtoMap(kayit);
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

    public async Task<UrunSertifikaDto> SertifikaPasifYapAsync(
        int urunId,
        int sertifikaId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);
        var mevcut = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken)
            ?? throw new AurixNotFoundException("Sertifika bulunamadı.");

        try
        {
            mevcut.PasifeAl();
            var ok = await _urunRepository.SertifikaPasifYapAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Sertifika pasife alınamadı.");
            }

            var kayit = await _urunRepository.SertifikaGetirAsync(ctx.FirmaId, urunId, sertifikaId, iptalToken)
                ?? throw new AurixNotFoundException("Sertifika bulunamadı.");
            return SertifikaDtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<UrunSertifikaDto>> SertifikalariKaydetAsync(
        int urunId,
        IReadOnlyList<UrunSertifikaOlusturDto> sertifikalar,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(sertifikalar);
        var ctx = BaglamAl();
        var urun = await UrunGetirVeyaHataAsync(ctx.FirmaId, urunId, iptalToken);

        try
        {
            UrunKurallari.IslemIcinAktifOlmali(urun);
            await SertifikalariYazAsync(ctx.FirmaId, urunId, sertifikalar, iptalToken);
            var liste = await _urunRepository.SertifikalariGetirAsync(ctx.FirmaId, urunId, aktifMi: null, iptalToken);
            return liste.Select(SertifikaDtoMap).ToList();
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

    public async Task<IReadOnlyList<UrunGrubuDto>> GruplariListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.UrunGruplariniGetirAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(g => new UrunGrubuDto
        {
            Id = g.Id,
            UstGrupId = g.UstGrupId,
            Kod = g.Kod,
            Ad = g.Ad,
            SiraNo = g.SiraNo,
            AktifMi = g.AktifMi
        }).ToList();
    }

    public async Task<UrunGrubuDto> GrupOlusturAsync(
        UrunGrubuOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        try
        {
            var kayit = UrunGrubu.Olustur(ctx.FirmaId, dto.Ad, dto.Kod, dto.UstGrupId, dto.SiraNo);
            if (!string.IsNullOrWhiteSpace(kayit.Kod))
            {
                UrunGrubuKurallari.KodTekrarOlmali(
                    await _urunRepository.UrunGrubuKodVarMiAsync(ctx.FirmaId, kayit.Kod, null, iptalToken));
            }

            await _urunRepository.UrunGrubuEkleAsync(kayit, iptalToken);
            return new UrunGrubuDto
            {
                Id = kayit.Id,
                UstGrupId = kayit.UstGrupId,
                Kod = kayit.Kod,
                Ad = kayit.Ad,
                SiraNo = kayit.SiraNo,
                AktifMi = kayit.AktifMi
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<UrunGrubuDto> GrupGuncelleAsync(
        int id,
        UrunGrubuGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await _urunRepository.UrunGrubuGetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Ürün grubu bulunamadı.");

        try
        {
            kayit.Guncelle(dto.Ad, dto.Kod, dto.UstGrupId, dto.SiraNo);
            if (dto.AktifMi)
            {
                kayit.AktifeAl();
            }
            else
            {
                kayit.PasifeAl();
            }

            if (!string.IsNullOrWhiteSpace(kayit.Kod))
            {
                UrunGrubuKurallari.KodTekrarOlmali(
                    await _urunRepository.UrunGrubuKodVarMiAsync(ctx.FirmaId, kayit.Kod, id, iptalToken));
            }

            if (!await _urunRepository.UrunGrubuGuncelleAsync(kayit, iptalToken))
            {
                throw new AurixNotFoundException("Ürün grubu güncellenemedi.");
            }

            return new UrunGrubuDto
            {
                Id = kayit.Id,
                UstGrupId = kayit.UstGrupId,
                Kod = kayit.Kod,
                Ad = kayit.Ad,
                SiraNo = kayit.SiraNo,
                AktifMi = kayit.AktifMi
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<MadenDto>> MadenleriListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.MadenleriGetirAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(m => new MadenDto
        {
            Id = m.Id,
            Kod = m.Kod,
            Ad = m.Ad,
            AktifMi = m.AktifMi
        }).ToList();
    }

    public async Task<IReadOnlyList<AyarDto>> AyarlariListeleAsync(
        int? madenId = null,
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.AyarlariGetirAsync(ctx.FirmaId, madenId, aktifMi, iptalToken);
        return liste.Select(a => new AyarDto
        {
            Id = a.Id,
            MadenId = a.MadenId,
            Kod = a.Kod,
            Ad = a.Ad,
            Milyem = a.Milyem,
            AktifMi = a.AktifMi
        }).ToList();
    }

    public async Task<IReadOnlyList<BirimDto>> BirimleriListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.BirimleriGetirAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(b => new BirimDto
        {
            Id = b.Id,
            Kod = b.Kod,
            Ad = b.Ad,
            AktifMi = b.AktifMi
        }).ToList();
    }

    public async Task<IReadOnlyList<MarkaDto>> MarkalariListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.MarkalariGetirAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(m => new MarkaDto
        {
            Id = m.Id,
            Kod = m.Kod,
            Ad = m.Ad,
            AktifMi = m.AktifMi
        }).ToList();
    }

    public async Task<MarkaDto> MarkaOlusturAsync(
        MarkaOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        try
        {
            var kayit = Marka.Olustur(ctx.FirmaId, dto.Ad, dto.Kod);
            if (!string.IsNullOrWhiteSpace(kayit.Kod))
            {
                MarkaKurallari.KodTekrarOlmali(
                    await _urunRepository.MarkaKodVarMiAsync(ctx.FirmaId, kayit.Kod, null, iptalToken));
            }

            await _urunRepository.MarkaEkleAsync(kayit, iptalToken);
            return new MarkaDto
            {
                Id = kayit.Id,
                Kod = kayit.Kod,
                Ad = kayit.Ad,
                AktifMi = kayit.AktifMi
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<MarkaDto> MarkaGuncelleAsync(
        int id,
        MarkaGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await _urunRepository.MarkaGetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Marka bulunamadı.");

        try
        {
            kayit.Guncelle(dto.Ad, dto.Kod);
            if (dto.AktifMi)
            {
                kayit.AktifeAl();
            }
            else
            {
                kayit.PasifeAl();
            }

            if (!string.IsNullOrWhiteSpace(kayit.Kod))
            {
                MarkaKurallari.KodTekrarOlmali(
                    await _urunRepository.MarkaKodVarMiAsync(ctx.FirmaId, kayit.Kod, id, iptalToken));
            }

            if (!await _urunRepository.MarkaGuncelleAsync(kayit, iptalToken))
            {
                throw new AurixNotFoundException("Marka güncellenemedi.");
            }

            return new MarkaDto
            {
                Id = kayit.Id,
                Kod = kayit.Kod,
                Ad = kayit.Ad,
                AktifMi = kayit.AktifMi
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<TasTanimDto>> TasTurleriniListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _urunRepository.TasTurleriniGetirAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(t => new TasTanimDto
        {
            Id = t.Id,
            Kod = t.Kod,
            Ad = t.Ad,
            AktifMi = t.AktifMi
        }).ToList();
    }

    // —— yardımcılar ——

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private async Task<Urun> UrunGetirVeyaHataAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken)
    {
        var urun = await _urunRepository.GetirAsync(firmaId, id, iptalToken);
        if (urun is null)
        {
            throw new AurixNotFoundException("Ürün bulunamadı.");
        }

        return urun;
    }

    /// <summary>
    /// Tanım FK'lerini doğrular (tenant = firmaId); ayarın maden kimliğini ve milyemini döner.
    /// Marka / ÜrünGrubu: yoksa red; pasif yalnızca mevcut bağlantı korunurken kabul.
    /// </summary>
    private async Task<(int? AyarMadenId, decimal? AyarMilyem)> IliskileriDogrulaAsync(
        int firmaId,
        string urunTipi,
        int? urunGrubuId,
        int? markaId,
        int? birimId,
        int? madenId,
        int? ayarId,
        IReadOnlyList<UrunTasOlusturDto>? taslar,
        int? mevcutUrunGrubuId,
        int? mevcutMarkaId,
        CancellationToken iptalToken)
    {
        var tip = UrunTipi.Olustur(urunTipi);

        if (urunGrubuId is > 0)
        {
            var grup = await _urunRepository.UrunGrubuGetirAsync(firmaId, urunGrubuId.Value, iptalToken);
            if (grup is null)
            {
                throw new AurixValidationException("Seçilen ürün grubu bulunamadı.");
            }

            var yeniSecim = mevcutUrunGrubuId is null or <= 0
                || mevcutUrunGrubuId.Value != urunGrubuId.Value;
            UrunGrubuKurallari.SecimIcinUygunOlmali(grup.AktifMi, yeniSecim);
        }

        if (markaId is > 0)
        {
            var marka = await _urunRepository.MarkaGetirAsync(firmaId, markaId.Value, iptalToken);
            if (marka is null)
            {
                throw new AurixValidationException("Seçilen marka bulunamadı.");
            }

            var yeniSecim = mevcutMarkaId is null or <= 0
                || mevcutMarkaId.Value != markaId.Value;
            MarkaKurallari.SecimIcinUygunOlmali(marka.AktifMi, yeniSecim);
        }

        if (birimId is > 0)
        {
            var birimler = await _urunRepository.BirimleriGetirAsync(firmaId, aktifMi: null, iptalToken);
            if (birimler.All(b => b.Id != birimId.Value))
            {
                throw new AurixValidationException("Seçilen birim bulunamadı.");
            }
        }

        int? ayarMadenId = null;
        if (madenId is > 0)
        {
            var madenler = await _urunRepository.MadenleriGetirAsync(firmaId, aktifMi: null, iptalToken);
            if (madenler.All(m => m.Id != madenId.Value))
            {
                throw new AurixValidationException("Seçilen maden bulunamadı.");
            }
        }

        decimal? ayarMilyem = null;
        if (ayarId is > 0)
        {
            var ayarlar = await _urunRepository.AyarlariGetirAsync(firmaId, madenId: null, aktifMi: null, iptalToken);
            var ayar = ayarlar.FirstOrDefault(a => a.Id == ayarId.Value);
            if (ayar is null)
            {
                throw new AurixValidationException("Seçilen ayar bulunamadı.");
            }

            ayarMadenId = ayar.MadenId;
            ayarMilyem = ayar.Milyem;
            if (madenId is > 0 && ayar.MadenId != madenId.Value)
            {
                throw new AurixValidationException("Seçilen ayar bu maden için geçerli değil.");
            }
        }

        if (taslar is { Count: > 0 })
        {
            UrunKurallari.TasEklenebilirOlmali(tip.Deger);
            var tasTurleri = await _urunRepository.TasTurleriniGetirAsync(firmaId, aktifMi: null, iptalToken);
            foreach (var satir in taslar)
            {
                if (tasTurleri.All(t => t.Id != satir.TasId))
                {
                    throw new AurixValidationException("Seçilen taş türü bulunamadı.");
                }
            }
        }

        return (ayarMadenId, ayarMilyem);
    }

    private async Task BarkodlariYazAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunBarkodOlusturDto> barkodlar,
        CancellationToken iptalToken)
    {
        var entitiler = new List<UrunBarkod>(barkodlar.Count);
        foreach (var dto in barkodlar)
        {
            entitiler.Add(UrunBarkod.Olustur(firmaId, urunId, dto.Barkod, dto.BarkodTipi));
            if (!dto.AktifMi)
            {
                entitiler[^1].PasifeAl();
            }
        }

        try
        {
            await _urunRepository.BarkodlariDegistirAsync(firmaId, urunId, entitiler, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    private async Task TaslariYazAsync(
        int firmaId,
        int urunId,
        string urunTipi,
        IReadOnlyList<UrunTasOlusturDto> taslar,
        CancellationToken iptalToken)
    {
        var entitiler = new List<UrunTas>(taslar.Count);
        foreach (var dto in taslar)
        {
            entitiler.Add(UrunTas.Olustur(
                urunId,
                dto.TasId,
                urunTipi,
                dto.Adet,
                dto.Karat,
                dto.Renk,
                dto.Berraklik,
                dto.Kesim,
                dto.Aciklama));
        }

        await _urunRepository.TaslariGuncelleAsync(firmaId, urunId, entitiler, iptalToken);
    }

    private async Task SertifikalariYazAsync(
        int firmaId,
        int urunId,
        IReadOnlyList<UrunSertifikaOlusturDto> sertifikalar,
        CancellationToken iptalToken)
    {
        var entitiler = new List<UrunSertifika>(sertifikalar.Count);
        foreach (var dto in sertifikalar)
        {
            var entity = UrunSertifika.Olustur(
                firmaId,
                urunId,
                dto.SertifikaNo,
                dto.SertifikaTuru,
                dto.SertifikaKurumu,
                dto.SertifikaTarihi,
                dto.Aciklama,
                dto.DosyaId,
                dto.BelgeAdi);
            if (!dto.AktifMi)
            {
                entity.PasifeAl();
            }

            entitiler.Add(entity);
        }

        await _urunRepository.SertifikalariDegistirAsync(firmaId, urunId, entitiler, iptalToken);
    }

    private async Task<TanimAdlari> TanimAdlariYukleAsync(int firmaId, CancellationToken iptalToken)
    {
        var gruplar = await _urunRepository.UrunGruplariniGetirAsync(firmaId, aktifMi: null, iptalToken);
        var madenler = await _urunRepository.MadenleriGetirAsync(firmaId, aktifMi: null, iptalToken);
        var ayarlar = await _urunRepository.AyarlariGetirAsync(firmaId, madenId: null, aktifMi: null, iptalToken);
        var birimler = await _urunRepository.BirimleriGetirAsync(firmaId, aktifMi: null, iptalToken);
        var markalar = await _urunRepository.MarkalariGetirAsync(firmaId, aktifMi: null, iptalToken);
        var taslar = await _urunRepository.TasTurleriniGetirAsync(firmaId, aktifMi: null, iptalToken);

        return new TanimAdlari(
            gruplar.ToDictionary(g => g.Id, g => g.Ad),
            madenler.ToDictionary(m => m.Id, m => m.Ad),
            ayarlar.ToDictionary(a => a.Id, a => a.Ad),
            birimler.ToDictionary(b => b.Id, b => b.Ad),
            markalar.ToDictionary(m => m.Id, m => m.Ad),
            taslar.ToDictionary(t => t.Id, t => t.Ad));
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException when ex.Kod == DomainHataKodlari.PasifKayit
                => new AurixBusinessException(ex.Message, HataKodlari.Business),
            DomainKuralIhlaliException when
                ex.Message == MarkaKurallari.KodTekrarMesaji ||
                ex.Message == UrunGrubuKurallari.KodTekrarMesaji ||
                ex.Message == UrunKurallari.BarkodTekrarMesaji
                => new AurixConflictException(ex.Message),
            DomainKuralIhlaliException when
                ex.Message == MarkaKurallari.PasifSecimMesaji ||
                ex.Message == UrunGrubuKurallari.PasifSecimMesaji ||
                ex.Message == MarkaKurallari.FizikselSilmeMesaji ||
                ex.Message == UrunGrubuKurallari.FizikselSilmeMesaji
                => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };

    private static UrunListeDto UrunListeDtoMap(Urun u, TanimAdlari adlar) => new()
    {
        Id = u.Id,
        UrunNo = u.UrunNo,
        UrunAdi = u.UrunAdi,
        UrunTipi = u.UrunTipi,
        UrunGrubuId = u.UrunGrubuId,
        UrunGrubuAdi = AdAl(adlar.Gruplar, u.UrunGrubuId),
        MadenId = u.MadenId,
        MadenAdi = AdAl(adlar.Madenler, u.MadenId),
        AyarId = u.AyarId,
        AyarAdi = AdAl(adlar.Ayarlar, u.AyarId),
        Gram = u.Gram,
        IscilikTutari = u.IscilikTutari,
        AktifMi = u.AktifMi
    };

    private static UrunDto UrunDtoMap(Urun u, TanimAdlari adlar) => new()
    {
        Id = u.Id,
        FirmaId = u.FirmaId,
        UrunNo = u.UrunNo,
        UrunAdi = u.UrunAdi,
        UrunTipi = u.UrunTipi,
        UrunGrubuId = u.UrunGrubuId,
        UrunGrubuAdi = AdAl(adlar.Gruplar, u.UrunGrubuId),
        MarkaId = u.MarkaId,
        MarkaAdi = AdAl(adlar.Markalar, u.MarkaId),
        BirimId = u.BirimId,
        BirimAdi = AdAl(adlar.Birimler, u.BirimId),
        MadenId = u.MadenId,
        MadenAdi = AdAl(adlar.Madenler, u.MadenId),
        AyarId = u.AyarId,
        AyarAdi = AdAl(adlar.Ayarlar, u.AyarId),
        Gram = u.Gram,
        HasGram = u.HasGram,
        IscilikTuru = u.IscilikTuru,
        IscilikTutari = u.IscilikTutari,
        Aciklama = u.Aciklama,
        AktifMi = u.AktifMi,
        OlusturanKullaniciId = u.OlusturanKullaniciId,
        OlusturmaTarihi = u.OlusturmaTarihi,
        GuncelleyenKullaniciId = u.GuncelleyenKullaniciId,
        GuncellemeTarihi = u.GuncellemeTarihi
    };

    private static UrunBarkodDto BarkodDtoMap(UrunBarkod b) => new()
    {
        Id = b.Id,
        UrunId = b.UrunId,
        Barkod = b.Barkod,
        BarkodTipi = b.BarkodTipi,
        AktifMi = b.AktifMi,
        OlusturmaTarihi = b.OlusturmaTarihi
    };

    private static UrunTasDto TasDtoMap(UrunTas t, TanimAdlari adlar) => new()
    {
        Id = t.Id,
        UrunId = t.UrunId,
        TasId = t.TasId,
        TasAdi = AdAl(adlar.TasTurleri, t.TasId),
        Adet = t.Adet,
        Karat = t.Karat,
        Renk = t.Renk,
        Berraklik = t.Berraklik,
        Kesim = t.Kesim,
        Aciklama = t.Aciklama
    };

    private static UrunSertifikaDto SertifikaDtoMap(UrunSertifika s) => new()
    {
        Id = s.Id,
        UrunId = s.UrunId,
        SertifikaNo = s.SertifikaNo,
        SertifikaTuru = s.SertifikaTuru,
        SertifikaKurumu = s.SertifikaKurumu,
        SertifikaTarihi = s.SertifikaTarihi,
        Aciklama = s.Aciklama,
        DosyaId = s.DosyaId,
        BelgeAdi = s.BelgeAdi,
        BelgeUrl = s.DosyaId.HasValue ? $"/api/dosyalar/{s.DosyaId.Value}/indir" : null,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi
    };

    private static string? AdAl(IReadOnlyDictionary<int, string> sozluk, int? id) =>
        id is > 0 && sozluk.TryGetValue(id.Value, out var ad) ? ad : null;

    private sealed record TanimAdlari(
        IReadOnlyDictionary<int, string> Gruplar,
        IReadOnlyDictionary<int, string> Madenler,
        IReadOnlyDictionary<int, string> Ayarlar,
        IReadOnlyDictionary<int, string> Birimler,
        IReadOnlyDictionary<int, string> Markalar,
        IReadOnlyDictionary<int, string> TasTurleri);
}
