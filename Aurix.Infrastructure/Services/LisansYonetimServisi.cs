using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public class LisansYonetimServisi : ILisansYonetimServisi
{
    private readonly ILisansRepository _lisansRepository;
    private readonly ILisansPaketiRepository _paketRepository;

    public LisansYonetimServisi(
        ILisansRepository lisansRepository,
        ILisansPaketiRepository paketRepository)
    {
        _lisansRepository = lisansRepository;
        _paketRepository = paketRepository;
    }

    public Task<SayfalamaYanit<LisansDto>> ListeleAsync(int sayfa = 1, int sayfaBoyutu = 20, int? firmaId = null) =>
        _lisansRepository.ListeleSayfaliAsync(sayfa, sayfaBoyutu, firmaId);

    public async Task<LisansDto?> GetirAsync(int id)
    {
        var lisans = await _lisansRepository.GetirAsync(id);
        return lisans is null ? null : DtoyaCevir(lisans);
    }

    public async Task<LisansDto?> OlusturAsync(LisansOlusturDto dto)
    {
        if (!await _lisansRepository.FirmaVarMiAsync(dto.FirmaId))
        {
            return null;
        }

        var paket = await _paketRepository.GetirAsync(dto.LisansPaketiId);
        if (paket is null || !paket.AktifMi)
        {
            return null;
        }

        var lisans = new Lisans
        {
            Guid = Guid.NewGuid(),
            FirmaId = dto.FirmaId,
            LisansPaketiId = paket.Id,
            BaslangicTarihi = dto.BaslangicTarihi,
            BitisTarihi = dto.BitisTarihi,
            AktifMi = true,
            OlusturmaTarihi = DateTime.UtcNow
        };

        var kayit = await _lisansRepository.EkleAsync(lisans);
        var detay = await _lisansRepository.GetirAsync(kayit.Id);
        return detay is null ? DtoyaCevir(kayit) : DtoyaCevir(detay);
    }

    public async Task<LisansDto?> GuncelleAsync(int id, LisansGuncelleDto dto)
    {
        var lisans = await _lisansRepository.GetirAsync(id);
        if (lisans is null)
        {
            return null;
        }

        if (!await _lisansRepository.FirmaVarMiAsync(dto.FirmaId))
        {
            return null;
        }

        var paket = await _paketRepository.GetirAsync(dto.LisansPaketiId);
        if (paket is null)
        {
            return null;
        }

        lisans.FirmaId = dto.FirmaId;
        lisans.LisansPaketiId = paket.Id;
        lisans.BaslangicTarihi = dto.BaslangicTarihi;
        lisans.BitisTarihi = dto.BitisTarihi;
        lisans.AktifMi = dto.AktifMi;

        await _lisansRepository.GuncelleAsync(lisans);
        var detay = await _lisansRepository.GetirAsync(id);
        return detay is null ? DtoyaCevir(lisans) : DtoyaCevir(detay);
    }

    public async Task<LisansDto?> PasifYapAsync(int id)
    {
        var lisans = await _lisansRepository.GetirAsync(id);
        if (lisans is null)
        {
            return null;
        }

        lisans.AktifMi = false;
        await _lisansRepository.GuncelleAsync(lisans);
        return DtoyaCevir(lisans);
    }

    private static LisansDto DtoyaCevir(Lisans lisans)
    {
        var paket = lisans.LisansPaketi;
        return new LisansDto
        {
            Id = lisans.Id,
            Guid = lisans.Guid,
            FirmaId = lisans.FirmaId,
            FirmaAdi = lisans.Firma?.FirmaAdi ?? string.Empty,
            LisansPaketiId = lisans.LisansPaketiId,
            PaketAdi = paket?.PaketAdi ?? string.Empty,
            BaslangicTarihi = lisans.BaslangicTarihi,
            BitisTarihi = lisans.BitisTarihi,
            MaksimumKullaniciSayisi = paket?.MaksimumKullaniciSayisi ?? 0,
            MaxSubeSayisi = paket?.MaksimumSubeSayisi ?? 0,
            ModulListesi = LisansModulYardimcisi.ListeyiCoz(paket?.ModulListesi),
            AktifMi = lisans.AktifMi,
            OlusturmaTarihi = lisans.OlusturmaTarihi
        };
    }
}
