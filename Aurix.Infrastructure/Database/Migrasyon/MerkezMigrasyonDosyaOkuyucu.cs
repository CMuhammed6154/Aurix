using System.Text.RegularExpressions;

namespace Aurix.Infrastructure.Database.Migrasyon;

/// <summary>
/// Merkez migration SQL dosyalarını okur (opsiyonel klasör).
/// Klasör yoksa gömülü MerkezMigrasyonKayitDefteri kullanılır.
/// Dosya adı (varsa): 001_Aciklama.sql veya V001__Aciklama.sql
/// Şema kaynağı: sql/aurix_sema.sql BÖLÜM 3A
/// </summary>
public sealed class MerkezMigrasyonDosyaOkuyucu : IMerkezMigrasyonDosyaOkuyucu
{
    private static readonly Regex DosyaDeseni = new(
        @"^(?:V)?(?<no>\d+)(?:__|_)(?<ad>.+)\.sql$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IHostEnvironment _ortam;
    private readonly ILogger<MerkezMigrasyonDosyaOkuyucu> _logger;

    public MerkezMigrasyonDosyaOkuyucu(
        IHostEnvironment ortam,
        ILogger<MerkezMigrasyonDosyaOkuyucu> logger)
    {
        _ortam = ortam;
        _logger = logger;
    }

    public IReadOnlyList<MerkezMigrasyonTanimi> Oku()
    {
        foreach (var klasor in AdayKlasorler())
        {
            if (!Directory.Exists(klasor))
            {
                continue;
            }

            var dosyalar = Directory.GetFiles(klasor, "*.sql", SearchOption.TopDirectoryOnly);
            if (dosyalar.Length == 0)
            {
                continue;
            }

            var liste = dosyalar
                .Select(ParseEt)
                .Where(t => t is not null)
                .Cast<MerkezMigrasyonTanimi>()
                .OrderBy(t => t.Versiyon)
                .ToList();

            if (liste.Count > 0)
            {
                _logger.LogInformation(
                    "Merkez migration dosyaları okundu. Klasor={Klasor} Adet={Adet}",
                    klasor,
                    liste.Count);
                return liste;
            }
        }

        _logger.LogWarning("Merkez migration SQL klasörü bulunamadı; gömülü kayıt defteri kullanılıyor.");
        return MerkezMigrasyonKayitDefteri.Gomulu;
    }

    private IEnumerable<string> AdayKlasorler()
    {
        yield return Path.Combine(_ortam.ContentRootPath, "sql", "merkez-migrasyon");
        yield return Path.Combine(AppContext.BaseDirectory, "sql", "merkez-migrasyon");

        // Geliştirme: repo kökü sql/merkez-migrasyon (Aurix.Api üstü)
        var ust = Directory.GetParent(_ortam.ContentRootPath)?.FullName;
        if (!string.IsNullOrEmpty(ust))
        {
            yield return Path.Combine(ust, "sql", "merkez-migrasyon");
        }
    }

    private static MerkezMigrasyonTanimi? ParseEt(string yol)
    {
        var ad = Path.GetFileName(yol);
        var m = DosyaDeseni.Match(ad);
        if (!m.Success)
        {
            return null;
        }

        var no = int.Parse(m.Groups["no"].Value, System.Globalization.CultureInfo.InvariantCulture);
        var aciklama = m.Groups["ad"].Value.Replace('_', ' ').Trim();
        var sql = File.ReadAllText(yol);
        return new MerkezMigrasyonTanimi(no, ad, aciklama, sql);
    }
}

/// <summary>Dosya yoksa kullanılacak gömülü merkez migration'lar.</summary>
public static class MerkezMigrasyonKayitDefteri
{
    public static IReadOnlyList<MerkezMigrasyonTanimi> Gomulu { get; } =
    [
        new(
            1,
            "001_BildirimDuyuruVeGirisGuvenlik.sql",
            "Bildirim duyuru alanları ve admin giriş güvenlik kolonları",
            MerkezMigrasyonSql.V001),
        new(
            2,
            "002_SistemYoneticisiRefreshToken.sql",
            "Admin refresh token tablosu (C-19)",
            MerkezMigrasyonSql.V002),
        new(
            3,
            "003_LisansPaketiTamirModulu.sql",
            "Kısıtlı lisans paketlerinin modül listesine eksik Tamir modülünü ekler",
            MerkezMigrasyonSql.V003)
    ];
}

internal static class MerkezMigrasyonSql
{
    public const string V001 =
        """
        ALTER TABLE "Bildirimler"
            ADD COLUMN IF NOT EXISTS "AdminKaynakliMi" BOOLEAN NOT NULL DEFAULT FALSE;
        ALTER TABLE "Bildirimler"
            ADD COLUMN IF NOT EXISTS "DuyuruMu" BOOLEAN NOT NULL DEFAULT FALSE;

        ALTER TABLE "SistemYoneticisi"
            ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
        ALTER TABLE "SistemYoneticisi"
            ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
        ALTER TABLE "SistemYoneticisi"
            ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;

        UPDATE "Bildirimler"
        SET "AdminKaynakliMi" = TRUE
        WHERE "FirmaId" IS NULL AND "AdminKaynakliMi" = FALSE;

        UPDATE "Bildirimler"
        SET "DuyuruMu" = FALSE
        WHERE "Baslik" IN (
            'Yeni kullanıcı oluşturuldu',
            'Yetki değiştirildi',
            'Otomatik yedek alındı',
            'Otomatik yedekleme hatası'
        );

        UPDATE "Bildirimler"
        SET "DuyuruMu" = TRUE
        WHERE "DuyuruMu" = FALSE
          AND "Baslik" NOT IN (
            'Yeni kullanıcı oluşturuldu',
            'Yetki değiştirildi',
            'Otomatik yedek alındı',
            'Otomatik yedekleme hatası'
          );

        CREATE INDEX IF NOT EXISTS "IX_Bildirimler_AdminKaynakliMi"
            ON "Bildirimler" ("AdminKaynakliMi");
        CREATE INDEX IF NOT EXISTS "IX_Bildirimler_DuyuruMu"
            ON "Bildirimler" ("DuyuruMu");
        """;

