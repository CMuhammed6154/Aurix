namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public sealed record FirmaMigrasyonTanimi(
    int Versiyon,
    string MigrationAdi,
    string Sql);

/// <summary>
/// Firma DB migration kayıt defteri (API birincil kaynak).
/// İsteğe bağlı sql/firma-migrasyon klasörü varsa DosyaOkuyucu onu okur; yoksa Gomulu.
/// Şema referansı: sql/aurix_sema.sql
/// </summary>
public static class FirmaMigrasyonKayitDefteri
{
    /// <summary>Yeni firma oluşturma sonrası baseline (SistemVersiyon tablosu şemada kurulur).</summary>
    public const int BaselineVersiyon = 1;
    public const string BaselineMigrationAdi = "001_SistemVersiyon";

    /// <summary>API runtime migration'lar (001–003, 010…).</summary>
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
                "CariNo" VARCHAR(20) NOT NULL,
                "CariTipi" VARCHAR(30) NOT NULL,
                "MusteriMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "TedarikciMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "AdSoyad" VARCHAR(150) NOT NULL DEFAULT '',
                "FirmaAdi" VARCHAR(250) NOT NULL DEFAULT '',
                "Unvan" VARCHAR(250) NOT NULL DEFAULT '',
                "KisaAdi" VARCHAR(100) NOT NULL DEFAULT '',
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNumarasi" VARCHAR(50) NOT NULL DEFAULT '',
                "TcKimlikNo" VARCHAR(11) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Telefon2" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "WebSitesi" VARCHAR(250) NOT NULL DEFAULT '',
                "MuhasebeKodu" VARCHAR(50) NOT NULL DEFAULT '',
                "DisSistemId" VARCHAR(100) NOT NULL DEFAULT '',
                "EntegrasyonDurumu" VARCHAR(30) NOT NULL DEFAULT 'Eslesmedi',
                "CariGrubu" VARCHAR(100) NOT NULL DEFAULT '',
                "OzelKod1" VARCHAR(50) NOT NULL DEFAULT '',
                "OzelKod2" VARCHAR(50) NOT NULL DEFAULT '',
                "RiskLimiti" NUMERIC(18, 2) NULL,
                "VadeGun" INTEGER NULL,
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

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Cari_FirmaId_CariNo"
                ON "Cari" ("FirmaId", "CariNo");

            CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId"
                ON "Cari" ("FirmaId");

            CREATE INDEX IF NOT EXISTS "IX_Cari_Unvan"
                ON "Cari" ("Unvan");

            CREATE INDEX IF NOT EXISTS "IX_Cari_AdSoyad"
                ON "Cari" ("AdSoyad");

            CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaAdi"
                ON "Cari" ("FirmaAdi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_KisaAdi"
                ON "Cari" ("KisaAdi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_FirmaId_AktifMi"
                ON "Cari" ("FirmaId", "AktifMi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_CariTipi"
                ON "Cari" ("CariTipi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_MusteriMi"
                ON "Cari" ("MusteriMi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_TedarikciMi"
                ON "Cari" ("TedarikciMi");

            CREATE INDEX IF NOT EXISTS "IX_Cari_MuhasebeKodu"
                ON "Cari" ("MuhasebeKodu");

            CREATE INDEX IF NOT EXISTS "IX_Cari_DisSistemId"
                ON "Cari" ("DisSistemId");

            CREATE INDEX IF NOT EXISTS "IX_Cari_EntegrasyonDurumu"
                ON "Cari" ("EntegrasyonDurumu");

            CREATE INDEX IF NOT EXISTS "IX_Cari_CariGrubu"
                ON "Cari" ("CariGrubu");

            CREATE INDEX IF NOT EXISTS "IX_Cari_TcKimlikNo"
                ON "Cari" ("TcKimlikNo");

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
            """),
        new(
            11,
            "011_CariMusteriTedarikci",
            """
            ALTER TABLE "Cari"
                ADD COLUMN IF NOT EXISTS "MusteriMi" BOOLEAN NOT NULL DEFAULT TRUE;
            ALTER TABLE "Cari"
                ADD COLUMN IF NOT EXISTS "TedarikciMi" BOOLEAN NOT NULL DEFAULT FALSE;

            CREATE INDEX IF NOT EXISTS "IX_Cari_MusteriMi"
                ON "Cari" ("MusteriMi");
            CREATE INDEX IF NOT EXISTS "IX_Cari_TedarikciMi"
                ON "Cari" ("TedarikciMi");
            """),
        new(
            20,
            "020_Urun",
            """
            CREATE TABLE IF NOT EXISTS "Birim"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(30) NOT NULL,
                "Ad" VARCHAR(100) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Birim_FirmaId_Kod"
                ON "Birim" ("FirmaId", "Kod");
            CREATE INDEX IF NOT EXISTS "IX_Birim_FirmaId_AktifMi"
                ON "Birim" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "Marka"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(50) NOT NULL DEFAULT '',
                "Ad" VARCHAR(150) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE INDEX IF NOT EXISTS "IX_Marka_FirmaId"
                ON "Marka" ("FirmaId");
            CREATE INDEX IF NOT EXISTS "IX_Marka_FirmaId_AktifMi"
                ON "Marka" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "Maden"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(30) NOT NULL,
                "Ad" VARCHAR(100) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Maden_FirmaId_Kod"
                ON "Maden" ("FirmaId", "Kod");
            CREATE INDEX IF NOT EXISTS "IX_Maden_FirmaId_AktifMi"
                ON "Maden" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "Ayar"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "MadenId" INTEGER NOT NULL,
                "Kod" VARCHAR(30) NOT NULL,
                "Ad" VARCHAR(100) NOT NULL,
                "Milyem" NUMERIC(10, 6) NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_Ayar_Maden" FOREIGN KEY ("MadenId")
                    REFERENCES "Maden" ("Id")
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Ayar_FirmaId_MadenId_Kod"
                ON "Ayar" ("FirmaId", "MadenId", "Kod");
            CREATE INDEX IF NOT EXISTS "IX_Ayar_FirmaId_MadenId"
                ON "Ayar" ("FirmaId", "MadenId");
            CREATE INDEX IF NOT EXISTS "IX_Ayar_FirmaId_AktifMi"
                ON "Ayar" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "UrunGrubu"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UstGrupId" INTEGER NULL,
                "Kod" VARCHAR(50) NOT NULL DEFAULT '',
                "Ad" VARCHAR(150) NOT NULL,
                "SiraNo" INTEGER NOT NULL DEFAULT 0,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_UrunGrubu_UstGrup" FOREIGN KEY ("UstGrupId")
                    REFERENCES "UrunGrubu" ("Id") ON DELETE SET NULL
            );

            CREATE INDEX IF NOT EXISTS "IX_UrunGrubu_FirmaId"
                ON "UrunGrubu" ("FirmaId");
            CREATE INDEX IF NOT EXISTS "IX_UrunGrubu_FirmaId_AktifMi"
                ON "UrunGrubu" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_UrunGrubu_UstGrupId"
                ON "UrunGrubu" ("UstGrupId");

            CREATE TABLE IF NOT EXISTS "Tas"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(30) NOT NULL,
                "Ad" VARCHAR(100) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Tas_FirmaId_Kod"
                ON "Tas" ("FirmaId", "Kod");
            CREATE INDEX IF NOT EXISTS "IX_Tas_FirmaId_AktifMi"
                ON "Tas" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "Urun"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UrunNo" VARCHAR(20) NOT NULL,
                "UrunAdi" VARCHAR(200) NOT NULL,
                "UrunTipi" VARCHAR(30) NOT NULL,
                "UrunGrubuId" INTEGER NULL,
                "MarkaId" INTEGER NULL,
                "BirimId" INTEGER NULL,
                "MadenId" INTEGER NULL,
                "AyarId" INTEGER NULL,
                "Gram" NUMERIC(18, 4) NULL,
                "HasGram" NUMERIC(18, 4) NULL,
                "IscilikTuru" VARCHAR(50) NOT NULL DEFAULT '',
                "IscilikTutari" NUMERIC(18, 2) NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "MuhasebeKodu" VARCHAR(50) NOT NULL DEFAULT '',
                "DisSistemId" VARCHAR(100) NOT NULL DEFAULT '',
                "EntegrasyonDurumu" VARCHAR(30) NOT NULL DEFAULT 'Eslesmedi',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Urun_UrunGrubu" FOREIGN KEY ("UrunGrubuId")
                    REFERENCES "UrunGrubu" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Urun_Marka" FOREIGN KEY ("MarkaId")
                    REFERENCES "Marka" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Urun_Birim" FOREIGN KEY ("BirimId")
                    REFERENCES "Birim" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Urun_Maden" FOREIGN KEY ("MadenId")
                    REFERENCES "Maden" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Urun_Ayar" FOREIGN KEY ("AyarId")
                    REFERENCES "Ayar" ("Id") ON DELETE SET NULL,
                CONSTRAINT "FK_Urun_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Urun_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id")
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Urun_FirmaId_UrunNo"
                ON "Urun" ("FirmaId", "UrunNo");
            CREATE INDEX IF NOT EXISTS "IX_Urun_FirmaId"
                ON "Urun" ("FirmaId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_FirmaId_AktifMi"
                ON "Urun" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_Urun_UrunTipi"
                ON "Urun" ("UrunTipi");
            CREATE INDEX IF NOT EXISTS "IX_Urun_UrunAdi"
                ON "Urun" ("UrunAdi");
            CREATE INDEX IF NOT EXISTS "IX_Urun_MadenId"
                ON "Urun" ("MadenId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_AyarId"
                ON "Urun" ("AyarId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_UrunGrubuId"
                ON "Urun" ("UrunGrubuId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_MuhasebeKodu"
                ON "Urun" ("MuhasebeKodu");
            CREATE INDEX IF NOT EXISTS "IX_Urun_DisSistemId"
                ON "Urun" ("DisSistemId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_EntegrasyonDurumu"
                ON "Urun" ("EntegrasyonDurumu");

            CREATE TABLE IF NOT EXISTS "UrunBarkod"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "Barkod" VARCHAR(64) NOT NULL,
                "BarkodTipi" VARCHAR(30) NOT NULL DEFAULT 'Ana',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_UrunBarkod_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_UrunBarkod_FirmaId_Barkod"
                ON "UrunBarkod" ("FirmaId", "Barkod");
            CREATE INDEX IF NOT EXISTS "IX_UrunBarkod_UrunId"
                ON "UrunBarkod" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_UrunBarkod_FirmaId_AktifMi"
                ON "UrunBarkod" ("FirmaId", "AktifMi");

            CREATE TABLE IF NOT EXISTS "UrunTas"
            (
                "Id" SERIAL PRIMARY KEY,
                "UrunId" INTEGER NOT NULL,
                "TasId" INTEGER NOT NULL,
                "Adet" INTEGER NOT NULL DEFAULT 1,
                "Karat" NUMERIC(18, 4) NULL,
                "Renk" VARCHAR(50) NOT NULL DEFAULT '',
                "Berraklik" VARCHAR(50) NOT NULL DEFAULT '',
                "Kesim" VARCHAR(50) NOT NULL DEFAULT '',
                "Aciklama" VARCHAR(250) NOT NULL DEFAULT '',
                CONSTRAINT "FK_UrunTas_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_UrunTas_Tas" FOREIGN KEY ("TasId")
                    REFERENCES "Tas" ("Id"),
                CONSTRAINT "CK_UrunTas_Adet" CHECK ("Adet" >= 1)
            );

            CREATE INDEX IF NOT EXISTS "IX_UrunTas_UrunId"
                ON "UrunTas" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_UrunTas_TasId"
                ON "UrunTas" ("TasId");

            -- Temel tanımlar (migration runner __FIRMA_ID__ yerine gerçek firma kimliğini yazar)
            INSERT INTO "Birim" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
            SELECT __FIRMA_ID__, v."Kod", v."Ad", TRUE, NOW()
            FROM (VALUES
                ('AD', 'Adet'),
                ('GR', 'Gram'),
                ('KG', 'Kilogram')
            ) AS v("Kod", "Ad")
            WHERE NOT EXISTS (
                SELECT 1 FROM "Birim" b
                WHERE b."FirmaId" = __FIRMA_ID__ AND b."Kod" = v."Kod"
            );

            INSERT INTO "Maden" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
            SELECT __FIRMA_ID__, v."Kod", v."Ad", TRUE, NOW()
            FROM (VALUES
                ('AU', 'Altın'),
                ('AG', 'Gümüş'),
                ('PT', 'Platin')
            ) AS v("Kod", "Ad")
            WHERE NOT EXISTS (
                SELECT 1 FROM "Maden" m
                WHERE m."FirmaId" = __FIRMA_ID__ AND m."Kod" = v."Kod"
            );

            INSERT INTO "Ayar" ("FirmaId", "MadenId", "Kod", "Ad", "Milyem", "AktifMi", "OlusturmaTarihi")
            SELECT m."FirmaId", m."Id", v."Kod", v."Ad", v."Milyem", TRUE, NOW()
            FROM "Maden" m
            INNER JOIN (VALUES
                ('AU', '14', '14 Ayar', 0.585000),
                ('AU', '18', '18 Ayar', 0.750000),
                ('AU', '22', '22 Ayar', 0.916000),
                ('AU', '24', '24 Ayar', 0.999000),
                ('AG', '925', '925 Ayar', 0.925000),
                ('PT', '950', '950 Ayar', 0.950000)
            ) AS v("MadenKod", "Kod", "Ad", "Milyem") ON m."Kod" = v."MadenKod"
            WHERE m."FirmaId" = __FIRMA_ID__
              AND NOT EXISTS (
                SELECT 1 FROM "Ayar" a
                WHERE a."FirmaId" = m."FirmaId" AND a."MadenId" = m."Id" AND a."Kod" = v."Kod"
            );

            INSERT INTO "Tas" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
            SELECT __FIRMA_ID__, v."Kod", v."Ad", TRUE, NOW()
            FROM (VALUES
                ('PRL', 'Pırlanta'),
                ('YKT', 'Yakut'),
                ('ZMR', 'Zümrüt'),
                ('SFR', 'Safir')
            ) AS v("Kod", "Ad")
            WHERE NOT EXISTS (
                SELECT 1 FROM "Tas" t
                WHERE t."FirmaId" = __FIRMA_ID__ AND t."Kod" = v."Kod"
            );
            """),
        new(
            21,
            "021_UrunSertifika",
            """
            CREATE TABLE IF NOT EXISTS "UrunSertifika"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "SertifikaNo" VARCHAR(100) NOT NULL,
                "SertifikaTuru" VARCHAR(100) NOT NULL DEFAULT '',
                "SertifikaKurumu" VARCHAR(150) NOT NULL DEFAULT '',
                "SertifikaTarihi" DATE NULL,
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "DosyaId" UUID NULL,
                "BelgeAdi" VARCHAR(255) NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_UrunSertifika_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_UrunSertifika_FirmaId_SertifikaNo"
                ON "UrunSertifika" ("FirmaId", "SertifikaNo");
            CREATE INDEX IF NOT EXISTS "IX_UrunSertifika_UrunId"
                ON "UrunSertifika" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_UrunSertifika_FirmaId_AktifMi"
                ON "UrunSertifika" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_UrunSertifika_DosyaId"
                ON "UrunSertifika" ("DosyaId");
            """),
        new(
            30,
            "030_Tamir",
            """
            CREATE TABLE IF NOT EXISTS "Tamir"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "TamirNo" VARCHAR(20) NOT NULL,
                "CariId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "KabulTarihi" DATE NOT NULL,
                "TeslimAlmaAciklamasi" TEXT NOT NULL DEFAULT '',
                "YapilacakIslem" VARCHAR(500) NOT NULL DEFAULT '',
                "TahminiTeslimTarihi" DATE NULL,
                "Maliyet" NUMERIC(18, 2) NULL,
                "MusteriFiyati" NUMERIC(18, 2) NULL,
                "Durum" VARCHAR(30) NOT NULL DEFAULT 'Beklemede',
                "TeslimTarihi" DATE NULL,
                "TeslimAciklamasi" TEXT NOT NULL DEFAULT '',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Tamir_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Tamir_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_Tamir_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id"),
                CONSTRAINT "FK_Tamir_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Tamir_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Tamir_Maliyet" CHECK ("Maliyet" IS NULL OR "Maliyet" >= 0),
                CONSTRAINT "CK_Tamir_MusteriFiyati" CHECK ("MusteriFiyati" IS NULL OR "MusteriFiyati" >= 0)
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Tamir_FirmaId_TamirNo"
                ON "Tamir" ("FirmaId", "TamirNo");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_FirmaId_SubeId"
                ON "Tamir" ("FirmaId", "SubeId");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_FirmaId_Durum"
                ON "Tamir" ("FirmaId", "Durum");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_CariId"
                ON "Tamir" ("CariId");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_UrunId"
                ON "Tamir" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_KabulTarihi"
                ON "Tamir" ("KabulTarihi");
            CREATE INDEX IF NOT EXISTS "IX_Tamir_FirmaId_SubeId_KabulTarihi"
                ON "Tamir" ("FirmaId", "SubeId", "KabulTarihi");

            INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
            SELECT 'TAMIR', 'Tamir / Servis', 35, TRUE
            WHERE NOT EXISTS (
                SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'TAMIR'
            );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici')
              AND s."SayfaKodu" = 'TAMIR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'SatisPersoneli'
              AND s."SayfaKodu" = 'TAMIR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, FALSE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'Muhasebe'
              AND s."SayfaKodu" = 'TAMIR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );
            """),
        new(
            40,
            "040_Stok",
            """
            CREATE TABLE IF NOT EXISTS "Stok"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "Miktar" NUMERIC(18, 4) NOT NULL DEFAULT 0,
                "Gram" NUMERIC(18, 4) NULL,
                "HasGram" NUMERIC(18, 4) NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Stok_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Stok_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id"),
                CONSTRAINT "FK_Stok_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Stok_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Stok_Miktar" CHECK ("Miktar" >= 0),
                CONSTRAINT "CK_Stok_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
                CONSTRAINT "CK_Stok_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Stok_FirmaId_SubeId_UrunId"
                ON "Stok" ("FirmaId", "SubeId", "UrunId");
            CREATE INDEX IF NOT EXISTS "IX_Stok_FirmaId_SubeId"
                ON "Stok" ("FirmaId", "SubeId");
            CREATE INDEX IF NOT EXISTS "IX_Stok_UrunId"
                ON "Stok" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_Stok_FirmaId_AktifMi"
                ON "Stok" ("FirmaId", "AktifMi");
            """),
        new(
            41,
            "041_StokHareket",
            """
            CREATE TABLE IF NOT EXISTS "StokHareket"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "HareketTipi" VARCHAR(30) NOT NULL,
                "Miktar" NUMERIC(18, 4) NOT NULL,
                "Gram" NUMERIC(18, 4) NULL,
                "HasGram" NUMERIC(18, 4) NULL,
                "HareketTarihi" TIMESTAMP NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
                "KaynakId" INTEGER NULL,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_StokHareket_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_StokHareket_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id"),
                CONSTRAINT "FK_StokHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_StokHareket_Miktar" CHECK ("Miktar" > 0),
                CONSTRAINT "CK_StokHareket_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
                CONSTRAINT "CK_StokHareket_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
            );

            CREATE INDEX IF NOT EXISTS "IX_StokHareket_FirmaId_SubeId_HareketTarihi"
                ON "StokHareket" ("FirmaId", "SubeId", "HareketTarihi");
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_UrunId"
                ON "StokHareket" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_HareketTipi"
                ON "StokHareket" ("HareketTipi");
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_Kaynak"
                ON "StokHareket" ("KaynakTipi", "KaynakId");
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
