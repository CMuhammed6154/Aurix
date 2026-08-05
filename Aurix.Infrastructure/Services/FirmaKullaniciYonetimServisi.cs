using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaKullaniciYonetimServisi
{
    Task<SayfalamaYanit<FirmaKullaniciDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20);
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

    public async Task<SayfalamaYanit<FirmaKullaniciDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);

        int toplam;
        await using (var sayim = new NpgsqlCommand("""SELECT COUNT(*) FROM "Kullanici" """, baglanti))
        {
            toplam = Convert.ToInt32(await sayim.ExecuteScalarAsync());
        }

        var liste = new List<FirmaKullaniciDto>();
        await using (var komut = new NpgsqlCommand(
            """
            SELECT "Id", "AdSoyad", "Email", "AktifMi", "OlusturmaTarihi"
            FROM "Kullanici"
            ORDER BY "AdSoyad"
            LIMIT @limit OFFSET @offset
            """, baglanti))
        {
            komut.Parameters.AddWithValue("limit", b);
            komut.Parameters.AddWithValue("offset", (s - 1) * b);
            await using var okuyucu = await komut.ExecuteReaderAsync();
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

        if (liste.Count > 0)
        {
            await RolleriTopluDoldurAsync(baglanti, liste);
            await SubeleriTopluDoldurAsync(baglanti, firmaId, liste);
        }

        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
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
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(baglanti, firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

        if (await EmailVarMiAsync(baglanti, dto.Email.Trim(), null))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        var rolHata = await RolleriDogrulaAsync(baglanti, dto.RolIdleri);
        if (rolHata is not null)
        {
            return (null, rolHata);
        }

        var varsayilanSubeId = dto.SubeIdleri.Distinct().First();
        await using var transaction = await baglanti.BeginTransactionAsync();
        int kullaniciId;
        await using (var komut = new NpgsqlCommand(
            """
            INSERT INTO "Kullanici" ("Guid", "AdSoyad", "Email", "SifreHash", "AktifMi", "VarsayilanSubeId", "OlusturmaTarihi")
            VALUES (@guid, @adSoyad, @email, @sifreHash, @aktifMi, @varsayilanSubeId, NOW())
            RETURNING "Id"
            """, baglanti, transaction))
        {
            komut.Parameters.AddWithValue("guid", Guid.NewGuid());
            komut.Parameters.AddWithValue("adSoyad", dto.AdSoyad.Trim());
            komut.Parameters.AddWithValue("email", dto.Email.Trim());
            komut.Parameters.AddWithValue("sifreHash", SifreYardimcisi.Hashle(dto.Sifre));
            komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
            komut.Parameters.AddWithValue("varsayilanSubeId", varsayilanSubeId);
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
        await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(baglanti, firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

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

        var varsayilanSubeId = dto.SubeIdleri.Distinct().First();
        await using var transaction = await baglanti.BeginTransactionAsync();
        await using (var komut = new NpgsqlCommand(
            """
            UPDATE "Kullanici"
            SET "AdSoyad" = @adSoyad,
                "Email" = @email,
                "AktifMi" = @aktifMi,
                "VarsayilanSubeId" = CASE
                    WHEN "VarsayilanSubeId" = ANY(@subeIds) THEN "VarsayilanSubeId"
                    ELSE @varsayilanSubeId
                END
            WHERE "Id" = @id
            """, baglanti, transaction))
        {
            komut.Parameters.AddWithValue("id", id);
            komut.Parameters.AddWithValue("adSoyad", dto.AdSoyad.Trim());
            komut.Parameters.AddWithValue("email", dto.Email.Trim());
            komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
            komut.Parameters.AddWithValue("varsayilanSubeId", varsayilanSubeId);
            komut.Parameters.AddWithValue("subeIds", dto.SubeIdleri.Distinct().ToArray());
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
        var sifreHata = SifreYardimcisi.PolitikaKontrolEt(dto.YeniSifre);
        if (sifreHata is not null)
        {
            return (null, sifreHata);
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

        if (sifreZorunlu)
        {
            var sifreHata = SifreYardimcisi.PolitikaKontrolEt(sifre);
            if (sifreHata is not null)
            {
                return sifreHata;
            }
        }

        return null;
    }

    private async Task<string?> SubeleriDogrulaAsync(
        NpgsqlConnection baglanti,
        int firmaId,
        List<int> subeIdleri)
    {
        var benzersiz = subeIdleri.Distinct().ToArray();
        try
        {
            await using var komut = new NpgsqlCommand(
                """
                SELECT COUNT(*) FROM "Subeler"
                WHERE "Id" = ANY(@ids) AND "AktifMi" = TRUE
                """, baglanti);
            komut.Parameters.AddWithValue("ids", benzersiz);
            var sayi = Convert.ToInt32(await komut.ExecuteScalarAsync());
            if (sayi != benzersiz.Length)
            {
                return "Seçilen şubelerden biri geçersiz veya pasif.";
            }

            return null;
        }
        catch (PostgresException)
        {
            var aktifSubeler = await _db.FirmaSube
                .AsNoTracking()
                .Where(s => s.FirmaId == firmaId && s.AktifMi && benzersiz.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            if (aktifSubeler.Count != benzersiz.Length)
            {
                return "Seçilen şubelerden biri geçersiz veya pasif.";
            }

            return null;
        }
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
        await RolleriTopluDoldurAsync(baglanti, [kayit]);
    }

    private static async Task RolleriTopluDoldurAsync(NpgsqlConnection baglanti, List<FirmaKullaniciDto> liste)
    {
        var ids = liste.Select(k => k.Id).ToArray();
        var map = liste.ToDictionary(k => k.Id);
        await using var komut = new NpgsqlCommand(
            """
            SELECT kr."KullaniciId", r."Id", r."RolAdi"
            FROM "KullaniciRol" kr
            INNER JOIN "Rol" r ON r."Id" = kr."RolId"
            WHERE kr."KullaniciId" = ANY(@ids)
            ORDER BY r."RolAdi"
            """, baglanti);
        komut.Parameters.AddWithValue("ids", ids);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            var kullaniciId = okuyucu.GetInt32(0);
            if (!map.TryGetValue(kullaniciId, out var kayit))
            {
                continue;
            }

            kayit.RolIdleri.Add(okuyucu.GetInt32(1));
            kayit.Roller.Add(okuyucu.GetString(2));
        }
    }

    private async Task SubeleriDoldurAsync(NpgsqlConnection baglanti, int firmaId, FirmaKullaniciDto kayit)
    {
        await SubeleriTopluDoldurAsync(baglanti, firmaId, [kayit]);
    }

    private async Task SubeleriTopluDoldurAsync(
        NpgsqlConnection baglanti,
        int firmaId,
        List<FirmaKullaniciDto> liste)
    {
        var ids = liste.Select(k => k.Id).ToArray();
        var map = liste.ToDictionary(k => k.Id);
        var kullaniciSube = new List<(int KullaniciId, int SubeId)>();

        await using (var komut = new NpgsqlCommand(
            """
            SELECT "KullaniciId", "SubeId"
            FROM "KullaniciSube"
            WHERE "KullaniciId" = ANY(@ids)
            """, baglanti))
        {
            komut.Parameters.AddWithValue("ids", ids);
            await using var okuyucu = await komut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                kullaniciSube.Add((okuyucu.GetInt32(0), okuyucu.GetInt32(1)));
            }
        }

        if (kullaniciSube.Count == 0)
        {
            return;
        }

        var subeIdleri = kullaniciSube.Select(x => x.SubeId).Distinct().ToArray();
        var subeAdlari = new Dictionary<int, string>();

        try
        {
            await using var komut = new NpgsqlCommand(
                """
                SELECT "Id", "SubeAdi"
                FROM "Subeler"
                WHERE "Id" = ANY(@ids)
                """, baglanti);
            komut.Parameters.AddWithValue("ids", subeIdleri);
            await using var okuyucu = await komut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                subeAdlari[okuyucu.GetInt32(0)] = okuyucu.GetString(1);
            }
        }
        catch (PostgresException)
        {
            // fallback merkez
        }

        if (subeAdlari.Count == 0)
        {
            var merkez = await _db.FirmaSube
                .AsNoTracking()
                .Where(s => s.FirmaId == firmaId && subeIdleri.Contains(s.Id))
                .Select(s => new { s.Id, s.SubeAdi })
                .ToListAsync();
            foreach (var s in merkez)
            {
                subeAdlari[s.Id] = s.SubeAdi;
            }
        }

        foreach (var (kullaniciId, subeId) in kullaniciSube.OrderBy(x => subeAdlari.GetValueOrDefault(x.SubeId)))
        {
            if (!map.TryGetValue(kullaniciId, out var kayit) || !subeAdlari.TryGetValue(subeId, out var ad))
            {
                continue;
            }

            kayit.Subeler.Add(new FirmaKullaniciSubeDto { SubeId = subeId, SubeAdi = ad });
        }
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
