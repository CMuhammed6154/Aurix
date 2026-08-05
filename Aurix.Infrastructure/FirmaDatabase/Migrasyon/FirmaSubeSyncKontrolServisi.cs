using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public interface IFirmaSubeSyncKontrolServisi
{
    Task<FirmaSubeSyncDurumDto> KontrolEtAsync(Firma firma, NpgsqlConnection? acikBaglanti = null);
}

/// <summary>Saf karşılaştırma — birim test edilebilir.</summary>
public static class FirmaSubeSyncKarsilastirici
{
    public static FirmaSubeSyncDurumDto Karsilastir(
        IReadOnlyList<(int Id, Guid Guid)> merkez,
        IReadOnlyList<(int Id, Guid Guid)> firma)
    {
        var merkezMap = merkez.ToDictionary(x => x.Id, x => x.Guid);
        var firmaMap = firma.ToDictionary(x => x.Id, x => x.Guid);
        var merkezIds = merkezMap.Keys.ToHashSet();
        var firmaIds = firmaMap.Keys.ToHashSet();

        var eksik = merkezIds.Except(firmaIds).OrderBy(x => x).ToList();
        var fazla = firmaIds.Except(merkezIds).OrderBy(x => x).ToList();
        var uyumsuz = new List<FirmaSubeIdUyumsuzlukDto>();

        foreach (var id in merkezIds.Intersect(firmaIds))
        {
            var m = merkezMap[id];
            var f = firmaMap[id];
            if (m != f)
            {
                uyumsuz.Add(new FirmaSubeIdUyumsuzlukDto
                {
                    SubeId = id,
                    MerkezGuid = m,
                    FirmaGuid = f,
                    Aciklama = "Aynı Id, farklı Guid."
                });
            }
        }

        var drift = eksik.Count > 0 || fazla.Count > 0 || uyumsuz.Count > 0;
        return new FirmaSubeSyncDurumDto
        {
            Durum = drift ? FirmaSubeSyncDurumlari.DriftVar : FirmaSubeSyncDurumlari.Eslesik,
            MerkezSubeSayisi = merkez.Count,
            FirmaSubeSayisi = firma.Count,
            EksikSubeIdleri = eksik,
            FazlaSubeIdleri = fazla,
            IdUyumsuzluklari = uyumsuz
        };
    }
}

public sealed class FirmaSubeSyncKontrolServisi : IFirmaSubeSyncKontrolServisi
{
    private readonly AurixMerkezDbContext _db;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly ILogger<FirmaSubeSyncKontrolServisi> _logger;

    public FirmaSubeSyncKontrolServisi(
        AurixMerkezDbContext db,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        ILogger<FirmaSubeSyncKontrolServisi> logger)
    {
        _db = db;
        _baglantiServisi = baglantiServisi;
        _logger = logger;
    }

    public async Task<FirmaSubeSyncDurumDto> KontrolEtAsync(Firma firma, NpgsqlConnection? acikBaglanti = null)
    {
        try
        {
            var merkez = await _db.FirmaSube
                .AsNoTracking()
                .Where(s => s.FirmaId == firma.Id)
                .Select(s => new { s.Id, s.Guid })
                .ToListAsync();

            var merkezList = merkez.Select(s => (s.Id, s.Guid)).ToList();

            if (string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi) && acikBaglanti is null)
            {
                return new FirmaSubeSyncDurumDto
                {
                    Durum = FirmaSubeSyncDurumlari.KontrolEdilemedi,
                    MerkezSubeSayisi = merkezList.Count,
                    HataMesaji = "Firma DB bağlantısı yok."
                };
            }

            List<(int Id, Guid Guid)> firmaList;
            if (acikBaglanti is not null)
            {
                firmaList = await FirmaSubeleriOkuAsync(acikBaglanti);
            }
            else
            {
                await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi!);
                firmaList = await FirmaSubeleriOkuAsync(baglanti);
            }

            return FirmaSubeSyncKarsilastirici.Karsilastir(merkezList, firmaList);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Şube sync kontrol başarısız. FirmaId={FirmaId}", firma.Id);
            return new FirmaSubeSyncDurumDto
            {
                Durum = FirmaSubeSyncDurumlari.KontrolEdilemedi,
                HataMesaji = HassasVeriTemizleyici.Temizle(ex.Message)
            };
        }
    }

    private static async Task<List<(int Id, Guid Guid)>> FirmaSubeleriOkuAsync(NpgsqlConnection baglanti)
    {
        var liste = new List<(int, Guid)>();
        await using var komut = new NpgsqlCommand(
            """SELECT "Id", "Guid" FROM "Subeler" ORDER BY "Id" """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add((okuyucu.GetInt32(0), okuyucu.GetGuid(1)));
        }

        return liste;
    }
}
