using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface IFirmaOlusturmaServisi
{
    Task<(FirmaDto? Firma, string? Hata)> OlusturAsync(FirmaOlusturDto dto);
}
