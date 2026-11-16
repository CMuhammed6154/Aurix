using Aurix.Application.Authorization;
using Npgsql;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Kullanıcının Rol → RolSayfaYetki üzerinden DB'den hesaplanan gerçek yetki kodlarını döner.
/// Giriş akışı (token üretimi) ve GET /api/yetki (canlı yetki yenileme) arasında paylaşılan,
/// tek doğruluk kaynağıdır — ikisi de aynı sorguyu kullanır, aralarında sapma oluşmaz.
/// </summary>
public static class FirmaYetkiHesaplayici
{
    public static async Task<List<string>> YetkileriGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var yetkiler = new List<string>();
        try
        {
            await using var yetkiKomut = new NpgsqlCommand(
                """
                SELECT s."SayfaKodu", BOOL_OR(rsy."GorebilirMi") AS "GorebilirMi",
                       BOOL_OR(rsy."DegistirebilirMi") AS "DegistirebilirMi"
                FROM "KullaniciRol" kr
                INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                INNER JOIN "RolSayfaYetki" rsy ON rsy."RolId" = r."Id"
                INNER JOIN "Sayfa" s ON s."Id" = rsy."SayfaId"
                WHERE kr."KullaniciId" = @kullaniciId
                  AND r."AktifMi" = TRUE
                  AND s."AktifMi" = TRUE
                GROUP BY s."SayfaKodu"
                ORDER BY s."SayfaKodu"
                """, baglanti);
            yetkiKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await yetkiKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                var sayfaKodu = okuyucu.GetString(0);
                yetkiler.AddRange(YetkiKodlari.SayfadanUret(
                    sayfaKodu,
                    okuyucu.GetBoolean(1),
                    okuyucu.GetBoolean(2)));
            }
        }
        catch (PostgresException)
        {
            try
            {
                await using var eskiKomut = new NpgsqlCommand(
                    """
                    SELECT DISTINCT y."YetkiKodu"
                    FROM "KullaniciRol" kr
                    INNER JOIN "Rol" r ON r."Id" = kr."RolId"
                    INNER JOIN "RolYetki" ry ON ry."RolId" = r."Id"
                    INNER JOIN "Yetki" y ON y."Id" = ry."YetkiId"
                    WHERE kr."KullaniciId" = @kullaniciId
                    ORDER BY y."YetkiKodu"
                    """, baglanti);
                eskiKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
                await using var okuyucu = await eskiKomut.ExecuteReaderAsync();
                while (await okuyucu.ReadAsync())
                {
                    yetkiler.Add(okuyucu.GetString(0));
                }
            }
            catch (PostgresException)
            {
                // Yetki tablosu yoksa boş bırak.
            }
        }

        return yetkiler;
    }
}