    public const string V002 =
        """
        CREATE TABLE IF NOT EXISTS "SistemYoneticisiRefreshToken"
        (
            "Id" SERIAL PRIMARY KEY,
            "SistemYoneticisiId" INTEGER NOT NULL REFERENCES "SistemYoneticisi" ("Id") ON DELETE CASCADE,
            "TokenHash" TEXT NOT NULL,
            "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
            "BitisTarihi" TIMESTAMP NOT NULL,
            "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE,
            "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE
        );

        CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemYoneticisiRefreshToken_TokenHash"
            ON "SistemYoneticisiRefreshToken" ("TokenHash");

        CREATE INDEX IF NOT EXISTS "IX_SistemYoneticisiRefreshToken_SistemYoneticisiId"
            ON "SistemYoneticisiRefreshToken" ("SistemYoneticisiId");

        CREATE INDEX IF NOT EXISTS "IX_SistemYoneticisiRefreshToken_Gecerlilik"
            ON "SistemYoneticisiRefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");
        """;

    // Boş liste "kısıt yok" demektir; yalnızca dolu (kısıtlı) paketlere Tamir eklenir.
    // Geçerli JSON dizisi olmayan eski değerlere dokunulmaz. Tekrar çalıştırılabilir.
    public const string V003 =
        """
        DO $lisans_tamir$
        DECLARE
            r RECORD;
            j JSONB;
        BEGIN
            FOR r IN SELECT "Id", "ModulListesi" FROM "LisansPaketi" LOOP
                BEGIN
                    j := r."ModulListesi"::JSONB;
                EXCEPTION WHEN OTHERS THEN
                    CONTINUE;
                END;

                IF jsonb_typeof(j) = 'array'
                   AND jsonb_array_length(j) > 0
                   AND NOT EXISTS (
                       SELECT 1 FROM jsonb_array_elements_text(j) e
                       WHERE lower(e) IN ('tamir', 'servis', 'tamir / servis')
                   )
                THEN
                    UPDATE "LisansPaketi"
                    SET "ModulListesi" = (j || '["Tamir"]'::JSONB)::TEXT,
                        "GuncellemeTarihi" = NOW()
                    WHERE "Id" = r."Id";
                END IF;
            END LOOP;
        END
        $lisans_tamir$;
        """;
}
