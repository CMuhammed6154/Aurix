using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.ValueObjects;

namespace Aurix.Application.Services;

public interface IFiyatListesiYonetimServisi
{
    Task<IReadOnlyList<FiyatListesiDto>> ListeleAsync(bool? aktifMi = null, CancellationToken iptalToken = default);

    Task<FiyatListesiDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<FiyatListesiDto> OlusturAsync(FiyatListesiOlusturDto dto, CancellationToken iptalToken = default);

    Task<FiyatListesiDto> GuncelleAsync(int id, FiyatListesiGuncelleDto dto, CancellationToken iptalToken = default);

    Task<IReadOnlyList<FiyatListesiUrunDto>> UrunleriListeleAsync(int fiyatListesiId, CancellationToken iptalToken = default);

    Task<FiyatListesiUrunDto> UrunEkleAsync(
        int fiyatListesiId, FiyatListesiUrunOlusturDto dto, CancellationToken iptalToken = default);

    Task<FiyatListesiUrunDto> UrunGuncelleAsync(
        int fiyatListesiId, int id, FiyatListesiUrunGuncelleDto dto, CancellationToken iptalToken = default);

    /// <summary>Fiyat listesinin, firmadaki tüm aktif ürünler için anlık fiyat önizlemesi (C7 §9).</summary>
    Task<IReadOnlyList<FiyatListesiOnizlemeSatirDto>> OnizleAsync(int fiyatListesiId, CancellationToken iptalToken = default);
}

public sealed class FiyatListesiYonetimServisi : IFiyatListesiYonetimServisi
{
    private readonly IFiyatListesiRepository _fiyatListesiRepository;
    private readonly IUrunRepository _urunRepository;
    private readonly IUrunFiyatlandirmaServisi _urunFiyatlandirmaServisi;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public FiyatListesiYonetimServisi(
        IFiyatListesiRepository fiyatListesiRepository,
        IUrunRepository urunRepository,
        IUrunFiyatlandirmaServisi urunFiyatlandirmaServisi,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _fiyatListesiRepository = fiyatListesiRepository;
        _urunRepository = urunRepository;
        _urunFiyatlandirmaServisi = urunFiyatlandirmaServisi;
        _calismaContext = calismaContext;
    }

    public async Task<IReadOnlyList<FiyatListesiDto>> ListeleAsync(
        bool? aktifMi = null, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _fiyatListesiRepository.ListeleAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(DtoMap).ToList();
    }

