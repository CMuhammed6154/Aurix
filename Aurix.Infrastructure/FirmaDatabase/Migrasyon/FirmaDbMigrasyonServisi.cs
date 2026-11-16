using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.FirmaDatabase;
using Aurix.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Reflection;

namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public interface IFirmaDbMigrasyonServisi
{
    Task<FirmaVeritabaniDurumDto> DurumGetirAsync(int firmaId);
    Task<FirmaMigrasyonUygulaSonucDto> EksikleriUygulaAsync(int firmaId);
    Task BaselineKaydetAsync(string baglantiDizesi);
}

public sealed class FirmaDbMigrasyonServisi : IFirmaDbMigrasyonServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly IFirmaSubeSyncKontrolServisi _subeSync;
    private readonly IFirmaMigrasyonDosyaOkuyucu _migrasyonOkuyucu;
    private readonly ISistemLogServisi _sistemLog;
    private readonly IHataLogService _hataLog;
    private readonly ILogger<FirmaDbMigrasyonServisi> _logger;

    public FirmaDbMigrasyonServisi(
        AurixMerkezDbContext db,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IFirmaSubeSyncKontrolServisi subeSync,
        IFirmaMigrasyonDosyaOkuyucu migrasyonOkuyucu,
        ISistemLogServisi sistemLog,
        IHataLogService hataLog,
        ILogger<FirmaDbMigrasyonServisi> logger)
    {
        _db = db;
        _baglantiServisi = baglantiServisi;
        _subeSync = subeSync;
        _migrasyonOkuyucu = migrasyonOkuyucu;
        _sistemLog = sistemLog;
        _hataLog = hataLog;
        _logger = logger;
    }

    public async Task<FirmaVeritabaniDurumDto> DurumGetirAsync(int firmaId)
    {
        var firma = await _db.Firma.AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is null)
        {
            return new FirmaVeritabaniDurumDto
            {
                FirmaId = firmaId,
                MigrationDurumu = FirmaMigrationDurumlari.Hata,
                HataMesaji = "Firma bulunamadı."
            };
        }

        var dto = new FirmaVeritabaniDurumDto
        {
            FirmaId = firma.Id,
            VeritabaniAdi = firma.VeritabaniAdi,
            BaglantiVarMi = !string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi)
        };

        if (!dto.BaglantiVarMi)
        {
            dto.MigrationDurumu = FirmaMigrationDurumlari.BaglantiYok;
            dto.SubeSync = new FirmaSubeSyncDurumDto
            {
                Durum = FirmaSubeSyncDurumlari.KontrolEdilemedi,
                HataMesaji = "Şifreli bağlantı bilgisi yok."
            };
            return dto;
        }

        try
        {
            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi!);
            await SistemVersiyonTablosunuGarantiEtAsync(baglanti);
            var (versiyon, sonAd) = await MevcutVersiyonAlAsync(baglanti);
            var kayitlar = _migrasyonOkuyucu.Oku();
            var eksikler = FirmaMigrasyonKayitDefteri.EksikleriBul(versiyon, kayitlar);

            dto.DatabaseVersiyon = versiyon > 0 ? versiyon : null;
            dto.SonMigration = sonAd;
            dto.BekleyenMigrationSayisi = eksikler.Count;
            dto.BekleyenMigrationlar = eksikler.Select(e => $"{e.Versiyon}:{e.MigrationAdi}").ToList();
            dto.MigrationDurumu = eksikler.Count == 0
                ? FirmaMigrationDurumlari.Guncel
                : FirmaMigrationDurumlari.EksikMigrationVar;

            dto.SubeSync = await _subeSync.KontrolEtAsync(firma, baglanti);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Firma DB durum okunamadı. FirmaId={FirmaId}", firmaId);
            dto.MigrationDurumu = FirmaMigrationDurumlari.Hata;
            dto.HataMesaji = HassasVeriTemizleyici.Temizle(ex.Message);
            dto.SubeSync = new FirmaSubeSyncDurumDto
            {
                Durum = FirmaSubeSyncDurumlari.KontrolEdilemedi,
                HataMesaji = dto.HataMesaji
            };
        }

        return dto;
    }

    public async Task<FirmaMigrasyonUygulaSonucDto> EksikleriUygulaAsync(int firmaId)
    {
        var sonuc = new FirmaMigrasyonUygulaSonucDto { FirmaId = firmaId };
        var firma = await _db.Firma.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firmaId);
        if (firma is null)
        {
            sonuc.HataMesaji = "Firma bulunamadı.";
            return sonuc;
        }

        if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
        {
            sonuc.HataMesaji = "Firma veritabanı bağlantısı yok.";
            return sonuc;
        }

        try
        {
            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            await SistemVersiyonTablosunuGarantiEtAsync(baglanti);
            var (versiyon, _) = await MevcutVersiyonAlAsync(baglanti);
            var kayitlar = _migrasyonOkuyucu.Oku();
            var eksikler = FirmaMigrasyonKayitDefteri.EksikleriBul(versiyon, kayitlar);

            foreach (var migration in eksikler)
            {
                try
                {
                    await MigrationUygulaAsync(baglanti, migration, firmaId);
                    sonuc.UygulananSayisi++;
                    sonuc.Uygulananlar.Add($"{migration.Versiyon}:{migration.MigrationAdi}");
                    versiyon = migration.Versiyon;
                    sonuc.SonMigration = migration.MigrationAdi;
                    sonuc.DatabaseVersiyon = versiyon;

                    await _sistemLog.EkleAsync(
                        null,
                        "FirmaDbMigrasyon",
                        $"FirmaId={firmaId} Versiyon={migration.Versiyon} {migration.MigrationAdi} uygulandı.",
                        firmaId,
                        basariliMi: true);
                }
                catch (Exception ex)
                {
                    var temiz = HassasVeriTemizleyici.Temizle(ex.Message);
                    await KayitEkleAsync(
                        baglanti,
                        migration.Versiyon,
                        migration.MigrationAdi,
                        basariliMi: false,
                        hataMesaji: temiz);

                    await _hataLog.KaydetAsync(new HataLog
                    {
                        Id = Guid.NewGuid(),
                        FirmaId = firmaId,
                        HataKodu = HataKodlari.System,
                        HataMesaji = $"Firma DB migration başarısız: {migration.MigrationAdi}. {temiz}",
                        StackTrace = HassasVeriTemizleyici.Temizle(ex.ToString()),
                        RequestUrl = $"firma-db-migrasyon/{firmaId}",
                        HttpMethod = "SYSTEM",
                        IpAdresi = string.Empty,
                        OlusturmaTarihi = DateTime.UtcNow,
                        Durum = HataLogDurumlari.Yeni
                    });

                    await _sistemLog.EkleAsync(
                        null,
                        "FirmaDbMigrasyonHata",
                        $"FirmaId={firmaId} Versiyon={migration.Versiyon} {migration.MigrationAdi} HATA: {HassasVeriTemizleyici.Truncate(temiz, 400)}",
                        firmaId,
                        basariliMi: false);

                    sonuc.HataMesaji =
                        $"Migration durduruldu. FirmaId={firmaId}, Migration={migration.MigrationAdi}: {temiz}";
                    _logger.LogError(ex, "Firma migration durdu. FirmaId={FirmaId} Migration={Ad}",
                        firmaId, migration.MigrationAdi);
                    return sonuc;
                }
            }

            // Şema (migrasyonlar) güncel; zorunlu sistem katalog verilerini (C-23) ayrı,
            // idempotent bir adım olarak doğrula/uygula — migration SQL'inden bağımsızdır,
            // işletme verisi oluşturmaz, mükerrer çağrıda ekstra kayıt üretmez.
            await FirmaSemaOlusturucu.VarsayilanKatalogVerileriniEkleAsync(baglanti, firmaId);

            sonuc.Basarili = true;
            sonuc.DatabaseVersiyon = versiyon > 0 ? versiyon : null;
            if (string.IsNullOrEmpty(sonuc.SonMigration) && versiyon > 0)
            {
                var (_, sonAd) = await MevcutVersiyonAlAsync(baglanti);
                sonuc.SonMigration = sonAd;
            }
        }
        catch (Exception ex)
        {
            sonuc.HataMesaji = HassasVeriTemizleyici.Temizle(ex.Message);
            _logger.LogError(ex, "Firma migration bağlantı hatası. FirmaId={FirmaId}", firmaId);
        }

        return sonuc;
    }

    public async Task BaselineKaydetAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();
        await SistemVersiyonTablosunuGarantiEtAsync(baglanti);
        var (versiyon, _) = await MevcutVersiyonAlAsync(baglanti);
        if (versiyon >= FirmaMigrasyonKayitDefteri.BaselineVersiyon)
        {
            return;
        }

        // Şema zaten kuruldu; baseline kaydını yaz (SQL tekrar çalıştırmaya gerek yok)
        await KayitEkleAsync(
            baglanti,
            FirmaMigrasyonKayitDefteri.BaselineVersiyon,
            FirmaMigrasyonKayitDefteri.BaselineMigrationAdi,
            basariliMi: true,
            hataMesaji: null);
    }

    private async Task SistemVersiyonTablosunuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        var sql = FirmaMigrasyonKayitDefteri.BaselineSql(_migrasyonOkuyucu.Oku());
        await using var komut = new NpgsqlCommand(sql, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task<(int Versiyon, string? MigrationAdi)> MevcutVersiyonAlAsync(
        NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "Versiyon", "MigrationAdi"
            FROM "SistemVersiyon"
            WHERE "BasariliMi" = TRUE
            ORDER BY "Versiyon" DESC
            LIMIT 1
            """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return (0, null);
        }

        return (okuyucu.GetInt32(0), okuyucu.GetString(1));
    }

    private static async Task MigrationUygulaAsync(
        NpgsqlConnection baglanti,
        FirmaMigrasyonTanimi migration,
        int firmaId)
    {
        await using var tx = await baglanti.BeginTransactionAsync();
        try
        {
            var sql = migration.Sql.Replace("__FIRMA_ID__", firmaId.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            await using (var komut = new NpgsqlCommand(sql, baglanti, tx))
            {
                // Merkez migration çalıştırıcısıyla aynı eşik: büyük tablo backfill'leri
                // (örn. var olan kayıtları güncelleyen UPDATE'ler) varsayılan 30s'yi aşabilir.
                komut.CommandTimeout = 120;
                await komut.ExecuteNonQueryAsync();
            }

            await KayitEkleAsync(
                baglanti,
                migration.Versiyon,
                migration.MigrationAdi,
                basariliMi: true,
                hataMesaji: null,
                tx);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private static async Task KayitEkleAsync(
        NpgsqlConnection baglanti,
        int versiyon,
        string migrationAdi,
        bool basariliMi,
        string? hataMesaji,
        NpgsqlTransaction? tx = null)
    {
        var uygulamaVersiyonu = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0";
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "SistemVersiyon"
                ("Versiyon", "MigrationAdi", "UygulamaVersiyonu", "BasariliMi", "OlusturmaTarihi", "HataMesaji")
            VALUES
                (@versiyon, @adi, @uygulama, @basarili, NOW(), @hata)
            """, baglanti, tx);
        komut.Parameters.AddWithValue("versiyon", versiyon);
        komut.Parameters.AddWithValue("adi", migrationAdi);
        komut.Parameters.AddWithValue("uygulama", uygulamaVersiyonu);
        komut.Parameters.AddWithValue("basarili", basariliMi);
        komut.Parameters.AddWithValue("hata", (object?)hataMesaji ?? DBNull.Value);
        await komut.ExecuteNonQueryAsync();
    }
}
