using Aurix.Application.Authorization;
using Npgsql;

namespace Aurix.Infrastructure.Helpers;

/// <summary>
/// Kullanıcının Rol → RolSayfaYetki üzerinden DB'den hesaplanan gerçek yetki kodlarını döner.
/// Giriş akışı (token üretimi) ve GET /api/yetki (canlı yetki yenileme) arasında paylaşılan,
/// tek doğruluk kaynağıdır — ikisi de aynı sorguyu kullanır, aralarında sapma oluşmaz.
///
/// Ana sayfa satırı Goruntule/Ekle/Guncelle/Sil kodlarını üretir. Alt sayfalar (<see cref="YetkiKodlari.AltSayfalar"/>)
/// iki biçimde çalışır: rolün o ana sayfa için hiç alt sayfa satırı yoksa (eski rol) alt sayfa yetkileri ana
/// sayfanın yetkisinden türetilir; alt sayfa satırı varsa yalnızca o satırlar geçerlidir.
/// </summary>
public static class FirmaYetkiHesaplayici
{
    private sealed record SayfaSatiri(
        int RolId,
        string SayfaKodu,
        string? UstSayfaKodu,
        bool Gorebilir,
        bool Ekle,
        bool Guncelle,
        bool Sil);

    public static async Task<List<string>> YetkileriGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        try
        {
            return await SayfaYetkileriniGetirAsync(baglanti, kullaniciId);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            // Firma veritabanı henüz yeni rol yetki migration'ını almamış: eski (Görebilir/Değiştirebilir) hesap.
            return await EskiSayfaYetkileriniGetirAsync(baglanti, kullaniciId);
        }
        catch (PostgresException)
        {
            return await EskiRolYetkileriniGetirAsync(baglanti, kullaniciId);
        }
    }

    private static async Task<List<string>> SayfaYetkileriniGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var satirlar = new List<SayfaSatiri>();
        await using (var komut = new NpgsqlCommand(
            """
            SELECT r."Id", s."SayfaKodu", s."UstSayfaKodu",
                   rsy."GorebilirMi",
                   COALESCE(rsy."EkleyebilirMi", rsy."DegistirebilirMi") AS "Ekle",
                   COALESCE(rsy."GuncelleyebilirMi", rsy."DegistirebilirMi") AS "Guncelle",
                   COALESCE(rsy."SilebilirMi", rsy."DegistirebilirMi") AS "Sil"
            FROM "KullaniciRol" kr
            INNER JOIN "Rol" r ON r."Id" = kr."RolId"
            INNER JOIN "RolSayfaYetki" rsy ON rsy."RolId" = r."Id"
            INNER JOIN "Sayfa" s ON s."Id" = rsy."SayfaId"
            WHERE kr."KullaniciId" = @kullaniciId
              AND r."AktifMi" = TRUE
              AND s."AktifMi" = TRUE
            """, baglanti))
        {
            komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            await using var okuyucu = await komut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                satirlar.Add(new SayfaSatiri(
                    okuyucu.GetInt32(0),
                    okuyucu.GetString(1),
                    okuyucu.IsDBNull(2) ? null : okuyucu.GetString(2),
                    okuyucu.GetBoolean(3),
                    okuyucu.GetBoolean(4),
                    okuyucu.GetBoolean(5),
                    okuyucu.GetBoolean(6)));
            }
        }

        return Hesapla(satirlar);
    }

    /// <summary>Saf hesap: satırlardan yetki kodu listesi (birim test edilebilir).</summary>
    public static List<string> Hesapla(IEnumerable<(int RolId, string SayfaKodu, string? UstSayfaKodu, bool Gorebilir, bool Ekle, bool Guncelle, bool Sil)> satirlar) =>
        Hesapla(satirlar.Select(s => new SayfaSatiri(s.RolId, s.SayfaKodu, s.UstSayfaKodu, s.Gorebilir, s.Ekle, s.Guncelle, s.Sil)));

    private static List<string> Hesapla(IEnumerable<SayfaSatiri> satirlar)
    {
        var yetkiler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var altSayfalar = YetkiKodlari.AltSayfalar.ToDictionary(a => a.SayfaKodu, StringComparer.OrdinalIgnoreCase);

        foreach (var rol in satirlar.GroupBy(s => s.RolId))
        {
            var anaSayfalar = rol.Where(s => s.UstSayfaKodu is null).ToList();
            var altSatirlar = rol.Where(s => s.UstSayfaKodu is not null).ToList();
            var acikModuller = altSatirlar
                .Select(s => s.UstSayfaKodu!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var ana in anaSayfalar)
            {
                foreach (var kod in YetkiKodlari.SayfadanUret(ana.SayfaKodu, ana.Gorebilir || ana.Ekle || ana.Guncelle || ana.Sil, ana.Ekle, ana.Guncelle, ana.Sil))
                {
                    yetkiler.Add(kod);
                }

                // Eski rol: alt sayfa satırı yok → alt sayfalar ana sayfanın yetkisini izler.
                if (!acikModuller.Contains(ana.SayfaKodu))
                {
                    foreach (var alt in YetkiKodlari.AltSayfalar.Where(a => a.UstSayfaKodu.Equals(ana.SayfaKodu, StringComparison.OrdinalIgnoreCase)))
                    {
                        foreach (var kod in YetkiKodlari.AltSayfadanUret(alt, ana.Gorebilir || ana.Ekle || ana.Guncelle || ana.Sil, ana.Ekle, ana.Guncelle, ana.Sil))
                        {
                            yetkiler.Add(kod);
                        }
                    }
                }
            }

            foreach (var satir in altSatirlar)
            {
                if (!altSayfalar.TryGetValue(satir.SayfaKodu, out var alt))
                {
                    continue;
                }

                foreach (var kod in YetkiKodlari.AltSayfadanUret(
                             alt,
                             satir.Gorebilir || satir.Ekle || satir.Guncelle || satir.Sil,
                             satir.Ekle,
                             satir.Guncelle,
                             satir.Sil))
                {
                    yetkiler.Add(kod);
                }
            }
        }

        return yetkiler.OrderBy(y => y, StringComparer.Ordinal).ToList();
    }

    private static async Task<List<string>> EskiSayfaYetkileriniGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var yetkiler = new List<string>();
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
            yetkiler.AddRange(YetkiKodlari.SayfadanUret(
                okuyucu.GetString(0),
                okuyucu.GetBoolean(1),
                okuyucu.GetBoolean(2)));
        }

        return yetkiler;
    }

    private static async Task<List<string>> EskiRolYetkileriniGetirAsync(NpgsqlConnection baglanti, int kullaniciId)
    {
        var yetkiler = new List<string>();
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

        return yetkiler;
    }
}
