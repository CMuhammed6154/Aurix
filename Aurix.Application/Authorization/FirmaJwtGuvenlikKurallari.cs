namespace Aurix.Application.Authorization;

/// <summary>
/// Firma JWT güvenlik damgası (yetki / rol / şube / aktiflik).
/// Claim ile DB sürümü uyuşmazsa access token geçersiz sayılır.
/// </summary>
public static class FirmaJwtGuvenlikKurallari
{
    public const string YetkiSurumuClaim = "YetkiSurumu";

    /// <summary>
    /// Eski token (claim yok) veya sürüm farkı / pasif kullanıcı → geçersiz.
    /// </summary>
    public static bool AccessTokenGecerliMi(int? jwtYetkiSurumu, bool dbAktifMi, int dbYetkiSurumu)
    {
        if (!dbAktifMi)
        {
            return false;
        }

        if (jwtYetkiSurumu is null or < 1)
        {
            return false;
        }

        if (dbYetkiSurumu < 1)
        {
            dbYetkiSurumu = 1;
        }

        return jwtYetkiSurumu.Value == dbYetkiSurumu;
    }
}
