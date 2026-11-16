using System.Security.Claims;
using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.FirmaDatabase.Transaction;

namespace Aurix.Infrastructure.Data;

public sealed class KullaniciTercihiRepository : FirmaDbRepositoryTemeli, IKullaniciTercihiRepository
{
    public KullaniciTercihiRepository(
        IFirmaDbBaglantiFabrikasi baglantiFabrikasi,
        IFirmaDbTransactionServisi transactionServisi)
        : base(baglantiFabrikasi, transactionServisi)
    {
    }

    public async Task<KullaniciTercihiDto> GetirAsync(
        ClaimsPrincipal kullanici,
        int kullaniciId,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var kayit = await oturum.TekVeyaVarsayilanAsync<KullaniciTercihiDto>(
            """
            SELECT "KullaniciId", "Tema", "Yogunluk"
            FROM "KullaniciTercihi"
            WHERE "KullaniciId" = @kullaniciId
            """,
            new { kullaniciId },
            iptalToken);

        return kayit ?? new KullaniciTercihiDto
        {
            KullaniciId = kullaniciId,
            Tema = KullaniciTemalari.KlasikAltin,
            Yogunluk = KullaniciYogunluklari.Normal
        };
    }

    public async Task<KullaniciTercihiDto> KaydetAsync(
        ClaimsPrincipal kullanici,
        int kullaniciId,
        string tema,
        string yogunluk,
        CancellationToken iptalToken = default)
    {
        await using var oturum = await OturumAcAsync(kullanici, iptalToken);
        var kayit = await oturum.TekVeyaVarsayilanAsync<KullaniciTercihiDto>(
            """
            INSERT INTO "KullaniciTercihi" ("KullaniciId", "Tema", "Yogunluk", "OlusturmaTarihi")
            VALUES (@kullaniciId, @tema, @yogunluk, NOW())
            ON CONFLICT ("KullaniciId") DO UPDATE SET
                "Tema" = EXCLUDED."Tema",
                "Yogunluk" = EXCLUDED."Yogunluk",
                "GuncellemeTarihi" = NOW()
            RETURNING "KullaniciId", "Tema", "Yogunluk"
            """,
            new { kullaniciId, tema, yogunluk },
            iptalToken);

        return kayit!;
    }
}
