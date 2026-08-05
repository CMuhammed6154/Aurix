using Aurix.Domain.Entities;
using Npgsql;

namespace Aurix.Infrastructure.Services;

/// <summary>
/// Merkez FirmaSube (Admin/lisans mirror) → Firma DB Subeler (operasyonel kaynak) senkronu.
/// Id'ler birebir kopyalanır; V1 modülleri Subeler.Id kullanır.
/// </summary>
public interface IFirmaSubeSenkronServisi
{
    Task FirmaDbyeYazAsync(Firma firma, FirmaSube sube);
    Task FirmaTumunuSenkronizeEtAsync(Firma firma, IEnumerable<FirmaSube> subeler);
}

public class FirmaSubeSenkronServisi : IFirmaSubeSenkronServisi
{
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly ILogger<FirmaSubeSenkronServisi> _logger;

    public FirmaSubeSenkronServisi(
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        ILogger<FirmaSubeSenkronServisi> logger)
    {
        _baglantiServisi = baglantiServisi;
        _logger = logger;
    }

    public async Task FirmaDbyeYazAsync(Firma firma, FirmaSube sube)
    {
        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return;
        }

        try
        {
            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            await TabloyuGarantiEtAsync(baglanti);
            await UpsertAsync(baglanti, sube);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Firma Subeler senkronu başarısız. FirmaId={FirmaId} SubeId={SubeId}",
                firma.Id,
                sube.Id);
        }
    }

    public async Task FirmaTumunuSenkronizeEtAsync(Firma firma, IEnumerable<FirmaSube> subeler)
    {
        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            return;
        }

        try
        {
            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            await TabloyuGarantiEtAsync(baglanti);
            foreach (var sube in subeler)
            {
                await UpsertAsync(baglanti, sube);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Firma Subeler toplu senkron başarısız. FirmaId={FirmaId}", firma.Id);
        }
    }

    private static async Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS "Subeler"
            (
                "Id" INTEGER PRIMARY KEY,
                "Guid" UUID NOT NULL DEFAULT gen_random_uuid(),
                "SubeAdi" VARCHAR(200) NOT NULL,
                "SubeKodu" VARCHAR(50) NOT NULL DEFAULT '',
                "YetkiliKisi" VARCHAR(150) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "Adres" TEXT NOT NULL DEFAULT '',
                "Il" VARCHAR(100) NOT NULL DEFAULT '',
                "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
                "PostaKodu" VARCHAR(20) NOT NULL DEFAULT '',
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNo" VARCHAR(50) NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL
            );
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task UpsertAsync(NpgsqlConnection baglanti, FirmaSube sube)
    {
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "Subeler" (
                "Id", "Guid", "SubeAdi", "SubeKodu", "YetkiliKisi", "Telefon", "Email",
                "Adres", "Il", "Ilce", "PostaKodu", "VergiDairesi", "VergiNo",
                "AktifMi", "OlusturmaTarihi", "GuncellemeTarihi")
            VALUES (
                @id, @guid, @subeAdi, @subeKodu, @yetkili, @telefon, @email,
                @adres, @il, @ilce, @posta, @vergiDairesi, @vergiNo,
                @aktifMi, @olusturma, @guncelleme)
            ON CONFLICT ("Id") DO UPDATE SET
                "SubeAdi" = EXCLUDED."SubeAdi",
                "SubeKodu" = EXCLUDED."SubeKodu",
                "YetkiliKisi" = EXCLUDED."YetkiliKisi",
                "Telefon" = EXCLUDED."Telefon",
                "Email" = EXCLUDED."Email",
                "Adres" = EXCLUDED."Adres",
                "Il" = EXCLUDED."Il",
                "Ilce" = EXCLUDED."Ilce",
                "PostaKodu" = EXCLUDED."PostaKodu",
                "VergiDairesi" = EXCLUDED."VergiDairesi",
                "VergiNo" = EXCLUDED."VergiNo",
                "AktifMi" = EXCLUDED."AktifMi",
                "GuncellemeTarihi" = EXCLUDED."GuncellemeTarihi";
            """, baglanti);

        komut.Parameters.AddWithValue("id", sube.Id);
        komut.Parameters.AddWithValue("guid", sube.Guid == Guid.Empty ? Guid.NewGuid() : sube.Guid);
        komut.Parameters.AddWithValue("subeAdi", sube.SubeAdi);
        komut.Parameters.AddWithValue("subeKodu", sube.SubeKodu ?? string.Empty);
        komut.Parameters.AddWithValue("yetkili", sube.YetkiliKisi ?? string.Empty);
        komut.Parameters.AddWithValue("telefon", sube.Telefon ?? string.Empty);
        komut.Parameters.AddWithValue("email", sube.Email ?? string.Empty);
        komut.Parameters.AddWithValue("adres", sube.Adres ?? string.Empty);
        komut.Parameters.AddWithValue("il", sube.Il ?? string.Empty);
        komut.Parameters.AddWithValue("ilce", sube.Ilce ?? string.Empty);
        komut.Parameters.AddWithValue("posta", sube.PostaKodu ?? string.Empty);
        komut.Parameters.AddWithValue("vergiDairesi", sube.VergiDairesi ?? string.Empty);
        komut.Parameters.AddWithValue("vergiNo", sube.VergiNo ?? string.Empty);
        komut.Parameters.AddWithValue("aktifMi", sube.AktifMi);
        komut.Parameters.AddWithValue("olusturma", sube.OlusturmaTarihi);
        komut.Parameters.AddWithValue("guncelleme", (object?)sube.GuncellemeTarihi ?? DBNull.Value);
        await komut.ExecuteNonQueryAsync();
    }
}
