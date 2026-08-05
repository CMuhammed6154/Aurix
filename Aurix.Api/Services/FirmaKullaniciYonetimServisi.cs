using Aurix.Api.Data;
using Aurix.Api.DTOs;
using Aurix.Api.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Api.Services;

public interface IFirmaKullaniciYonetimServisi
{
    Task<List<FirmaKullaniciDto>> ListeleAsync(ClaimsPrincipal kullanici);
    Task<FirmaKullaniciDto?> GetirAsync(ClaimsPrincipal kullanici, int id);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> OlusturAsync(ClaimsPrincipal kullanici, FirmaKullaniciOlusturDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> GuncelleAsync(ClaimsPrincipal kullanici, int id, FirmaKullaniciGuncelleDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> SifreDegistirAsync(ClaimsPrincipal kullanici, int id, FirmaKullaniciSifreDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> PasifYapAsync(ClaimsPrincipal kullanici, int id);
}

public class FirmaKullaniciYonetimServisi : IFirmaKullaniciYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly AurixMerkezDbContext _db;

    public FirmaKullaniciYonetimServisi(
        IFirmaOturumBaglantiServisi oturumBaglanti,
        AurixMerkezDbContext db)
    {
        _oturumBaglanti = oturumBaglanti;
        _db = db;
    }

    public async Task<List<FirmaKullaniciDto>> ListeleAsync(ClaimsPrincipal kullanici)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var liste = new List<FirmaKullaniciDto>();

        await using (var komut = new NpgsqlCommand(
            """
            SELECT "Id", "AdSoyad", "Email", "AktifMi", "OlusturmaTarihi"
            FROM "Kullanici"
            ORDER BY "AdSoyad"
            """, baglanti))
        await using (var okuyucu = await komut.ExecuteReaderAsync())
        {
            while (await okuyucu.ReadAsync())
            {
                liste.Add(new FirmaKullaniciDto
                {
                    Id = okuyucu.GetInt32(0),
                    AdSoyad = okuyucu.GetString(1),
                    Email = okuyucu.GetString(2),
                    AktifMi = okuyucu.GetBoolean(3),
                    OlusturmaTarihi = okuyucu.GetDateTime(4)
                });
            }
        }

        foreach (var kayit in liste)
        {
            await RolleriDoldurAsync(baglanti, kayit);
            await SubeleriDoldurAsync(baglanti, firmaId, kayit);
        }

        return liste;
    }

    public async Task<FirmaKullaniciDto?> GetirAsync(ClaimsPrincipal kullanici, int id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var kayit = await KullaniciGetirAsync(baglanti, id);
        if (kayit is null)
        {
            return null;
        }

        await RolleriDoldurAsync(baglanti, kayit);
        await SubeleriDoldurAsync(baglanti, firmaId, kayit);
        return kayit;
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> OlusturAsync(
        ClaimsPrincipal kullanici,
        FirmaKullaniciOlusturDto dto)
    {
        var dogrulama = Dogrula(dto.AdSoyad, dto.Email, dto.RolIdleri, dto.SubeIdleri, dto.Sifre, sifreZorunlu: true);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await EmailVarMiAsync(baglanti, dto.Email.Trim(), null))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        var rolHata = await RolleriDogrulaAsync(baglanti, dto.RolIdleri);
        if (rolHata is not null)
        {
            return (null, rolHata);
        }

        await using var transaction = await baglanti.BeginTransactionAsync();
        int kullaniciId;
        await using (var komut = new NpgsqlCommand(
            """
            INSERT INTO "Kullanici" ("Guid", "AdSoyad", "Email", "SifreHash", "AktifMi", "OlusturmaTarihi")
            VALUES (@guid, @adSoyad, @email, @sifreHash, @aktifMi, NOW())
            RETURNING "Id"
            """, baglanti, transaction))
        {
            komut.Parameters.AddWithValue("guid", Guid.NewGuid());
            komut.Parameters.AddWithValue("adSoyad", dto.AdSoyad.Trim());
            komut.Parameters.AddWithValue("email", dto.Email.Trim());
            komut.Parameters.AddWithValue("sifreHash", SifreYardimcisi.Hashle(dto.Sifre));
            komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
            kullaniciId = Convert.ToInt32(await komut.ExecuteScalarAsync());
        }

        await RolleriYazAsync(baglanti, transaction, kullaniciId, dto.RolIdleri);
        await SubeleriYazAsync(baglanti, transaction, kullaniciId, dto.SubeIdleri);
        await transaction.CommitAsync();

        var kayit = await GetirAsync(kullanici, kullaniciId);
        return (kayit, null);
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaKullaniciGuncelleDto dto)
    {
        var dogrulama = Dogrula(dto.AdSoyad, dto.Email, dto.RolIdleri, dto.SubeIdleri, null, sifreZorunlu: false);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await KullaniciGetirAsync(baglanti, id) is null)
        {
            return (null, null);
        }

        if (await EmailVarMiAsync(baglanti, dto.Email.Trim(), id))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        var rolHata = await RolleriDogrulaAsync(baglanti, dto.RolIdleri);
        if (rolHata is not null)
        {
            return (null, rolHata);
        }

        await using var transaction = await baglanti.BeginTransactionAsync();
        await using (var komut = new NpgsqlCommand(
            """
            UPDATE "Kullanici"
            SET "AdSoyad" = @adSoyad, "Email" = @email, "AktifMi" = @aktifMi
            WHERE "Id" = @id
            """, baglanti, transaction))
        {
            komut.Parameters.AddWithValue("id", id);
            komut.Parameters.AddWithValue("adSoyad", dto.AdSoyad.Trim());
            komut.Parameters.AddWithValue("email", dto.Email.Trim());
            komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
            await komut.ExecuteNonQueryAsync();
        }

        await using (var silRol = new NpgsqlCommand(
            """DELETE FROM "KullaniciRol" WHERE "KullaniciId" = @id""", baglanti, transaction))
        {
            silRol.Parameters.AddWithValue("id", id);
            await silRol.ExecuteNonQueryAsync();
        }

        await using (var silSube = new NpgsqlCommand(
            """DELETE FROM "KullaniciSube" WHERE "KullaniciId" = @id""", baglanti, transaction))
        {
            silSube.Parameters.AddWithValue("id", id);
            await silSube.ExecuteNonQueryAsync();
        }

        await RolleriYazAsync(baglanti, transaction, id, dto.RolIdleri);
        await SubeleriYazAsync(baglanti, transaction, id, dto.SubeIdleri);
        await transaction.CommitAsync();

        return (await GetirAsync(kullanici, id), null);
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> SifreDegistirAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaKullaniciSifreDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.YeniSifre) || dto.YeniSifre.Trim().Length < 3)
        {
            return (null, "Yeni şifre en az 3 karakter olmalıdır.");
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await KullaniciGetirAsync(baglanti, id) is null)
        {
            return (null, null);
        }

        await using var komut = new NpgsqlCommand(
            """UPDATE "Kullanici" SET "SifreHash" = @hash WHERE "Id" = @id""", baglanti);
        komut.Parameters.AddWithValue("id", id);
        komut.Parameters.AddWithValue("hash", SifreYardimcisi.Hashle(dto.YeniSifre));
        await komut.ExecuteNonQueryAsync();

        return (await GetirAsync(kullanici, id), null);
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> PasifYapAsync(ClaimsPrincipal kullanici, int id)
    {
        var oturumKullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici);
        if (oturumKullaniciId == id)
        {
            return (null, "Kendi hesabınızı pasif yapamazsınız.");
        }

        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        if (await KullaniciGetirAsync(baglanti, id) is null)
        {
            return (null, null);
        }

        await using var komut = new NpgsqlCommand(
            """UPDATE "Kullanici" SET "AktifMi" = FALSE WHERE "Id" = @id""", baglanti);
        komut.Parameters.AddWithValue("id", id);
        await komut.ExecuteNonQueryAsync();

        return (await GetirAsync(kullanici, id), null);
    }

    private static string? Dogrula(
        string adSoyad,
        string email,
        List<int> rolIdleri,
        List<int> subeIdleri,
        string? sifre,
        bool sifreZorunlu)
    {
        if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(email))
        {
            return "Ad Soyad ve Email zorunludur.";
        }

        if (rolIdleri.Count == 0)
        {
            return "En az bir rol seçilmelidir.";
        }

        if (subeIdleri.Count == 0)
        {
            return "Kullanıcı en az bir şubeye bağlı olmalıdır.";
        }

        if (sifreZorunlu && (string.IsNullOrWhiteSpace(sifre) || sifre.Trim().Length < 3))
        {
            return "Şifre en az 3 karakter olmalıdır.";
        }

        return null;
    }

    private async Task<string?> SubeleriDogrulaAsync(int firmaId, List<int> subeIdleri)
    {
        var aktifSubeler = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && s.AktifMi && subeIdleri.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        if (aktifSubeler.Count != subeIdleri.Distinct().Count())
        {
            return "Seçilen şubelerden biri geçersiz veya pasif.";
        }

        return null;
    }

    private static async Task<string?> RolleriDogrulaAsync(NpgsqlConnection baglanti, List<int> rolIdleri)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM "Rol"
            WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE
            """, baglanti);
        komut.Parameters.AddWithValue("ids", rolIdleri.Distinct().ToArray());
        var sayi = Convert.ToInt32(await komut.ExecuteScalarAsync());
        if (sayi != rolIdleri.Distinct().Count())
        {
            return "Seçilen rollerden biri geçersiz veya pasif.";
        }

        return null;
    }

    private static async Task<bool> EmailVarMiAsync(NpgsqlConnection baglanti, string email, int? haricId)
    {
        if (haricId.HasValue)
        {
            await using var komut = new NpgsqlCommand(
                """
                SELECT COUNT(*) FROM "Kullanici"
                WHERE LOWER("Email") = LOWER(@email) AND "Id" <> @haricId
                """, baglanti);
            komut.Parameters.AddWithValue("email", email);
            komut.Parameters.AddWithValue("haricId", haricId.Value);
            return Convert.ToInt32(await komut.ExecuteScalarAsync()) > 0;
        }

        await using var komutYeni = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM "Kullanici"
            WHERE LOWER("Email") = LOWER(@email)
            """, baglanti);
        komutYeni.Parameters.AddWithValue("email", email);
        return Convert.ToInt32(await komutYeni.ExecuteScalarAsync()) > 0;
    }

    private static async Task<FirmaKullaniciDto?> KullaniciGetirAsync(NpgsqlConnection baglanti, int id)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "Id", "AdSoyad", "Email", "AktifMi", "OlusturmaTarihi"
            FROM "Kullanici" WHERE "Id" = @id
            """, baglanti);
        komut.Parameters.AddWithValue("id", id);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return null;
        }

        return new FirmaKullaniciDto
        {
            Id = okuyucu.GetInt32(0),
            AdSoyad = okuyucu.GetString(1),
            Email = okuyucu.GetString(2),
            AktifMi = okuyucu.GetBoolean(3),
            OlusturmaTarihi = okuyucu.GetDateTime(4)
        };
    }

    private static async Task RolleriDoldurAsync(NpgsqlConnection baglanti, FirmaKullaniciDto kayit)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT r."Id", r."RolAdi"
            FROM "KullaniciRol" kr
            INNER JOIN "Rol" r ON r."Id" = kr."RolId"
            WHERE kr."KullaniciId" = @id
            ORDER BY r."RolAdi"
            """, baglanti);
        komut.Parameters.AddWithValue("id", kayit.Id);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            kayit.RolIdleri.Add(okuyucu.GetInt32(0));
            kayit.Roller.Add(okuyucu.GetString(1));
        }
    }

    private async Task SubeleriDoldurAsync(NpgsqlConnection baglanti, int firmaId, FirmaKullaniciDto kayit)
    {
        var subeIdleri = new List<int>();
        await using (var komut = new NpgsqlCommand(
            """SELECT "SubeId" FROM "KullaniciSube" WHERE "KullaniciId" = @id""", baglanti))
        {
            komut.Parameters.AddWithValue("id", kayit.Id);
            await using var okuyucu = await komut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                subeIdleri.Add(okuyucu.GetInt32(0));
            }
        }

        if (subeIdleri.Count == 0)
        {
            return;
        }

        var subeler = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && subeIdleri.Contains(s.Id))
            .Select(s => new FirmaKullaniciSubeDto { SubeId = s.Id, SubeAdi = s.SubeAdi })
            .ToListAsync();

        kayit.Subeler = subeler;
    }

    private static async Task RolleriYazAsync(
        NpgsqlConnection baglanti,
        NpgsqlTransaction transaction,
        int kullaniciId,
        List<int> rolIdleri)
    {
        foreach (var rolId in rolIdleri.Distinct())
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "KullaniciRol" ("Guid", "KullaniciId", "RolId")
                VALUES (@guid, @kullaniciId, @rolId)
                """, baglanti, transaction);
            komut.Parameters.AddWithValue("guid", Guid.NewGuid());
            komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            komut.Parameters.AddWithValue("rolId", rolId);
            await komut.ExecuteNonQueryAsync();
        }
    }

    private static async Task SubeleriYazAsync(
        NpgsqlConnection baglanti,
        NpgsqlTransaction transaction,
        int kullaniciId,
        List<int> subeIdleri)
    {
        foreach (var subeId in subeIdleri.Distinct())
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "KullaniciSube" ("Guid", "KullaniciId", "SubeId")
                VALUES (@guid, @kullaniciId, @subeId)
                """, baglanti, transaction);
            komut.Parameters.AddWithValue("guid", Guid.NewGuid());
            komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            komut.Parameters.AddWithValue("subeId", subeId);
            await komut.ExecuteNonQueryAsync();
        }
    }
}
