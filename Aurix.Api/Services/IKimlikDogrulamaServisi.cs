using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface IKimlikDogrulamaServisi
{
    Task<GirisYanitDto?> GirisYapAsync(GirisIstekDto istek);
}
