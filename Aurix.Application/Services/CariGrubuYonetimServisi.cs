using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;

namespace Aurix.Application.Services;

public interface ICariGrubuYonetimServisi
{
    Task<IReadOnlyList<CariGrubuDto>> ListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default);

    Task<CariGrubuDto> OlusturAsync(CariGrubuOlusturDto dto, CancellationToken iptalToken = default);

    Task<CariGrubuDto> GuncelleAsync(int id, CariGrubuGuncelleDto dto, CancellationToken iptalToken = default);

    Task<CariGrubuDto> PasifeAlAsync(int id, CancellationToken iptalToken = default);
}

public sealed class CariGrubuYonetimServisi : ICariGrubuYonetimServisi
{
    private readonly ICariGrubuRepository _repo;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public CariGrubuYonetimServisi(
        ICariGrubuRepository repo,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _repo = repo;
        _calismaContext = calismaContext;
    }

    public async Task<IReadOnlyList<CariGrubuDto>> ListeleAsync(
        bool? aktifMi = true,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var liste = await _repo.ListeleAsync(ctx.FirmaId, aktifMi, iptalToken);
        return liste.Select(DtoMap).ToList();
    }

    public async Task<CariGrubuDto> OlusturAsync(
        CariGrubuOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var kayit = CariGrubu.Olustur(ctx.FirmaId, dto.Ad, dto.Kod);
            await BenzersizlikDogrulaAsync(ctx.FirmaId, kayit.Kod, kayit.Ad, haricId: null, iptalToken);
            await _repo.EkleAsync(kayit, iptalToken);
            return DtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariGrubuDto> GuncelleAsync(
        int id,
        CariGrubuGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Cari grubu bulunamadı.");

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

            await BenzersizlikDogrulaAsync(ctx.FirmaId, kayit.Kod, kayit.Ad, id, iptalToken);
            if (!await _repo.GuncelleAsync(kayit, iptalToken))
            {
                throw new AurixNotFoundException("Cari grubu güncellenemedi.");
            }

            return DtoMap(kayit);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<CariGrubuDto> PasifeAlAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Cari grubu bulunamadı.");

        // Kullanılmış grup silinmez; pasifleştirilir
        kayit.PasifeAl();
        await _repo.GuncelleAsync(kayit, iptalToken);
        return DtoMap(kayit);
    }

    private async Task BenzersizlikDogrulaAsync(
        int firmaId,
        string kod,
        string ad,
        int? haricId,
        CancellationToken iptalToken)
    {
        if (!string.IsNullOrWhiteSpace(kod) &&
            await _repo.KodVarMiAsync(firmaId, kod, haricId, iptalToken))
        {
            throw new AurixConflictException("Bu cari grubu kodu zaten kayıtlı.");
        }

        if (await _repo.AdVarMiAsync(firmaId, ad, haricId, iptalToken))
        {
            throw new AurixConflictException("Bu cari grubu adı zaten kayıtlı.");
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private static CariGrubuDto DtoMap(CariGrubu g) => new()
    {
        Id = g.Id,
        FirmaId = g.FirmaId,
        Kod = g.Kod,
        Ad = g.Ad,
        AktifMi = g.AktifMi,
        OlusturmaTarihi = g.OlusturmaTarihi
    };

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            _ => new AurixBusinessException(ex.Message)
        };
}
