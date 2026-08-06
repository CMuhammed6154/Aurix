namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public sealed record FirmaMigrasyonTanimi(
    int Versiyon,
    string MigrationAdi,
    string Sql);

/// <summary>
/// Firma DB migration kayıt defteri.
/// Birincil kaynak: sql/firma-migrasyon/*.sql (IFirmaMigrasyonDosyaOkuyucu).
/// Bu sınıf gömülü yedek + yardımcı metotlar sağlar.
/// </summary>
public static class FirmaMigrasyonKayitDefteri
{
    /// <summary>Yeni firma oluşturma sonrası baseline (SistemVersiyon tablosu şemada kurulur).</summary>
    public const int BaselineVersiyon = 1;
    public const string BaselineMigrationAdi = "001_SistemVersiyon";

    /// <summary>Dosya okunamazsa kullanılan gömülü migration'lar (001–003, 010).</summary>
    public static IReadOnlyList<FirmaMigrasyonTanimi> Gomulu { get; } =
    [
        new(
            1,
            BaselineMigrationAdi,
            """
            CREATE TABLE IF NOT EXISTS "SistemVersiyon"
            (
                "Id" SERIAL PRIMARY KEY,
                "Versiyon" INTEGER NOT NULL,
                "MigrationAdi" VARCHAR(200) NOT NULL,
                "UygulamaVersiyonu" VARCHAR(50) NOT NULL DEFAULT '',
                "BasariliMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "HataMesaji" TEXT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_SistemVersiyon_Versiyon_Basarili"
                ON "SistemVersiyon" ("Versiyon")
                WHERE "BasariliMi" = TRUE;

            CREATE INDEX IF NOT EXISTS "IX_SistemVersiyon_OlusturmaTarihi"
                ON "SistemVersiyon" ("OlusturmaTarihi" DESC);
            """),
        new(
            2,
            "002_RefreshTokenHash",
            """
            DO $mig$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM information_schema.columns
                    WHERE table_schema = 'public'
                      AND table_name = 'RefreshToken'
                      AND column_name = 'Token'
                ) THEN
                    DELETE FROM "RefreshToken";
                    ALTER TABLE "RefreshToken" RENAME COLUMN "Token" TO "TokenHash";

                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public'
                          AND table_name = 'RefreshToken'
                          AND column_name = 'SonKullanmaTarihi'
                    ) THEN
                        ALTER TABLE "RefreshToken" RENAME COLUMN "SonKullanmaTarihi" TO "BitisTarihi";
                    END IF;

                    ALTER TABLE "RefreshToken"
                        ADD COLUMN IF NOT EXISTS "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE;
                    ALTER TABLE "RefreshToken"
                        ADD COLUMN IF NOT EXISTS "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE;

                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = 'public'
                          AND table_name = 'RefreshToken'
                          AND column_name = 'AktifMi'
                    ) THEN
                        ALTER TABLE "RefreshToken" DROP COLUMN "AktifMi";
                    END IF;

                    DROP INDEX IF EXISTS "IX_RefreshToken_Token";
                    DROP INDEX IF EXISTS "IX_RefreshToken_Aktif_SonKullanma";
                END IF;
            END
            $mig$;

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_RefreshToken_TokenHash"
                ON "RefreshToken" ("TokenHash");

            CREATE INDEX IF NOT EXISTS "IX_RefreshToken_Gecerlilik"
                ON "RefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");
            """),
        new(
            3,
            "003_KullaniciGirisGuvenlik",
            """
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "SonBasarisizGirisTarihi" TIMESTAMP NULL;
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "KilitBitisTarihi" TIMESTAMP NULL;
            """),
        new(
            10,
            "010_Cari",
            """
            CREATE TABLE IF NOT EXISTS "Cari"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "CariKodu" VARCHAR(50) NOT NULL,
                "Unvan" VARCHAR(250) NOT NULL,
                "CariTipi" VARCHAR(30) NOT NULL,
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNumarasi" VARCHAR(50) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Cari_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Cari_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id")
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Cari_FirmaId_CariKodu"
                ON "Cari" ("FirmaId", "CariKodu");

            CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId"
                ON "Cari" ("FirmaId");

            CREATE INDEX IF NOT EXISTS "IX_Cari_Unvan"
                ON "Cari" ("Unvan");

            CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId_AktifMi"
                ON "Cari" ("FirmaId", "AktifMi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_CariTipi"
                ON "Cari" ("CariTipi");

            CREATE TABLE IF NOT EXISTS "CariAdres"
            (
                "Id" SERIAL PRIMARY KEY,
                "CariId" INTEGER NOT NULL,
                "AdresTipi" VARCHAR(30) NOT NULL,
                "Adres" TEXT NOT NULL DEFAULT '',
                "Il" VARCHAR(100) NOT NULL DEFAULT '',
                "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
                "VarsayilanMi" BOOLEAN NOT NULL DEFAULT FALSE,
                CONSTRAINT "FK_CariAdres_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id") ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS "IX_CariAdres_CariId"
                ON "CariAdres" ("CariId");

            CREATE INDEX IF NOT EXISTS "IX_CariAdres_CariId_VarsayilanMi"
                ON "CariAdres" ("CariId", "VarsayilanMi");

            CREATE TABLE IF NOT EXISTS "CariYetkili"
            (
                "Id" SERIAL PRIMARY KEY,
                "CariId" INTEGER NOT NULL,
                "AdSoyad" VARCHAR(150) NOT NULL,
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                CONSTRAINT "FK_CariYetkili_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id") ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS "IX_CariYetkili_CariId"
                ON "CariYetkili" ("CariId");

            CREATE TABLE IF NOT EXISTS "CariHareket"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "CariId" INTEGER NOT NULL,
                "HareketTarihi" TIMESTAMP NOT NULL,
                "HareketTipi" VARCHAR(50) NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "Borc" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "Alacak" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
                "KaynakId" INTEGER NULL,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_CariHareket_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_CariHareket_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_CariHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_CariHareket_Borc" CHECK ("Borc" >= 0),
                CONSTRAINT "CK_CariHareket_Alacak" CHECK ("Alacak" >= 0)
            );

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_FirmaId"
                ON "CariHareket" ("FirmaId");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_SubeId"
                ON "CariHareket" ("SubeId");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_CariId"
                ON "CariHareket" ("CariId");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_HareketTarihi"
                ON "CariHareket" ("HareketTarihi");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_FirmaId_SubeId_HareketTarihi"
                ON "CariHareket" ("FirmaId", "SubeId", "HareketTarihi");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_CariId_HareketTarihi"
                ON "CariHareket" ("CariId", "HareketTarihi");

            CREATE INDEX IF NOT EXISTS "IX_CariHareket_Kaynak"
                ON "CariHareket" ("KaynakTipi", "KaynakId");
            """)
    ];

    /// <summary>Geriye uyumluluk: gömülü liste (test / DI yokken).</summary>
    public static IReadOnlyList<FirmaMigrasyonTanimi> Tum => Gomulu;

    public static IReadOnlyList<FirmaMigrasyonTanimi> EksikleriBul(
        int mevcutVersiyon,
        IReadOnlyList<FirmaMigrasyonTanimi>? kaynak = null) =>
        (kaynak ?? Gomulu)
            .Where(m => m.Versiyon > mevcutVersiyon)
            .OrderBy(m => m.Versiyon)
            .ToList();

    public static int HedefVersiyon(IReadOnlyList<FirmaMigrasyonTanimi>? kaynak = null)
    {
        var liste = kaynak ?? Gomulu;
        return liste.Count == 0 ? 0 : liste.Max(m => m.Versiyon);
    }

    /// <summary>Baseline SQL (SistemVersiyon tablosu CREATE).</summary>
    public static string BaselineSql(IReadOnlyList<FirmaMigrasyonTanimi>? kaynak = null)
    {
        var liste = kaynak ?? Gomulu;
        var baseline = liste.FirstOrDefault(m => m.Versiyon == BaselineVersiyon);
        return baseline?.Sql ?? Gomulu[0].Sql;
    }
}
