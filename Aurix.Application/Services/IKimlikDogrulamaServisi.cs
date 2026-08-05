using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

public interface IKimlikDogrulamaServisi
{
    Task<AdminGirisSonucDto> GirisYapAsync(GirisIstekDto istek);
}
