using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

public interface IKimlikDogrulamaServisi
{
    Task<AdminGirisSonucDto> GirisYapAsync(GirisIstekDto istek);

    /// <summary>Refresh token rotation (C-19). Eski token her durumda kullanım dışı bırakılır.</summary>
    Task<AdminGirisSonucDto> TokenYenileAsync(AdminRefreshIstekDto istek);

    /// <summary>Logout — adminin tüm refresh token'larını iptal eder.</summary>
    Task CikisYapAsync(int sistemYoneticisiId);
}
