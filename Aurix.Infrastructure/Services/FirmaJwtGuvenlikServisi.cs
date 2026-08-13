using Aurix.Application.Authorization;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Tenant;
using Microsoft.Extensions.Caching.Memory;
using Npgsql;

namespace Aurix.Infrastructure.Services;

/// <summary>
/// YetkiSurumu + AktifMi doğrulama. Cache ~20 sn; artırınca invalidasyon.
/// </summary>
public sealed class FirmaJwtGuvenlikServisi : IFirmaJwtGuvenlikServisi
{
    private static readonly TimeSpan OnbellekSure = TimeSpan.FromSeconds(20);

    private readonly IFirmaDbBaglantiFabrikasi _baglantiFabrikasi;
    private readonly IFirmaRefreshTokenServisi _refreshTokenServisi;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly IMemoryCache _cache;

    public FirmaJwtGuvenlikServisi(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaRefreshTokenServisi refreshTokenServisi,
        ITenantContextAccessor tenantAccessor,
        IMemoryCache cache)
    {
        _baglantiFabrikasi = baglantiFabrikasi;
        _refreshTokenServisi = refreshTokenServisi;
        _tenantAccessor = tenantAccessor;
        _cache = cache;
    }

    public async Task<(bool AktifMi, int YetkiSurumu)?> GuvenlikDurumuGetirAsync(
        int kullaniciId,
        CancellationToken iptalToken = default)
    {
        if (kullaniciId <= 0)
        {
            return null;
        }

        var firmaId = _tenantAccessor.Current?.FirmaId ?? 0;
        var anahtar = OnbellekAnahtari(firmaId, kullaniciId);
        if (_cache.TryGetValue(anahtar, out (bool AktifMi, int YetkiSurumu)? cached) && cached.HasValue)
        {
            return cached;
        }

        await using var baglanti = FirmaDbBaglantiFabrikasi.NpgsqlOlarak(
            await _baglantiFabrikasi.AcTenantAsync(iptalToken));
        await using var komut = new NpgsqlCommand(
            """
            SELECT "AktifMi", COALESCE("YetkiSurumu", 1)
            FROM "Kullanici"
            WHERE "Id" = @id
            LIMIT 1
            """, baglanti);
        komut.Parameters.AddWithValue("id", kullaniciId);

        try
        {
            await using var okuyucu = await komut.ExecuteReaderAsync(iptalToken);
            if (!await okuyucu.ReadAsync(iptalToken))
            {
                return null;
            }

            var durum = (okuyucu.GetBoolean(0), okuyucu.GetInt32(1));
            _cache.Set(anahtar, ((bool, int)?)durum, OnbellekSure);
            return durum;
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            // Kolon henüz yoksa eski davranışa düşme: aktif varsay + sürüm 1
            await using var yedek = new NpgsqlCommand(
                """SELECT "AktifMi" FROM "Kullanici" WHERE "Id" = @id LIMIT 1""", baglanti);
            yedek.Parameters.AddWithValue("id", kullaniciId);
            var aktif = await yedek.ExecuteScalarAsync(iptalToken);
            if (aktif is null || aktif is DBNull)
            {
                return null;
            }

            var durum = (Convert.ToBoolean(aktif), 1);
            _cache.Set(anahtar, ((bool, int)?)durum, OnbellekSure);
            return durum;
        }
    }

    public async Task YetkiSurumuArtirAsync(
        int kullaniciId,
        CancellationToken iptalToken = default)
    {
        if (kullaniciId <= 0)
        {
            return;
        }

        await using var baglanti = FirmaDbBaglantiFabrikasi.NpgsqlOlarak(
            await _baglantiFabrikasi.AcTenantAsync(iptalToken));
        try
        {
            await using var komut = new NpgsqlCommand(
                """
                UPDATE "Kullanici"
                SET "YetkiSurumu" = COALESCE("YetkiSurumu", 1) + 1
                WHERE "Id" = @id
                """, baglanti);
            komut.Parameters.AddWithValue("id", kullaniciId);
            await komut.ExecuteNonQueryAsync(iptalToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            return;
        }

        await _refreshTokenServisi.KullaniciTokenleriniIptalEtAsync(baglanti, kullaniciId);
        OnbellegiTemizle(kullaniciId);
    }

    public async Task YetkiSurumuArtirRolIcinAsync(
        int rolId,
        CancellationToken iptalToken = default)
    {
        if (rolId <= 0)
        {
            return;
        }

        await using var baglanti = FirmaDbBaglantiFabrikasi.NpgsqlOlarak(
            await _baglantiFabrikasi.AcTenantAsync(iptalToken));
        List<int> kullaniciIdleri;
        try
        {
            await using var guncelle = new NpgsqlCommand(
                """
                UPDATE "Kullanici" u
                SET "YetkiSurumu" = COALESCE(u."YetkiSurumu", 1) + 1
                FROM "KullaniciRol" kr
                WHERE kr."KullaniciId" = u."Id"
                  AND kr."RolId" = @rolId
                RETURNING u."Id"
                """, baglanti);
            guncelle.Parameters.AddWithValue("rolId", rolId);
            kullaniciIdleri = [];
            await using var okuyucu = await guncelle.ExecuteReaderAsync(iptalToken);
            while (await okuyucu.ReadAsync(iptalToken))
            {
                kullaniciIdleri.Add(okuyucu.GetInt32(0));
            }
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedColumn)
        {
            return;
        }

        foreach (var id in kullaniciIdleri.Distinct())
        {
            await _refreshTokenServisi.KullaniciTokenleriniIptalEtAsync(baglanti, id);
            OnbellegiTemizle(id);
        }
    }

    public void GuvenlikOnbellegiTemizle(int firmaId, int kullaniciId)
    {
        if (kullaniciId <= 0)
        {
            return;
        }

        _cache.Remove(OnbellekAnahtari(firmaId, kullaniciId));
    }

    private void OnbellegiTemizle(int kullaniciId)
    {
        var firmaId = _tenantAccessor.Current?.FirmaId ?? 0;
        GuvenlikOnbellegiTemizle(firmaId, kullaniciId);
    }

    private static string OnbellekAnahtari(int firmaId, int kullaniciId) =>
        $"jwt-guvenlik:{firmaId}:{kullaniciId}";
}
