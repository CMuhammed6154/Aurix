using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase;
using Aurix.Application.Helpers;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaRolYonetimServisi
{
    Task<SayfalamaYanit<FirmaRolDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20);
    Task<FirmaRolDto?> GetirAsync(ClaimsPrincipal kullanici, int id);
    Task<(FirmaRolDto? Kayit, string? Hata)> OlusturAsync(ClaimsPrincipal kullanici, FirmaRolOlusturDto dto);
    Task<(FirmaRolDto? Kayit, string? Hata)> GuncelleAsync(ClaimsPrincipal kullanici, int id, FirmaRolGuncelleDto dto);
    Task<(bool Basarili, string? Hata)> SilAsync(ClaimsPrincipal kullanici, int id);
    Task<List<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(ClaimsPrincipal kullanici, int rolId);
    Task<(bool Basarili, string? Hata)> RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        FirmaRolYetkiGuncelleDto dto);
    List<string> VarsayilanRolAdlariniGetir();
}

public class FirmaRolYonetimServisi : IFirmaRolYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;

    public FirmaRolYonetimServisi(IFirmaOturumBaglantiServisi oturumBaglanti)
    {
        _oturumBaglanti = oturumBaglanti;
    }

    public List<string> VarsayilanRolAdlariniGetir() =>
        FirmaSemaOlusturucu.VarsayilanRolAdlari.ToList();

    public async Task<SayfalamaYanit<FirmaRolDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);

        int toplam;
        await using (var sayim = new NpgsqlCommand("""SELECT COUNT(*) FROM "Rol" """, baglanti))
        {
            toplam = Convert.ToInt32(await sayim.ExecuteScalarAsync());
        }

        var liste = new List<FirmaRolDto>();
        await using var komut = new NpgsqlCommand(
            """
            SELECT r."Id", r."RolAdi", r."Aciklama", r."AktifMi", r."OlusturmaTarihi",
                   (SELECT COUNT(*) FROM "KullaniciRol" kr WHERE kr."RolId" = r."Id") AS "KullaniciSayisi"
            FROM "Rol" r
            ORDER BY r."RolAdi"
            LIMIT @limit OFFSET @offset
            """, baglanti);
        komut.Parameters.AddWithValue("limit", b);
        komut.Parameters.AddWithValue("offset", (s - 1) * b);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add(new FirmaRolDto
            {
                Id = okuyucu.GetInt32(0),
                RolAdi = okuyucu.GetString(1),
                Aciklama = okuyucu.GetString(2),
                AktifMi = okuyucu.GetBoolean(3),
                OlusturmaTarihi = okuyucu.GetDateTime(4),
                KullaniciSayisi = Convert.ToInt32(okuyucu.GetInt64(5))
            });
        }

        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public async Task<FirmaRolDto?> GetirAsync(ClaimsPrincipal kullanici, int id)
    {
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        return await RolGetirAsync(baglanti, id);
    }

    public async Task<(FirmaRolDto? Kayit, string? Hata)> OlusturAsync(
        ClaimsPrincipal kullanici,
        FirmaRolOlusturDto dto)
    {
        var rolAdi = dto.RolAdi.Trim();
        if (string.IsNullOrWhiteSpace(rolAdi))
        {
            return (null, "Rol adı zorunludur.");
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await RolAdiVarMiAsync(baglanti, rolAdi, null))
        {
            return (null, "Bu rol adı zaten mevcut.");
        }

        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "Rol" ("RolAdi", "Aciklama", "AktifMi", "OlusturmaTarihi")
            VALUES (@rolAdi, @aciklama, @aktifMi, NOW())
            RETURNING "Id"
            """, baglanti);
        komut.Parameters.AddWithValue("rolAdi", rolAdi);
        komut.Parameters.AddWithValue("aciklama", dto.Aciklama?.Trim() ?? string.Empty);
        komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
        var id = Convert.ToInt32(await komut.ExecuteScalarAsync());
        return (await RolGetirAsync(baglanti, id), null);
    }

    public async Task<(FirmaRolDto? Kayit, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaRolGuncelleDto dto)
    {
        var rolAdi = dto.RolAdi.Trim();
        if (string.IsNullOrWhiteSpace(rolAdi))
        {
            return (null, "Rol adı zorunludur.");
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await RolGetirAsync(baglanti, id) is null)
        {
            return (null, null);
        }

        if (await RolAdiVarMiAsync(baglanti, rolAdi, id))
        {
            return (null, "Bu rol adı zaten mevcut.");
        }

        await using var komut = new NpgsqlCommand(
            """
            UPDATE "Rol"
            SET "RolAdi" = @rolAdi, "Aciklama" = @aciklama, "AktifMi" = @aktifMi
            WHERE "Id" = @id
            """, baglanti);
        komut.Parameters.AddWithValue("id", id);
        komut.Parameters.AddWithValue("rolAdi", rolAdi);
        komut.Parameters.AddWithValue("aciklama", dto.Aciklama?.Trim() ?? string.Empty);
        komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
        await komut.ExecuteNonQueryAsync();

        return (await RolGetirAsync(baglanti, id), null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(ClaimsPrincipal kullanici, int id)
    {
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var rol = await RolGetirAsync(baglanti, id);
        if (rol is null)
        {
            return (false, "Rol bulunamadı.");
        }

        if (rol.KullaniciSayisi > 0)
        {
            return (false, "Bu role atanmış kullanıcılar var. Önce kullanıcıların rollerini değiştirin.");
        }

        await using var transaction = await baglanti.BeginTransactionAsync();

        await using (var sayfaYetkiSil = new NpgsqlCommand(
            """DELETE FROM "RolSayfaYetki" WHERE "RolId" = @id""", baglanti, transaction))
        {
            sayfaYetkiSil.Parameters.AddWithValue("id", id);
            await sayfaYetkiSil.ExecuteNonQueryAsync();
        }

        try
        {
            await using var eskiYetkiSil = new NpgsqlCommand(
                """DELETE FROM "RolYetki" WHERE "RolId" = @id""", baglanti, transaction);
            eskiYetkiSil.Parameters.AddWithValue("id", id);
            await eskiYetkiSil.ExecuteNonQueryAsync();
        }
        catch (PostgresException)
        {
            // Eski RolYetki tablosu yoksa devam et.
        }

        await using (var rolSil = new NpgsqlCommand(
            """DELETE FROM "Rol" WHERE "Id" = @id""", baglanti, transaction))
        {
            rolSil.Parameters.AddWithValue("id", id);
            await rolSil.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return (true, null);
    }

    public async Task<List<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(
        ClaimsPrincipal kullanici,
        int rolId)
    {
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var liste = new List<FirmaRolSayfaYetkiDto>();

        await using var komut = new NpgsqlCommand(
            """
            SELECT s."Id", s."SayfaKodu", s."SayfaAdi", s."SiraNo",
                   COALESCE(rsy."GorebilirMi", FALSE) AS "GorebilirMi",
                   COALESCE(rsy."DegistirebilirMi", FALSE) AS "DegistirebilirMi"
            FROM "Sayfa" s
            LEFT JOIN "RolSayfaYetki" rsy
                ON rsy."SayfaId" = s."Id" AND rsy."RolId" = @rolId
            WHERE s."AktifMi" = TRUE
            ORDER BY s."SiraNo", s."SayfaAdi"
            """, baglanti);
        komut.Parameters.AddWithValue("rolId", rolId);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add(new FirmaRolSayfaYetkiDto
            {
                SayfaId = okuyucu.GetInt32(0),
                SayfaKodu = okuyucu.GetString(1),
                SayfaAdi = okuyucu.GetString(2),
                SiraNo = okuyucu.GetInt32(3),
                GorebilirMi = okuyucu.GetBoolean(4),
                DegistirebilirMi = okuyucu.GetBoolean(5)
            });
        }

        return liste;
    }

    public async Task<(bool Basarili, string? Hata)> RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        FirmaRolYetkiGuncelleDto dto)
    {
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await RolGetirAsync(baglanti, rolId) is null)
        {
            return (false, "Rol bulunamadı.");
        }

        var kalemler = dto.SayfaYetkileri ?? new List<FirmaRolSayfaYetkiKalemDto>();
        var sayfaIdleri = kalemler.Select(k => k.SayfaId).Distinct().ToList();
        if (sayfaIdleri.Count > 0)
        {
            await using var sayKomut = new NpgsqlCommand(
                """SELECT COUNT(*) FROM "Sayfa" WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE""", baglanti);
            sayKomut.Parameters.AddWithValue("ids", sayfaIdleri.ToArray());
            var sayi = Convert.ToInt32(await sayKomut.ExecuteScalarAsync());
            if (sayi != sayfaIdleri.Count)
            {
                return (false, "Seçilen sayfalardan biri geçersiz.");
            }
        }

        await using var transaction = await baglanti.BeginTransactionAsync();
        await using (var sil = new NpgsqlCommand(
            """DELETE FROM "RolSayfaYetki" WHERE "RolId" = @rolId""", baglanti, transaction))
        {
            sil.Parameters.AddWithValue("rolId", rolId);
            await sil.ExecuteNonQueryAsync();
        }

        foreach (var kalem in kalemler)
        {
            if (!kalem.GorebilirMi && !kalem.DegistirebilirMi)
            {
                continue;
            }

            await using var ekle = new NpgsqlCommand(
                """
                INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
                VALUES (@rolId, @sayfaId, @gorebilir, @degistir)
                """, baglanti, transaction);
            ekle.Parameters.AddWithValue("rolId", rolId);
            ekle.Parameters.AddWithValue("sayfaId", kalem.SayfaId);
            ekle.Parameters.AddWithValue("gorebilir", kalem.GorebilirMi || kalem.DegistirebilirMi);
            ekle.Parameters.AddWithValue("degistir", kalem.DegistirebilirMi);
            await ekle.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return (true, null);
    }

    private static async Task<FirmaRolDto?> RolGetirAsync(NpgsqlConnection baglanti, int id)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT r."Id", r."RolAdi", r."Aciklama", r."AktifMi", r."OlusturmaTarihi",
                   (SELECT COUNT(*) FROM "KullaniciRol" kr WHERE kr."RolId" = r."Id") AS "KullaniciSayisi"
            FROM "Rol" r
            WHERE r."Id" = @id
            """, baglanti);
        komut.Parameters.AddWithValue("id", id);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return null;
        }

        return new FirmaRolDto
        {
            Id = okuyucu.GetInt32(0),
            RolAdi = okuyucu.GetString(1),
            Aciklama = okuyucu.GetString(2),
            AktifMi = okuyucu.GetBoolean(3),
            OlusturmaTarihi = okuyucu.GetDateTime(4),
            KullaniciSayisi = Convert.ToInt32(okuyucu.GetInt64(5))
        };
    }

    private static async Task<bool> RolAdiVarMiAsync(NpgsqlConnection baglanti, string rolAdi, int? haricId)
    {
        if (haricId.HasValue)
        {
            await using var komut = new NpgsqlCommand(
                """
                SELECT COUNT(*) FROM "Rol"
                WHERE LOWER("RolAdi") = LOWER(@rolAdi) AND "Id" <> @haricId
                """, baglanti);
            komut.Parameters.AddWithValue("rolAdi", rolAdi);
            komut.Parameters.AddWithValue("haricId", haricId.Value);
            return Convert.ToInt32(await komut.ExecuteScalarAsync()) > 0;
        }

        await using var komutYeni = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM "Rol"
            WHERE LOWER("RolAdi") = LOWER(@rolAdi)
            """, baglanti);
        komutYeni.Parameters.AddWithValue("rolAdi", rolAdi);
        return Convert.ToInt32(await komutYeni.ExecuteScalarAsync()) > 0;
    }
}
