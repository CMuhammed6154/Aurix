using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public interface ISistemAyarYonetimServisi
{
    Task<SistemAyarDto> GetirAsync();
    Task<SistemAyarDto> GuncelleAsync(SistemAyarGuncelleDto dto);
}

public class SistemAyarYonetimServisi : ISistemAyarYonetimServisi
{
    private readonly ISistemAyarRepository _repository;

    public SistemAyarYonetimServisi(ISistemAyarRepository repository)
    {
        _repository = repository;
    }

    public async Task<SistemAyarDto> GetirAsync()
    {
        var ayar = await _repository.GetirVeyaOlusturAsync();
        return DtoyaCevir(ayar);
    }

    public async Task<SistemAyarDto> GuncelleAsync(SistemAyarGuncelleDto dto)
    {
        var ayar = await _repository.GetirVeyaOlusturAsync();
        ayar.SistemAdi = dto.SistemAdi.Trim();
        ayar.Logo = dto.Logo?.Trim() ?? string.Empty;
        ayar.VarsayilanLisansSuresi = dto.VarsayilanLisansSuresi <= 0 ? 365 : dto.VarsayilanLisansSuresi;
        await _repository.GuncelleAsync(ayar);
        return DtoyaCevir(ayar);
    }

    private static SistemAyarDto DtoyaCevir(SistemAyar ayar)
    {
        return new SistemAyarDto
        {
            Id = ayar.Id,
            SistemAdi = ayar.SistemAdi,
            Logo = ayar.Logo,
            VarsayilanLisansSuresi = ayar.VarsayilanLisansSuresi
        };
    }
}
