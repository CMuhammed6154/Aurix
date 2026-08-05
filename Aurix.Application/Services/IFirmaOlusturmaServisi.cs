using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

public interface IFirmaOlusturmaServisi
{
    Task<(FirmaDto? Firma, string? Hata)> OlusturAsync(FirmaOlusturDto dto);
}