    public async Task<FiyatListesiDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var kayit = await _fiyatListesiRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        return kayit is null ? null : DtoMap(kayit);
    }

    public async Task<FiyatListesiDto> OlusturAsync(FiyatListesiOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var kayit = FiyatListesi.Olustur(
                ctx.FirmaId, dto.Ad, dto.Aciklama, dto.ParaBirimi,
                dto.BaslangicTarihi, dto.BitisTarihi, dto.VarsayilanMi,
                dto.FiyatlandirmaYontemi, dto.FiyatlandirmaDegeri);

            if (await _fiyatListesiRepository.AdVarMiAsync(ctx.FirmaId, kayit.Ad, null, iptalToken))
            {
                throw new AurixValidationException("Bu isimde bir fiyat listesi zaten var.");
            }

            kayit.Id = await _fiyatListesiRepository.OlusturAsync(kayit, iptalToken);
            return DtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<FiyatListesiDto> GuncelleAsync(
        int id, FiyatListesiGuncelleDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await _fiyatListesiRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Fiyat listesi bulunamadı.");

        try
        {
            if (await _fiyatListesiRepository.AdVarMiAsync(ctx.FirmaId, dto.Ad, id, iptalToken))
            {
                throw new AurixValidationException("Bu isimde bir fiyat listesi zaten var.");
            }

            kayit.Guncelle(
                dto.Ad, dto.Aciklama, dto.ParaBirimi, dto.BaslangicTarihi, dto.BitisTarihi,
                dto.VarsayilanMi, dto.FiyatlandirmaYontemi, dto.FiyatlandirmaDegeri);
            if (dto.AktifMi) kayit.AktifeAl(); else kayit.PasifeAl();

            var ok = await _fiyatListesiRepository.GuncelleAsync(kayit, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Fiyat listesi güncellenemedi.");
            }

            return DtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<FiyatListesiUrunDto>> UrunleriListeleAsync(
        int fiyatListesiId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        await FiyatListesiGetirVeyaHataAsync(ctx.FirmaId, fiyatListesiId, iptalToken);
        var liste = await _fiyatListesiRepository.UrunleriGetirAsync(ctx.FirmaId, fiyatListesiId, iptalToken);
        return await UrunDtoListMapAsync(ctx.FirmaId, liste, iptalToken);
    }

    public async Task<FiyatListesiUrunDto> UrunEkleAsync(
        int fiyatListesiId, FiyatListesiUrunOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        await FiyatListesiGetirVeyaHataAsync(ctx.FirmaId, fiyatListesiId, iptalToken);

        try
        {
            var urun = await _urunRepository.GetirAsync(ctx.FirmaId, dto.UrunId, iptalToken)
                ?? throw new AurixValidationException("Seçilen ürün bulunamadı.");

            if (await _fiyatListesiRepository.UrunKaydiVarMiAsync(ctx.FirmaId, fiyatListesiId, dto.UrunId, null, iptalToken))
            {
                throw new AurixValidationException("Bu ürün için listede zaten bir özel fiyat tanımlı; mevcut kaydı düzenleyin.");
            }

            var kayit = FiyatListesiUrun.Olustur(
                ctx.FirmaId, fiyatListesiId, dto.UrunId,
                dto.SabitSatisFiyati, dto.KarOrani, dto.KarTutari, dto.IscilikTutari,
                dto.BaslangicTarihi, dto.BitisTarihi);

            kayit.Id = await _fiyatListesiRepository.UrunOlusturAsync(kayit, iptalToken);
            return (await UrunDtoListMapAsync(ctx.FirmaId, [kayit], iptalToken))[0];
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<FiyatListesiUrunDto> UrunGuncelleAsync(
        int fiyatListesiId, int id, FiyatListesiUrunGuncelleDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await _fiyatListesiRepository.GetirUrunKaydiAsync(ctx.FirmaId, id, iptalToken);
        if (kayit is null || kayit.FiyatListesiId != fiyatListesiId)
        {
            throw new AurixNotFoundException("Fiyat listesi özel ürün kaydı bulunamadı.");
        }

        try
        {
            kayit.Guncelle(
                dto.SabitSatisFiyati, dto.KarOrani, dto.KarTutari, dto.IscilikTutari,
                dto.BaslangicTarihi, dto.BitisTarihi);
            if (dto.AktifMi) kayit.AktifeAl(); else kayit.PasifeAl();

            var ok = await _fiyatListesiRepository.UrunGuncelleAsync(kayit, iptalToken);
            if (!ok)
            {
                throw new AurixNotFoundException("Kayıt güncellenemedi.");
            }

            return (await UrunDtoListMapAsync(ctx.FirmaId, [kayit], iptalToken))[0];
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<IReadOnlyList<FiyatListesiOnizlemeSatirDto>> OnizleAsync(
        int fiyatListesiId, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await FiyatListesiGetirVeyaHataAsync(ctx.FirmaId, fiyatListesiId, iptalToken);
        var ozelKayitlar = (await _fiyatListesiRepository.UrunleriGetirAsync(ctx.FirmaId, fiyatListesiId, iptalToken))
            .Where(k => k.AktifMi)
            .ToDictionary(k => k.UrunId);

        var (urunler, _) = await _urunRepository.ListeleAsync(
            ctx.FirmaId, aktifMi: true, limit: 500, offset: 0, iptalToken: iptalToken);

        var sonuc = new List<FiyatListesiOnizlemeSatirDto>();
        foreach (var urun in urunler)
        {
            try
            {
                decimal fiyat;
                bool ozelMi;
                if (ozelKayitlar.TryGetValue(urun.Id, out var ozel) && ozel.YontemVeDeger() is { } yd)
                {
                    var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                        urun.Id, yd.Yontem, yd.Deger, ozel.IscilikTutari, iptalToken);
                    fiyat = hesap.SatisFiyati;
                    ozelMi = true;
                }
                else if (FiyatListesiYontemleri.OtomatikHesaplanabilirMi(liste.FiyatlandirmaYontemi))
                {
                    var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                        urun.Id, liste.FiyatlandirmaYontemi, liste.FiyatlandirmaDegeri, null, iptalToken);
                    fiyat = hesap.SatisFiyati;
                    ozelMi = false;
                }
                else
                {
                    continue;
                }

                sonuc.Add(new FiyatListesiOnizlemeSatirDto
                {
                    UrunId = urun.Id,
                    UrunNo = urun.UrunNo,
                    UrunAdi = urun.UrunAdi,
                    Fiyat = fiyat,
                    UrunOzelMi = ozelMi
                });
            }
            catch (DomainException)
            {
                // Hesaplanamayan (örn. kur/milyem eksik) ürünler önizlemede atlanır.
            }
        }

        return sonuc;
    }

    private async Task<FiyatListesi> FiyatListesiGetirVeyaHataAsync(int firmaId, int id, CancellationToken ct) =>
        await _fiyatListesiRepository.GetirAsync(firmaId, id, ct)
            ?? throw new AurixNotFoundException("Fiyat listesi bulunamadı.");

    private async Task<IReadOnlyList<FiyatListesiUrunDto>> UrunDtoListMapAsync(
        int firmaId, IReadOnlyList<FiyatListesiUrun> liste, CancellationToken ct)
    {
        if (liste.Count == 0)
        {
            return [];
        }

        var urunIds = liste.Select(k => k.UrunId).Distinct().ToArray();
        var urunler = (await _urunRepository.GetirByIdsAsync(firmaId, urunIds, ct)).ToDictionary(u => u.Id);

        return liste.Select(k =>
        {
            urunler.TryGetValue(k.UrunId, out var urun);
            return new FiyatListesiUrunDto
            {
                Id = k.Id,
                FiyatListesiId = k.FiyatListesiId,
                UrunId = k.UrunId,
                UrunNo = urun?.UrunNo,
                UrunAdi = urun?.UrunAdi,
                SabitSatisFiyati = k.SabitSatisFiyati,
                KarOrani = k.KarOrani,
                KarTutari = k.KarTutari,
                IscilikTutari = k.IscilikTutari,
                BaslangicTarihi = k.BaslangicTarihi,
                BitisTarihi = k.BitisTarihi,
                AktifMi = k.AktifMi
            };
        }).ToList();
    }

    private static FiyatListesiDto DtoMap(FiyatListesi f) => new()
    {
        Id = f.Id,
        Ad = f.Ad,
        Aciklama = f.Aciklama,
        ParaBirimi = f.ParaBirimi,
        BaslangicTarihi = f.BaslangicTarihi,
        BitisTarihi = f.BitisTarihi,
        AktifMi = f.AktifMi,
        VarsayilanMi = f.VarsayilanMi,
        FiyatlandirmaYontemi = f.FiyatlandirmaYontemi,
        FiyatlandirmaDegeri = f.FiyatlandirmaDegeri,
        OlusturmaTarihi = f.OlusturmaTarihi
    };

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };
}
