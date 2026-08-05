using System.Security.Claims;

namespace Aurix.Application.SubeContext;

public interface ISubeContextDogrulayici
{
    /// <summary>
    /// Header yoksa null döner (opsiyonel bağlam).
    /// Header varsa doğrular; hata durumunda Basarili=false.
    /// </summary>
    Task<SubeContextDogrulamaSonucu?> DogrulaHeaderAsync(
        ClaimsPrincipal kullanici,
        string? headerDegeri,
        CancellationToken iptal = default);
}
