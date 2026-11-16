using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.Data;
using Npgsql;

namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Satış/alış tamamlandığında muhasebe gönderim kuyruğuna kayıt ekler.
/// Entegrasyon kapalıysa veya tablo henüz migrate edilmemişse sessizce atlar —
/// bu adım satış/alış tamamlamayı HİÇBİR ZAMAN başarısız kılmamalıdır.
/// </summary>
public static class MuhasebeKuyrukYardimcisi
{
    public static async Task EkleAsync(
        IFirmaDbIslemKapsami kapsam,
        int firmaId,
        string hareketTipi,
        int hareketId,
        CancellationToken ct)
    {
        try
        {
            var aktifMi = await kapsam.TekVeyaVarsayilanAsync<bool?>(
                """
                SELECT "AktifMi" FROM "MuhasebeEntegrasyonAyari"
                WHERE "Saglayici" <> 'Yok'
                ORDER BY "Id" LIMIT 1
                """,
                iptalToken: ct);

            if (aktifMi != true)
            {
                return;
            }

            await kapsam.YurutAsync(
                """
                INSERT INTO "MuhasebeGonderimKaydi"
                    ("FirmaId", "HareketTipi", "HareketId", "Durum", "OlusturmaTarihi")
                SELECT @firmaId, @hareketTipi, @hareketId, @durum, @olusturmaTarihi
                WHERE NOT EXISTS (
                    SELECT 1 FROM "MuhasebeGonderimKaydi"
                    WHERE "HareketTipi" = @hareketTipi AND "HareketId" = @hareketId
                )
                """,
                new
                {
                    firmaId,
                    hareketTipi,
                    hareketId,
                    durum = MuhasebeGonderimDurumlari.Beklemede,
                    olusturmaTarihi = DateTime.UtcNow
                },
                ct);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            // Muhasebe entegrasyonu migration'ı bu firma DB'sinde henüz uygulanmamış — yok say.
        }
    }
}
