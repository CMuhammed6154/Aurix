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

    /// <summary>API runtime migration'lar (001-003, 010+).</summary>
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

            -- Temel tan�mlar (migration runner __FIRMA_ID__ yerine ger�ek firma kimli�ini yazar)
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
                ('AU', 'Alt�n'),
                ('AG', 'G�m��'),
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
                ('PRL', 'P�rlanta'),
                ('YKT', 'Yakut'),
                ('ZMR', 'Z�mr�t'),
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
                "AyarId" INTEGER NULL,
                "OncekiStok" NUMERIC(18, 4) NULL,
                "SonrakiStok" NUMERIC(18, 4) NULL,
                "IlgiliHareketId" INTEGER NULL,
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
                CONSTRAINT "FK_StokHareket_Ayar" FOREIGN KEY ("AyarId")
                    REFERENCES "Ayar" ("Id"),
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
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_IlgiliHareketId"
                ON "StokHareket" ("IlgiliHareketId");
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_AyarId"
                ON "StokHareket" ("AyarId");
            """),
        new(
            42,
            "042_StokHareketGenisletme",
            """
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "AyarId" INTEGER NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "OncekiStok" NUMERIC(18, 4) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "SonrakiStok" NUMERIC(18, 4) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "IlgiliHareketId" INTEGER NULL;

            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_StokHareket_Ayar'
                ) THEN
                    ALTER TABLE "StokHareket"
                        ADD CONSTRAINT "FK_StokHareket_Ayar"
                        FOREIGN KEY ("AyarId") REFERENCES "Ayar" ("Id");
                END IF;
            END $$;

            CREATE INDEX IF NOT EXISTS "IX_StokHareket_IlgiliHareketId"
                ON "StokHareket" ("IlgiliHareketId");
            CREATE INDEX IF NOT EXISTS "IX_StokHareket_AyarId"
                ON "StokHareket" ("AyarId");
            """),
        new(
            50,
            "050_Kasa",
            """
            CREATE TABLE IF NOT EXISTS "Kasa"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "KasaAdi" VARCHAR(150) NOT NULL,
                "KasaKodu" VARCHAR(30) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "Bakiye" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Kasa_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Kasa_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Kasa_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Kasa_Bakiye" CHECK ("Bakiye" >= 0),
                CONSTRAINT "CK_Kasa_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Kasa_FirmaId_SubeId_KasaKodu"
                ON "Kasa" ("FirmaId", "SubeId", "KasaKodu");
            CREATE INDEX IF NOT EXISTS "IX_Kasa_FirmaId_SubeId"
                ON "Kasa" ("FirmaId", "SubeId");
            CREATE INDEX IF NOT EXISTS "IX_Kasa_FirmaId_AktifMi"
                ON "Kasa" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_Kasa_ParaBirimi"
                ON "Kasa" ("ParaBirimi");

            CREATE TABLE IF NOT EXISTS "KasaHareket"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "KasaId" INTEGER NOT NULL,
                "HareketTipi" VARCHAR(30) NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "OncekiBakiye" NUMERIC(18, 2) NOT NULL,
                "SonrakiBakiye" NUMERIC(18, 2) NOT NULL,
                "CariId" INTEGER NULL,
                "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
                "KaynakId" INTEGER NULL,
                "IlgiliHareketId" INTEGER NULL,
                "HareketTarihi" TIMESTAMP NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_KasaHareket_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_KasaHareket_Kasa" FOREIGN KEY ("KasaId")
                    REFERENCES "Kasa" ("Id"),
                CONSTRAINT "FK_KasaHareket_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_KasaHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_KasaHareket_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_KasaHareket_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_KasaHareket_Bakiye" CHECK ("OncekiBakiye" >= 0 AND "SonrakiBakiye" >= 0),
                CONSTRAINT "CK_KasaHareket_HareketTipi" CHECK ("HareketTipi" IN (
                    'Tahsilat', 'Odeme', 'KasaGirisi', 'KasaCikisi',
                    'TransferCikisi', 'TransferGirisi',
                    'IadeTahsilat', 'IadeOdeme', 'AcilisBakiyesi', 'Duzeltme'
                ))
            );

            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_FirmaId_SubeId_HareketTarihi"
                ON "KasaHareket" ("FirmaId", "SubeId", "HareketTarihi");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_KasaId"
                ON "KasaHareket" ("KasaId");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_HareketTipi"
                ON "KasaHareket" ("HareketTipi");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_CariId"
                ON "KasaHareket" ("CariId");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_Kaynak"
                ON "KasaHareket" ("KaynakTipi", "KaynakId");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_IlgiliHareketId"
                ON "KasaHareket" ("IlgiliHareketId");
            CREATE INDEX IF NOT EXISTS "IX_KasaHareket_ParaBirimi"
                ON "KasaHareket" ("ParaBirimi");
            """),
        new(
            60,
            "060_Satis",
            """
            CREATE TABLE IF NOT EXISTS "Satis"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "SatisNo" VARCHAR(20) NOT NULL,
                "CariId" INTEGER NULL,
                "SatisTarihi" TIMESTAMP NOT NULL,
                "AraToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "GenelToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Taslak',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Satis_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Satis_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_Satis_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Satis_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Satis_AraToplam" CHECK ("AraToplam" >= 0),
                CONSTRAINT "CK_Satis_IndirimTutari" CHECK ("IndirimTutari" >= 0),
                CONSTRAINT "CK_Satis_GenelToplam" CHECK ("GenelToplam" >= 0),
                CONSTRAINT "CK_Satis_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_Satis_Durum" CHECK ("Durum" IN ('Taslak', 'Tamamlandi', 'Iptal'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Satis_FirmaId_SatisNo"
                ON "Satis" ("FirmaId", "SatisNo");
            CREATE INDEX IF NOT EXISTS "IX_Satis_FirmaId_SubeId_SatisTarihi"
                ON "Satis" ("FirmaId", "SubeId", "SatisTarihi");
            CREATE INDEX IF NOT EXISTS "IX_Satis_CariId"
                ON "Satis" ("CariId");
            CREATE INDEX IF NOT EXISTS "IX_Satis_Durum"
                ON "Satis" ("Durum");

            CREATE TABLE IF NOT EXISTS "SatisKalem"
            (
                "Id" SERIAL PRIMARY KEY,
                "SatisId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "Miktar" NUMERIC(18, 4) NOT NULL,
                "Gram" NUMERIC(18, 4) NULL,
                "HasGram" NUMERIC(18, 4) NULL,
                "BirimFiyat" NUMERIC(18, 2) NOT NULL,
                "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "KdvOrani" NUMERIC(5, 2) NULL,
                "SatirToplami" NUMERIC(18, 2) NOT NULL,
                "SiraNo" INTEGER NOT NULL DEFAULT 1,
                CONSTRAINT "FK_SatisKalem_Satis" FOREIGN KEY ("SatisId")
                    REFERENCES "Satis" ("Id"),
                CONSTRAINT "FK_SatisKalem_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id"),
                CONSTRAINT "CK_SatisKalem_Miktar" CHECK ("Miktar" > 0),
                CONSTRAINT "CK_SatisKalem_BirimFiyat" CHECK ("BirimFiyat" >= 0),
                CONSTRAINT "CK_SatisKalem_IndirimTutari" CHECK ("IndirimTutari" >= 0),
                CONSTRAINT "CK_SatisKalem_SatirToplami" CHECK ("SatirToplami" >= 0),
                CONSTRAINT "CK_SatisKalem_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
                CONSTRAINT "CK_SatisKalem_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
            );

            CREATE INDEX IF NOT EXISTS "IX_SatisKalem_SatisId"
                ON "SatisKalem" ("SatisId");
            CREATE INDEX IF NOT EXISTS "IX_SatisKalem_UrunId"
                ON "SatisKalem" ("UrunId");

            CREATE TABLE IF NOT EXISTS "SatisOdeme"
            (
                "Id" SERIAL PRIMARY KEY,
                "SatisId" INTEGER NOT NULL,
                "OdemeTipi" VARCHAR(30) NOT NULL DEFAULT 'Nakit',
                "KasaId" INTEGER NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                CONSTRAINT "FK_SatisOdeme_Satis" FOREIGN KEY ("SatisId")
                    REFERENCES "Satis" ("Id"),
                CONSTRAINT "FK_SatisOdeme_Kasa" FOREIGN KEY ("KasaId")
                    REFERENCES "Kasa" ("Id"),
                CONSTRAINT "CK_SatisOdeme_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_SatisOdeme_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_SatisOdeme_OdemeTipi" CHECK ("OdemeTipi" IN ('Nakit'))
            );

            CREATE INDEX IF NOT EXISTS "IX_SatisOdeme_SatisId"
                ON "SatisOdeme" ("SatisId");
            CREATE INDEX IF NOT EXISTS "IX_SatisOdeme_KasaId"
                ON "SatisOdeme" ("KasaId");

            """),
        new(
            70,
            "070_Alis",
            """
            CREATE TABLE IF NOT EXISTS "Alis"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "AlisNo" VARCHAR(20) NOT NULL,
                "CariId" INTEGER NULL,
                "AlisTarihi" TIMESTAMP NOT NULL,
                "AraToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "GenelToplam" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Taslak',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Alis_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Alis_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_Alis_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Alis_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Alis_AraToplam" CHECK ("AraToplam" >= 0),
                CONSTRAINT "CK_Alis_IndirimTutari" CHECK ("IndirimTutari" >= 0),
                CONSTRAINT "CK_Alis_GenelToplam" CHECK ("GenelToplam" >= 0),
                CONSTRAINT "CK_Alis_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_Alis_Durum" CHECK ("Durum" IN ('Taslak', 'Tamamlandi', 'Iptal'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Alis_FirmaId_AlisNo"
                ON "Alis" ("FirmaId", "AlisNo");
            CREATE INDEX IF NOT EXISTS "IX_Alis_FirmaId_SubeId_AlisTarihi"
                ON "Alis" ("FirmaId", "SubeId", "AlisTarihi");
            CREATE INDEX IF NOT EXISTS "IX_Alis_CariId"
                ON "Alis" ("CariId");
            CREATE INDEX IF NOT EXISTS "IX_Alis_Durum"
                ON "Alis" ("Durum");

            CREATE TABLE IF NOT EXISTS "AlisKalem"
            (
                "Id" SERIAL PRIMARY KEY,
                "AlisId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "Miktar" NUMERIC(18, 4) NOT NULL,
                "Gram" NUMERIC(18, 4) NULL,
                "HasGram" NUMERIC(18, 4) NULL,
                "BirimFiyat" NUMERIC(18, 2) NOT NULL,
                "IndirimTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "KdvOrani" NUMERIC(5, 2) NULL,
                "SatirToplami" NUMERIC(18, 2) NOT NULL,
                "SiraNo" INTEGER NOT NULL DEFAULT 1,
                CONSTRAINT "FK_AlisKalem_Alis" FOREIGN KEY ("AlisId")
                    REFERENCES "Alis" ("Id"),
                CONSTRAINT "FK_AlisKalem_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id"),
                CONSTRAINT "CK_AlisKalem_Miktar" CHECK ("Miktar" > 0),
                CONSTRAINT "CK_AlisKalem_BirimFiyat" CHECK ("BirimFiyat" >= 0),
                CONSTRAINT "CK_AlisKalem_IndirimTutari" CHECK ("IndirimTutari" >= 0),
                CONSTRAINT "CK_AlisKalem_SatirToplami" CHECK ("SatirToplami" >= 0),
                CONSTRAINT "CK_AlisKalem_Gram" CHECK ("Gram" IS NULL OR "Gram" >= 0),
                CONSTRAINT "CK_AlisKalem_HasGram" CHECK ("HasGram" IS NULL OR "HasGram" >= 0)
            );

            CREATE INDEX IF NOT EXISTS "IX_AlisKalem_AlisId"
                ON "AlisKalem" ("AlisId");
            CREATE INDEX IF NOT EXISTS "IX_AlisKalem_UrunId"
                ON "AlisKalem" ("UrunId");

            CREATE TABLE IF NOT EXISTS "AlisOdeme"
            (
                "Id" SERIAL PRIMARY KEY,
                "AlisId" INTEGER NOT NULL,
                "OdemeTipi" VARCHAR(30) NOT NULL DEFAULT 'Nakit',
                "KasaId" INTEGER NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                CONSTRAINT "FK_AlisOdeme_Alis" FOREIGN KEY ("AlisId")
                    REFERENCES "Alis" ("Id"),
                CONSTRAINT "FK_AlisOdeme_Kasa" FOREIGN KEY ("KasaId")
                    REFERENCES "Kasa" ("Id"),
                CONSTRAINT "CK_AlisOdeme_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_AlisOdeme_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_AlisOdeme_OdemeTipi" CHECK ("OdemeTipi" IN ('Nakit'))
            );

            CREATE INDEX IF NOT EXISTS "IX_AlisOdeme_AlisId"
                ON "AlisOdeme" ("AlisId");
            CREATE INDEX IF NOT EXISTS "IX_AlisOdeme_KasaId"
                ON "AlisOdeme" ("KasaId");

            INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
            SELECT 'ALIS', 'Alış', 45, TRUE
            WHERE NOT EXISTS (
                SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'ALIS'
            );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici', 'DepoPersoneli')
              AND s."SayfaKodu" = 'ALIS'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, FALSE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'Muhasebe'
              AND s."SayfaKodu" = 'ALIS'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            """),
        new(
            80,
            "080_Kur",
            """
            CREATE TABLE IF NOT EXISTS "Kur"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "KurTuru" VARCHAR(20) NOT NULL,
                "Kod" VARCHAR(20) NOT NULL,
                "Ad" VARCHAR(100) NOT NULL,
                "Alis" NUMERIC(18, 6) NOT NULL,
                "Satis" NUMERIC(18, 6) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "Tarih" DATE NOT NULL,
                "Kaynak" VARCHAR(20) NOT NULL DEFAULT 'Manuel',
                "AyarId" INTEGER NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Kur_Ayar" FOREIGN KEY ("AyarId")
                    REFERENCES "Ayar" ("Id"),
                CONSTRAINT "FK_Kur_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_Kur_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_Kur_KurTuru" CHECK ("KurTuru" IN ('Altin', 'Doviz')),
                CONSTRAINT "CK_Kur_Kaynak" CHECK ("Kaynak" IN ('Manuel', 'Api', 'Sistem')),
                CONSTRAINT "CK_Kur_Alis" CHECK ("Alis" >= 0),
                CONSTRAINT "CK_Kur_Satis" CHECK ("Satis" >= 0),
                CONSTRAINT "CK_Kur_ParaBirimi" CHECK (char_length("ParaBirimi") = 3)
            );

            CREATE INDEX IF NOT EXISTS "IX_Kur_FirmaId_KurTuru_Kod_Tarih"
                ON "Kur" ("FirmaId", "KurTuru", "Kod", "Tarih" DESC, "Id" DESC);
            CREATE INDEX IF NOT EXISTS "IX_Kur_FirmaId_Tarih"
                ON "Kur" ("FirmaId", "Tarih");
            CREATE INDEX IF NOT EXISTS "IX_Kur_FirmaId_Kod"
                ON "Kur" ("FirmaId", "Kod");
            CREATE INDEX IF NOT EXISTS "IX_Kur_AyarId"
                ON "Kur" ("AyarId");

            INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
            SELECT 'KUR', 'Altın / Döviz Kurları', 58, TRUE
            WHERE NOT EXISTS (
                SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'KUR'
            );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici')
              AND s."SayfaKodu" = 'KUR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'Muhasebe'
              AND s."SayfaKodu" = 'KUR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, FALSE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'SatisPersoneli'
              AND s."SayfaKodu" = 'KUR'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            """),
        new(
            81,
            "081_KurUnique",
            """
            -- Aynı gün / firma / tür / kod için tek Kur satırı (geçmiş: farklı Tarih korunur).
            -- Duplicate varsa bu index oluşturulamaz; önce temizlik SQL'i uygulanmalı.
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_Kur_Firma_Tur_Kod_Tarih"
                ON "Kur" ("FirmaId", "KurTuru", "Kod", "Tarih");

            """),
        new(
            82,
            "082_KullaniciYetkiSurumu",
            """
            -- JWT stale yetki/şube engeli: access token claim YetkiSurumu ile DB karşılaştırılır.
            ALTER TABLE "Kullanici"
                ADD COLUMN IF NOT EXISTS "YetkiSurumu" INTEGER NOT NULL DEFAULT 1;

            """),
        new(
            83,
            "083_CariGrubu",
            """
            -- Cari grubu tanım tablosu + Cari.CariGrubuId (eski VARCHAR CariGrubu korunur; DROP ayrı SQL).
            CREATE TABLE IF NOT EXISTS "CariGrubu"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(50) NOT NULL DEFAULT '',
                "Ad" VARCHAR(100) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE INDEX IF NOT EXISTS "IX_CariGrubu_FirmaId"
                ON "CariGrubu" ("FirmaId");

            CREATE INDEX IF NOT EXISTS "IX_CariGrubu_FirmaId_AktifMi"
                ON "CariGrubu" ("FirmaId", "AktifMi");

            CREATE UNIQUE INDEX IF NOT EXISTS "UX_CariGrubu_FirmaId_Kod"
                ON "CariGrubu" ("FirmaId", LOWER(TRIM("Kod")))
                WHERE TRIM("Kod") <> '';

            ALTER TABLE "Cari"
                ADD COLUMN IF NOT EXISTS "CariGrubuId" INTEGER NULL;

            -- Mevcut serbest metin → tanım (tam eşleşme TRIM; otomatik birleştirme yok).
            INSERT INTO "CariGrubu" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
            SELECT DISTINCT ON (c."FirmaId", TRIM(c."CariGrubu"))
                c."FirmaId",
                '',
                TRIM(c."CariGrubu"),
                TRUE,
                NOW()
            FROM "Cari" c
            WHERE TRIM(COALESCE(c."CariGrubu", '')) <> ''
              AND NOT EXISTS (
                    SELECT 1 FROM "CariGrubu" g
                    WHERE g."FirmaId" = c."FirmaId"
                      AND TRIM(g."Ad") = TRIM(c."CariGrubu")
                )
            ORDER BY c."FirmaId", TRIM(c."CariGrubu");

            UPDATE "Cari" c
            SET "CariGrubuId" = g."Id"
            FROM "CariGrubu" g
            WHERE c."CariGrubuId" IS NULL
              AND g."FirmaId" = c."FirmaId"
              AND TRIM(COALESCE(c."CariGrubu", '')) <> ''
              AND TRIM(g."Ad") = TRIM(c."CariGrubu");

            DO $cari_grup_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_Cari_CariGrubu'
                ) THEN
                    ALTER TABLE "Cari"
                        ADD CONSTRAINT "FK_Cari_CariGrubu"
                        FOREIGN KEY ("CariGrubuId")
                        REFERENCES "CariGrubu" ("Id")
                        ON DELETE SET NULL;
                END IF;
            END
            $cari_grup_fk$;

            CREATE INDEX IF NOT EXISTS "IX_Cari_CariGrubuId"
                ON "Cari" ("CariGrubuId");

            """),
        new(
            84,
            "084_MarkaUrunGrubuUnique",
            """
            -- Marka / UrunGrubu: FirmaId + Kod (dolu) UNIQUE. Boş Kod serbest (çoklu).
            -- Duplicate varsa index oluşturulamaz; önce sql/084 analiz/temizlik.
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_Marka_FirmaId_Kod"
                ON "Marka" ("FirmaId", LOWER(TRIM("Kod")))
                WHERE TRIM("Kod") <> '';

            CREATE UNIQUE INDEX IF NOT EXISTS "UX_UrunGrubu_FirmaId_Kod"
                ON "UrunGrubu" ("FirmaId", LOWER(TRIM("Kod")))
                WHERE TRIM("Kod") <> '';

            """),
        new(
            90,
            "090_KullaniciTercihi",
            """
            CREATE TABLE IF NOT EXISTS "KullaniciTercihi"
            (
                "Id" SERIAL PRIMARY KEY,
                "KullaniciId" INTEGER NOT NULL,
                "Tema" VARCHAR(30) NOT NULL DEFAULT 'KlasikAltin',
                "Yogunluk" VARCHAR(20) NOT NULL DEFAULT 'Normal',
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_KullaniciTercihi_Kullanici" FOREIGN KEY ("KullaniciId")
                    REFERENCES "Kullanici" ("Id") ON DELETE CASCADE,
                CONSTRAINT "CK_KullaniciTercihi_Tema" CHECK ("Tema" IN ('KlasikAltin', 'SadeLacivert', 'YuksekKontrast')),
                CONSTRAINT "CK_KullaniciTercihi_Yogunluk" CHECK ("Yogunluk" IN ('Normal', 'Kompakt'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_KullaniciTercihi_KullaniciId"
                ON "KullaniciTercihi" ("KullaniciId");
            """),
        new(
            91,
            "091_SatisAlisKalemIscilik",
            """
            ALTER TABLE "SatisKalem"
                ADD COLUMN IF NOT EXISTS "IscilikTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "AlisKalem"
                ADD COLUMN IF NOT EXISTS "IscilikTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            """),
        new(
            92,
            "092_SatisAlisOdemeKurDonusumu",
            """
            ALTER TABLE "SatisOdeme"
                ADD COLUMN IF NOT EXISTS "KasaParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY';
            ALTER TABLE "SatisOdeme"
                ADD COLUMN IF NOT EXISTS "KasaTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "SatisOdeme"
                ADD COLUMN IF NOT EXISTS "KurDegeri" NUMERIC(18, 6) NULL;
            UPDATE "SatisOdeme" SET "KasaParaBirimi" = "ParaBirimi", "KasaTutari" = "Tutar"
                WHERE "KasaTutari" = 0;

            ALTER TABLE "AlisOdeme"
                ADD COLUMN IF NOT EXISTS "KasaParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY';
            ALTER TABLE "AlisOdeme"
                ADD COLUMN IF NOT EXISTS "KasaTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "AlisOdeme"
                ADD COLUMN IF NOT EXISTS "KurDegeri" NUMERIC(18, 6) NULL;
            UPDATE "AlisOdeme" SET "KasaParaBirimi" = "ParaBirimi", "KasaTutari" = "Tutar"
                WHERE "KasaTutari" = 0;
            """),
        new(
            93,
            "093_MadenTasAdDuzeltme",
            """
            -- 020_Urun migrasyonunun seed verisinde bir encoding hatası nedeniyle "Ad" alanlarına
            -- Türkçe karakterler bozuk yazılmıştı (ör. "Altın" yerine "Alt?n"). Bu, yalnızca o
            -- satırların görünen metnini düzeltir; şema veya ilişkiler değişmez, veri kaybı yoktur.
            UPDATE "Maden" SET "Ad" = 'Altın'
                WHERE "FirmaId" = __FIRMA_ID__ AND "Kod" = 'AU' AND "Ad" <> 'Altın';
            UPDATE "Maden" SET "Ad" = 'Gümüş'
                WHERE "FirmaId" = __FIRMA_ID__ AND "Kod" = 'AG' AND "Ad" <> 'Gümüş';
            UPDATE "Tas" SET "Ad" = 'Pırlanta'
                WHERE "FirmaId" = __FIRMA_ID__ AND "Kod" = 'PRL' AND "Ad" <> 'Pırlanta';
            UPDATE "Tas" SET "Ad" = 'Zümrüt'
                WHERE "FirmaId" = __FIRMA_ID__ AND "Kod" = 'ZMR' AND "Ad" <> 'Zümrüt';
            """),
        new(
            94,
            "094_SatisAlisOdemeTipiGenislet",
            """
            -- 060_Satis/070_Alis'te OdemeTipi yalnızca 'Nakit' ile sınırlıydı (CK_*_OdemeTipi).
            -- Havale/EFT, Kredi Kartı ve Diğer ödeme yöntemlerini desteklemek için kısıt genişletilir.
            -- Mevcut 'Nakit' satırları etkilenmez; veri kaybı veya dönüşüm yoktur.
            ALTER TABLE "SatisOdeme" DROP CONSTRAINT IF EXISTS "CK_SatisOdeme_OdemeTipi";
            ALTER TABLE "SatisOdeme" ADD CONSTRAINT "CK_SatisOdeme_OdemeTipi"
                CHECK ("OdemeTipi" IN ('Nakit', 'HavaleEft', 'KrediKarti', 'Diger'));

            ALTER TABLE "AlisOdeme" DROP CONSTRAINT IF EXISTS "CK_AlisOdeme_OdemeTipi";
            ALTER TABLE "AlisOdeme" ADD CONSTRAINT "CK_AlisOdeme_OdemeTipi"
                CHECK ("OdemeTipi" IN ('Nakit', 'HavaleEft', 'KrediKarti', 'Diger'));
            """),
        new(
            95,
            "095_BankaHesap",
            """
            CREATE TABLE IF NOT EXISTS "BankaHesap"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "BankaAdi" VARCHAR(150) NOT NULL,
                "BankaSubeAdi" VARCHAR(100) NOT NULL DEFAULT '',
                "BankaSubeKodu" VARCHAR(20) NOT NULL DEFAULT '',
                "HesapAdi" VARCHAR(150) NOT NULL,
                "Iban" VARCHAR(34) NOT NULL,
                "HesapNo" VARCHAR(40) NOT NULL DEFAULT '',
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "Bakiye" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncelleyenKullaniciId" INTEGER NULL,
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_BankaHesap_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_BankaHesap_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_BankaHesap_GuncelleyenKullanici" FOREIGN KEY ("GuncelleyenKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_BankaHesap_Bakiye" CHECK ("Bakiye" >= 0),
                CONSTRAINT "CK_BankaHesap_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_Iban"
                ON "BankaHesap" ("FirmaId", "Iban");
            CREATE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_SubeId"
                ON "BankaHesap" ("FirmaId", "SubeId");
            CREATE INDEX IF NOT EXISTS "IX_BankaHesap_FirmaId_AktifMi"
                ON "BankaHesap" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_BankaHesap_ParaBirimi"
                ON "BankaHesap" ("ParaBirimi");

            CREATE TABLE IF NOT EXISTS "BankaHareket"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "BankaHesapId" INTEGER NOT NULL,
                "HareketTipi" VARCHAR(30) NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "OncekiBakiye" NUMERIC(18, 2) NOT NULL,
                "SonrakiBakiye" NUMERIC(18, 2) NOT NULL,
                "CariId" INTEGER NULL,
                "KaynakTipi" VARCHAR(50) NOT NULL DEFAULT '',
                "KaynakId" INTEGER NULL,
                "IlgiliHareketId" INTEGER NULL,
                "HareketTarihi" TIMESTAMP NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_BankaHareket_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_BankaHareket_BankaHesap" FOREIGN KEY ("BankaHesapId")
                    REFERENCES "BankaHesap" ("Id"),
                CONSTRAINT "FK_BankaHareket_Cari" FOREIGN KEY ("CariId")
                    REFERENCES "Cari" ("Id"),
                CONSTRAINT "FK_BankaHareket_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_BankaHareket_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_BankaHareket_ParaBirimi" CHECK ("ParaBirimi" IN ('TRY', 'USD', 'EUR')),
                CONSTRAINT "CK_BankaHareket_Bakiye" CHECK ("OncekiBakiye" >= 0 AND "SonrakiBakiye" >= 0),
                CONSTRAINT "CK_BankaHareket_HareketTipi" CHECK ("HareketTipi" IN (
                    'GelenHavale', 'GidenHavale', 'Tahsilat', 'Odeme',
                    'TransferCikisi', 'TransferGirisi', 'AcilisBakiyesi', 'Duzeltme'
                ))
            );

            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_FirmaId_SubeId_HareketTarihi"
                ON "BankaHareket" ("FirmaId", "SubeId", "HareketTarihi");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_BankaHesapId"
                ON "BankaHareket" ("BankaHesapId");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_HareketTipi"
                ON "BankaHareket" ("HareketTipi");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_CariId"
                ON "BankaHareket" ("CariId");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_Kaynak"
                ON "BankaHareket" ("KaynakTipi", "KaynakId");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_IlgiliHareketId"
                ON "BankaHareket" ("IlgiliHareketId");
            CREATE INDEX IF NOT EXISTS "IX_BankaHareket_ParaBirimi"
                ON "BankaHareket" ("ParaBirimi");

            INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
            SELECT 'BANKA', 'Banka Hesapları', 56, TRUE
            WHERE NOT EXISTS (
                SELECT 1 FROM "Sayfa" WHERE "SayfaKodu" = 'BANKA'
            );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" IN ('Admin', 'FirmaYonetici')
              AND s."SayfaKodu" = 'BANKA'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );

            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = 'Muhasebe'
              AND s."SayfaKodu" = 'BANKA'
              AND NOT EXISTS (
                SELECT 1 FROM "RolSayfaYetki" rsy
                WHERE rsy."RolId" = r."Id" AND rsy."SayfaId" = s."Id"
              );
            """),
        new(
            96,
            "096_StokMaliyet",
            """
            ALTER TABLE "Stok" ADD COLUMN IF NOT EXISTS "BirimMaliyet" NUMERIC(18, 2) NOT NULL DEFAULT 0;

            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "BirimMaliyet" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "ToplamMaliyet" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "HasMaliyeti" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "IscilikMaliyeti" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18, 2) NULL;
            ALTER TABLE "StokHareket" ADD COLUMN IF NOT EXISTS "KurDegeri" NUMERIC(18, 6) NULL;

            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18, 2) NOT NULL DEFAULT 0;

            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "Maliyet" NUMERIC(18, 2) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "BrutKar" NUMERIC(18, 2) NULL;
            """),
        new(
            97,
            "097_MuhasebeEntegrasyonu",
            """
            CREATE TABLE IF NOT EXISTS "MuhasebeEntegrasyonAyari"
            (
                "Id" SERIAL PRIMARY KEY,
                "Saglayici" VARCHAR(20) NOT NULL DEFAULT 'Yok',
                "AktifMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "OtomatikGonderimMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "ApiUrl" VARCHAR(500) NOT NULL DEFAULT '',
                "ApiAnahtari" TEXT NOT NULL DEFAULT '',
                "KullaniciAdi" VARCHAR(150) NOT NULL DEFAULT '',
                "Sifre" TEXT NOT NULL DEFAULT '',
                "FirmaKodu" VARCHAR(100) NOT NULL DEFAULT '',
                "EkBilgi" VARCHAR(200) NOT NULL DEFAULT '',
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "CK_MuhasebeEntegrasyonAyari_Saglayici"
                    CHECK ("Saglayici" IN ('Yok', 'Logo', 'Mikro', 'Parasut'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_MuhasebeEntegrasyonAyari_TekKayit"
                ON "MuhasebeEntegrasyonAyari" ((1));

            CREATE TABLE IF NOT EXISTS "MuhasebeGonderimKaydi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "HareketTipi" VARCHAR(10) NOT NULL,
                "HareketId" INTEGER NOT NULL,
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Beklemede',
                "DenemeSayisi" INTEGER NOT NULL DEFAULT 0,
                "HataMesaji" TEXT NOT NULL DEFAULT '',
                "DisKayitId" VARCHAR(100) NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "SonDenemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "CK_MuhasebeGonderimKaydi_HareketTipi" CHECK ("HareketTipi" IN ('Satis', 'Alis')),
                CONSTRAINT "CK_MuhasebeGonderimKaydi_Durum"
                    CHECK ("Durum" IN ('Beklemede', 'Gonderildi', 'Hata', 'Desteklenmiyor'))
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_MuhasebeGonderimKaydi_Hareket"
                ON "MuhasebeGonderimKaydi" ("HareketTipi", "HareketId");
            CREATE INDEX IF NOT EXISTS "IX_MuhasebeGonderimKaydi_FirmaId_Durum"
                ON "MuhasebeGonderimKaydi" ("FirmaId", "Durum");

            DROP INDEX IF EXISTS "IX_Urun_MuhasebeKodu";
            DROP INDEX IF EXISTS "IX_Urun_DisSistemId";
            DROP INDEX IF EXISTS "IX_Urun_EntegrasyonDurumu";
            ALTER TABLE "Urun" DROP COLUMN IF EXISTS "MuhasebeKodu";
            ALTER TABLE "Urun" DROP COLUMN IF EXISTS "DisSistemId";
            ALTER TABLE "Urun" DROP COLUMN IF EXISTS "EntegrasyonDurumu";

            DROP INDEX IF EXISTS "IX_Cari_MuhasebeKodu";
            DROP INDEX IF EXISTS "IX_Cari_DisSistemId";
            DROP INDEX IF EXISTS "IX_Cari_EntegrasyonDurumu";
            ALTER TABLE "Cari" DROP COLUMN IF EXISTS "MuhasebeKodu";
            ALTER TABLE "Cari" DROP COLUMN IF EXISTS "DisSistemId";
            ALTER TABLE "Cari" DROP COLUMN IF EXISTS "EntegrasyonDurumu";
            """),
        new(
            98,
            "098_UrunMaliyetFiyatlandirma",
            """
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18, 2) NOT NULL DEFAULT 0;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "SatisFiyatiTipi" VARCHAR(20) NOT NULL DEFAULT 'Sabit';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "SatisFiyatiDegeri" NUMERIC(18, 4) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "GuncelSatisFiyati" NUMERIC(18, 2) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "GuncelMaliyet" NUMERIC(18, 2) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "FiyatGuncellemeTarihi" TIMESTAMP NULL;

            DO $urun_fiyat_tipi_ck$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'CK_Urun_SatisFiyatiTipi'
                ) THEN
                    ALTER TABLE "Urun"
                        ADD CONSTRAINT "CK_Urun_SatisFiyatiTipi"
                        CHECK ("SatisFiyatiTipi" IN ('Otomatik', 'Sabit', 'MaliyetYuzdeKar', 'MaliyetSabitKar'));
                END IF;
            END
            $urun_fiyat_tipi_ck$;

            CREATE TABLE IF NOT EXISTS "UrunFiyatGecmisi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "SatisFiyatiTipi" VARCHAR(20) NOT NULL,
                "EskiMaliyet" NUMERIC(18, 2) NULL,
                "YeniMaliyet" NUMERIC(18, 2) NULL,
                "EskiSatisFiyati" NUMERIC(18, 2) NULL,
                "YeniSatisFiyati" NUMERIC(18, 2) NULL,
                "Kaynak" VARCHAR(20) NOT NULL DEFAULT 'Manuel',
                "OlusturanKullaniciId" INTEGER NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_UrunFiyatGecmisi_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_UrunFiyatGecmisi_OlusturanKullanici" FOREIGN KEY ("OlusturanKullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_UrunFiyatGecmisi_Kaynak"
                    CHECK ("Kaynak" IN ('Manuel', 'Otomatik', 'TopluGuncelleme'))
            );

            CREATE INDEX IF NOT EXISTS "IX_UrunFiyatGecmisi_FirmaId_UrunId_OlusturmaTarihi"
                ON "UrunFiyatGecmisi" ("FirmaId", "UrunId", "OlusturmaTarihi" DESC);
            """),
        new(
            99,
            "099_UrunAgirlikBilesenleriVeFire",
            """
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "BrutGram" NUMERIC(18, 4) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "TasGram" NUMERIC(18, 4) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "DigerBilesenGram" NUMERIC(18, 4) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "FireHesapTipi" VARCHAR(20) NOT NULL DEFAULT 'Yok';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "FireDegeri" NUMERIC(18, 4) NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "FireAsamasi" VARCHAR(20) NOT NULL DEFAULT 'Yok';

            DO $urun_fire_tipi_ck$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'CK_Urun_FireHesapTipi'
                ) THEN
                    ALTER TABLE "Urun"
                        ADD CONSTRAINT "CK_Urun_FireHesapTipi"
                        CHECK ("FireHesapTipi" IN ('Yok', 'Yuzde', 'GramBazli', 'Islem'));
                END IF;
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'CK_Urun_FireAsamasi'
                ) THEN
                    ALTER TABLE "Urun"
                        ADD CONSTRAINT "CK_Urun_FireAsamasi"
                        CHECK ("FireAsamasi" IN ('Yok', 'Alis', 'Uretim', 'Stok', 'Maliyet', 'Satis'));
                END IF;
            END
            $urun_fire_tipi_ck$;
            """),
        new(
            100,
            "100_AyarAciklamaVarsayilanVeStandartlar",
            """
            ALTER TABLE "Ayar" ADD COLUMN IF NOT EXISTS "Aciklama" TEXT NOT NULL DEFAULT '';
            ALTER TABLE "Ayar" ADD COLUMN IF NOT EXISTS "VarsayilanMi" BOOLEAN NOT NULL DEFAULT FALSE;

            INSERT INTO "Ayar" ("FirmaId", "MadenId", "Kod", "Ad", "Milyem", "AktifMi", "OlusturmaTarihi")
            SELECT m."FirmaId", m."Id", v."Kod", v."Ad", v."Milyem", TRUE, NOW()
            FROM "Maden" m
            INNER JOIN (VALUES
                ('AU', '8', '8 Ayar', 0.333000),
                ('AU', '9', '9 Ayar', 0.375000),
                ('AU', '10', '10 Ayar', 0.417000),
                ('AU', '21', '21 Ayar', 0.875000)
            ) AS v("MadenKod", "Kod", "Ad", "Milyem") ON m."Kod" = v."MadenKod"
            WHERE NOT EXISTS (
                SELECT 1 FROM "Ayar" a
                WHERE a."FirmaId" = m."FirmaId" AND a."MadenId" = m."Id" AND a."Kod" = v."Kod"
            );
            """),
        new(
            101,
            "101_SatisAlisKalemHesaplamaAnlikGoruntusu",
            """
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "AyarId" INT NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "Milyem" NUMERIC(18,6) NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "BrutGram" NUMERIC(18,4) NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "TasGram" NUMERIC(18,4) NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "FireMiktari" NUMERIC(18,4) NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "AltinKuru" NUMERIC(18,4) NULL;
            ALTER TABLE "AlisKalem" ADD COLUMN IF NOT EXISTS "DovizKuru" NUMERIC(18,4) NULL;

            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "TasMaliyeti" NUMERIC(18,2) NOT NULL DEFAULT 0;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "DigerMaliyet" NUMERIC(18,2) NOT NULL DEFAULT 0;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "AyarId" INT NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "Milyem" NUMERIC(18,6) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "BrutGram" NUMERIC(18,4) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "TasGram" NUMERIC(18,4) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "FireMiktari" NUMERIC(18,4) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "AltinKuru" NUMERIC(18,4) NULL;
            ALTER TABLE "SatisKalem" ADD COLUMN IF NOT EXISTS "DovizKuru" NUMERIC(18,4) NULL;

            DO $aliskalem_ayarid_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_AlisKalem_Ayar'
                ) THEN
                    ALTER TABLE "AlisKalem"
                        ADD CONSTRAINT "FK_AlisKalem_Ayar" FOREIGN KEY ("AyarId")
                        REFERENCES "Ayar" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $aliskalem_ayarid_fk$;

            DO $satiskalem_ayarid_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_SatisKalem_Ayar'
                ) THEN
                    ALTER TABLE "SatisKalem"
                        ADD CONSTRAINT "FK_SatisKalem_Ayar" FOREIGN KEY ("AyarId")
                        REFERENCES "Ayar" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $satiskalem_ayarid_fk$;
            """),
        new(
            102,
            "102_FiyatListesiVeFiyatlandirmaPolitikalari",
            """
            CREATE TABLE IF NOT EXISTS "FiyatListesi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INT NOT NULL,
                "Ad" VARCHAR(150) NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "BaslangicTarihi" TIMESTAMP NULL,
                "BitisTarihi" TIMESTAMP NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "VarsayilanMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "FiyatlandirmaYontemi" VARCHAR(30) NOT NULL DEFAULT 'Sabit',
                "FiyatlandirmaDegeri" NUMERIC(18,4) NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_FiyatListesi_FirmaId_Ad"
                ON "FiyatListesi" ("FirmaId", LOWER("Ad"));
            CREATE INDEX IF NOT EXISTS "IX_FiyatListesi_FirmaId_AktifMi" ON "FiyatListesi" ("FirmaId", "AktifMi");
            CREATE INDEX IF NOT EXISTS "IX_FiyatListesi_FirmaId_VarsayilanMi" ON "FiyatListesi" ("FirmaId", "VarsayilanMi");

            CREATE TABLE IF NOT EXISTS "FiyatListesiUrun"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INT NOT NULL,
                "FiyatListesiId" INT NOT NULL,
                "UrunId" INT NOT NULL,
                "SabitSatisFiyati" NUMERIC(18,4) NULL,
                "KarOrani" NUMERIC(9,4) NULL,
                "KarTutari" NUMERIC(18,4) NULL,
                "IscilikTutari" NUMERIC(18,4) NULL,
                "BaslangicTarihi" TIMESTAMP NULL,
                "BitisTarihi" TIMESTAMP NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_FiyatListesiUrun_FiyatListesi" FOREIGN KEY ("FiyatListesiId")
                    REFERENCES "FiyatListesi" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_FiyatListesiUrun_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_FiyatListesiUrun_Liste_Urun"
                ON "FiyatListesiUrun" ("FiyatListesiId", "UrunId");
            CREATE INDEX IF NOT EXISTS "IX_FiyatListesiUrun_FirmaId" ON "FiyatListesiUrun" ("FirmaId");

            ALTER TABLE "Cari" ADD COLUMN IF NOT EXISTS "FiyatListesiId" INT NULL;
            ALTER TABLE "Cari" ADD COLUMN IF NOT EXISTS "OzelIndirimOrani" NUMERIC(5,2) NULL;
            ALTER TABLE "Subeler" ADD COLUMN IF NOT EXISTS "VarsayilanFiyatListesiId" INT NULL;

            DO $cari_fiyatlistesi_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_Cari_FiyatListesi'
                ) THEN
                    ALTER TABLE "Cari"
                        ADD CONSTRAINT "FK_Cari_FiyatListesi" FOREIGN KEY ("FiyatListesiId")
                        REFERENCES "FiyatListesi" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $cari_fiyatlistesi_fk$;

            DO $subeler_fiyatlistesi_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_Subeler_FiyatListesi'
                ) THEN
                    ALTER TABLE "Subeler"
                        ADD CONSTRAINT "FK_Subeler_FiyatListesi" FOREIGN KEY ("VarsayilanFiyatListesiId")
                        REFERENCES "FiyatListesi" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $subeler_fiyatlistesi_fk$;
            """),
        new(
            103,
            "103_UrunKuyumcuKartiVeBilesenler",
            """
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "KategoriId" INTEGER NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "Model" VARCHAR(150) NOT NULL DEFAULT '';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "Koleksiyon" VARCHAR(150) NOT NULL DEFAULT '';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "Uretici" VARCHAR(150) NOT NULL DEFAULT '';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "GorselDosyaId" UUID NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "GorselAdi" VARCHAR(255) NOT NULL DEFAULT '';
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "AnaUrunId" INTEGER NULL;
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "VaryantEtiketi" VARCHAR(100) NOT NULL DEFAULT '';

            DO $urun_kategori_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_Urun_Kategori'
                ) THEN
                    ALTER TABLE "Urun"
                        ADD CONSTRAINT "FK_Urun_Kategori" FOREIGN KEY ("KategoriId")
                        REFERENCES "UrunGrubu" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $urun_kategori_fk$;

            DO $urun_anaurun_fk$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'FK_Urun_AnaUrun'
                ) THEN
                    ALTER TABLE "Urun"
                        ADD CONSTRAINT "FK_Urun_AnaUrun" FOREIGN KEY ("AnaUrunId")
                        REFERENCES "Urun" ("Id") ON DELETE SET NULL;
                END IF;
            END
            $urun_anaurun_fk$;

            CREATE INDEX IF NOT EXISTS "IX_Urun_KategoriId" ON "Urun" ("KategoriId");
            CREATE INDEX IF NOT EXISTS "IX_Urun_AnaUrunId" ON "Urun" ("AnaUrunId");

            ALTER TABLE "UrunTas" ADD COLUMN IF NOT EXISTS "BirimMaliyet" NUMERIC(18, 4) NULL;

            DO $urun_tas_birimmaliyet_ck$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint WHERE conname = 'CK_UrunTas_BirimMaliyet'
                ) THEN
                    ALTER TABLE "UrunTas"
                        ADD CONSTRAINT "CK_UrunTas_BirimMaliyet"
                        CHECK ("BirimMaliyet" IS NULL OR "BirimMaliyet" >= 0);
                END IF;
            END
            $urun_tas_birimmaliyet_ck$;

            CREATE TABLE IF NOT EXISTS "UrunBilesen"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "BilesenTuru" VARCHAR(30) NOT NULL,
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "Agirlik" NUMERIC(18, 4) NULL,
                "Adet" INTEGER NOT NULL DEFAULT 1,
                "BirimId" INTEGER NULL,
                "BirimMaliyet" NUMERIC(18, 4) NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_UrunBilesen_Urun" FOREIGN KEY ("UrunId")
                    REFERENCES "Urun" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_UrunBilesen_Birim" FOREIGN KEY ("BirimId")
                    REFERENCES "Birim" ("Id") ON DELETE SET NULL,
                CONSTRAINT "CK_UrunBilesen_Adet" CHECK ("Adet" >= 1),
                CONSTRAINT "CK_UrunBilesen_Agirlik" CHECK ("Agirlik" IS NULL OR "Agirlik" >= 0),
                CONSTRAINT "CK_UrunBilesen_BirimMaliyet" CHECK ("BirimMaliyet" IS NULL OR "BirimMaliyet" >= 0)
            );

            CREATE INDEX IF NOT EXISTS "IX_UrunBilesen_UrunId" ON "UrunBilesen" ("UrunId");
            CREATE INDEX IF NOT EXISTS "IX_UrunBilesen_FirmaId_AktifMi" ON "UrunBilesen" ("FirmaId", "AktifMi");

            INSERT INTO "Tas" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
            SELECT DISTINCT t."FirmaId", 'DIGER', 'Diğer Değerli Taş', TRUE, NOW()
            FROM "Tas" t
            WHERE NOT EXISTS (
                SELECT 1 FROM "Tas" t2
                WHERE t2."FirmaId" = t."FirmaId" AND t2."Kod" = 'DIGER'
            );

            INSERT INTO "UrunGrubu" ("FirmaId", "UstGrupId", "Kod", "Ad", "SiraNo", "AktifMi", "OlusturmaTarihi")
            SELECT DISTINCT b."FirmaId", NULL::INTEGER, v."Kod", v."Ad", v."SiraNo", TRUE, NOW()
            FROM "Birim" b
            CROSS JOIN (VALUES
                ('YUZUK', 'Yüzük', 1),
                ('KOLYE', 'Kolye', 2),
                ('BILEKLIK', 'Bileklik', 3),
                ('BILEZIK', 'Bilezik', 4),
                ('KUPE', 'Küpe', 5),
                ('ZINCIR', 'Zincir', 6),
                ('SET', 'Set', 7),
                ('ALYANS', 'Alyans', 8),
                ('DIGER', 'Diğer', 9)
            ) AS v("Kod", "Ad", "SiraNo")
            WHERE NOT EXISTS (
                SELECT 1 FROM "UrunGrubu" g
                WHERE g."FirmaId" = b."FirmaId" AND g."UstGrupId" IS NULL AND g."Kod" = v."Kod"
            );
            """),
        new(
            104,
            "104_CekSenetSiparisEmanetStokSayim",
            """
            CREATE TABLE IF NOT EXISTS "CekSenet"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "Tur" VARCHAR(10) NOT NULL,
                "Yon" VARCHAR(10) NOT NULL,
                "BelgeNo" VARCHAR(50) NOT NULL DEFAULT '',
                "CariId" INTEGER NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "DuzenlemeTarihi" DATE NOT NULL DEFAULT CURRENT_DATE,
                "VadeTarihi" DATE NOT NULL,
                "BankaAdi" VARCHAR(100) NOT NULL DEFAULT '',
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Beklemede',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_CekSenet_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_CekSenet_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id") ON DELETE SET NULL,
                CONSTRAINT "CK_CekSenet_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_CekSenet_Tur" CHECK ("Tur" IN ('Cek', 'Senet')),
                CONSTRAINT "CK_CekSenet_Yon" CHECK ("Yon" IN ('Alinan', 'Verilen'))
            );
            CREATE INDEX IF NOT EXISTS "IX_CekSenet_FirmaId_Durum_VadeTarihi" ON "CekSenet" ("FirmaId", "Durum", "VadeTarihi");
            CREATE INDEX IF NOT EXISTS "IX_CekSenet_CariId" ON "CekSenet" ("CariId");

            CREATE TABLE IF NOT EXISTS "SiparisEmanet"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "Tur" VARCHAR(10) NOT NULL,
                "CariId" INTEGER NOT NULL,
                "UrunAciklama" VARCHAR(300) NOT NULL DEFAULT '',
                "Gram" NUMERIC(18, 4) NULL,
                "ToplamTutar" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "Kapora" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "TeslimTarihi" DATE NULL,
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Acik',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_SiparisEmanet_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_SiparisEmanet_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_SiparisEmanet_Tur" CHECK ("Tur" IN ('Siparis', 'Emanet')),
                CONSTRAINT "CK_SiparisEmanet_Tutarlar" CHECK ("ToplamTutar" >= 0 AND "Kapora" >= 0)
            );
            CREATE INDEX IF NOT EXISTS "IX_SiparisEmanet_FirmaId_Durum" ON "SiparisEmanet" ("FirmaId", "Durum");
            CREATE INDEX IF NOT EXISTS "IX_SiparisEmanet_CariId" ON "SiparisEmanet" ("CariId");

            CREATE TABLE IF NOT EXISTS "StokSayim"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "SayimTarihi" DATE NOT NULL DEFAULT CURRENT_DATE,
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Acik',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "TamamlanmaTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_StokSayim_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "CK_StokSayim_Durum" CHECK ("Durum" IN ('Acik', 'Tamamlandi', 'Iptal'))
            );
            CREATE INDEX IF NOT EXISTS "IX_StokSayim_FirmaId_SubeId" ON "StokSayim" ("FirmaId", "SubeId");

            CREATE TABLE IF NOT EXISTS "StokSayimKalem"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SayimId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "SistemMiktari" NUMERIC(18, 4) NOT NULL DEFAULT 0,
                "SayilanMiktar" NUMERIC(18, 4) NULL,
                CONSTRAINT "FK_StokSayimKalem_Sayim" FOREIGN KEY ("SayimId") REFERENCES "StokSayim" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_StokSayimKalem_Urun" FOREIGN KEY ("UrunId") REFERENCES "Urun" ("Id"),
                CONSTRAINT "CK_StokSayimKalem_Sayilan" CHECK ("SayilanMiktar" IS NULL OR "SayilanMiktar" >= 0)
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_StokSayimKalem_Sayim_Urun" ON "StokSayimKalem" ("SayimId", "UrunId");
            """),
        new(
            105,
            "105_AlisHurdaAkisi",
            """
            ALTER TABLE "Alis" ADD COLUMN IF NOT EXISTS "AlisTuru" VARCHAR(20) NOT NULL DEFAULT 'Normal';
            ALTER TABLE "Alis" ADD COLUMN IF NOT EXISTS "HurdaSahibiAdi" VARCHAR(150) NOT NULL DEFAULT '';
            ALTER TABLE "Alis" ADD COLUMN IF NOT EXISTS "HurdaSahibiKimlikNo" VARCHAR(20) NOT NULL DEFAULT '';
            ALTER TABLE "Alis" ADD COLUMN IF NOT EXISTS "HurdaSahibiTelefon" VARCHAR(30) NOT NULL DEFAULT '';
            DO $$
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Alis_AlisTuru') THEN
                    ALTER TABLE "Alis" ADD CONSTRAINT "CK_Alis_AlisTuru" CHECK ("AlisTuru" IN ('Normal', 'Hurda'));
                END IF;
            END $$;
            CREATE INDEX IF NOT EXISTS "IX_Alis_FirmaId_AlisTuru" ON "Alis" ("FirmaId", "AlisTuru");
            """),
        new(
            106,
            "106_UrunKritikStokMiktari",
            """
            ALTER TABLE "Urun" ADD COLUMN IF NOT EXISTS "KritikStokMiktari" NUMERIC(18, 4) NULL;
            DO $$
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'CK_Urun_KritikStokMiktari') THEN
                    ALTER TABLE "Urun" ADD CONSTRAINT "CK_Urun_KritikStokMiktari"
                        CHECK ("KritikStokMiktari" IS NULL OR "KritikStokMiktari" >= 0);
                END IF;
            END $$;
            """),
        new(
            107,
            "107_GiderPusulasi",
            """
            CREATE TABLE IF NOT EXISTS "GiderPusulasi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "BelgeNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
                "SahisAdi" VARCHAR(150) NOT NULL,
                "TcKimlikNo" VARCHAR(11) NOT NULL,
                "Adres" VARCHAR(300) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(30) NOT NULL DEFAULT '',
                "MalHizmet" VARCHAR(300) NOT NULL,
                "BrutTutar" NUMERIC(18, 2) NOT NULL,
                "StopajOrani" NUMERIC(5, 2) NOT NULL DEFAULT 0,
                "StopajTutari" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "NetTutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "KasaId" INTEGER NULL,
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Aktif',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_GiderPusulasi_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "CK_GiderPusulasi_Tutar" CHECK ("BrutTutar" > 0 AND "StopajTutari" >= 0 AND "NetTutar" >= 0),
                CONSTRAINT "CK_GiderPusulasi_Durum" CHECK ("Durum" IN ('Aktif', 'Iptal'))
            );
            CREATE INDEX IF NOT EXISTS "IX_GiderPusulasi_FirmaId_Tarih" ON "GiderPusulasi" ("FirmaId", "Tarih");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_GiderPusulasi_FirmaId_BelgeNo"
                ON "GiderPusulasi" ("FirmaId", "BelgeNo") WHERE "BelgeNo" <> '';
            """),
        new(
            108,
            "108_SifreSifirlamaToken",
            """
            CREATE TABLE IF NOT EXISTS "SifreSifirlamaToken"
            (
                "Id" SERIAL PRIMARY KEY,
                "KullaniciId" INTEGER NOT NULL,
                "TokenHash" VARCHAR(64) NOT NULL,
                "SonKullanmaTarihi" TIMESTAMP NOT NULL,
                "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_SifreSifirlamaToken_Kullanici" FOREIGN KEY ("KullaniciId")
                    REFERENCES "Kullanici" ("Id") ON DELETE CASCADE
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_SifreSifirlamaToken_TokenHash" ON "SifreSifirlamaToken" ("TokenHash");
            CREATE INDEX IF NOT EXISTS "IX_SifreSifirlamaToken_KullaniciId" ON "SifreSifirlamaToken" ("KullaniciId");
            """),
        new(
            109,
            "109_Konsinye",
            """
            CREATE TABLE IF NOT EXISTS "Konsinye"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "KonsinyeNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Yon" VARCHAR(10) NOT NULL,
                "CariId" INTEGER NOT NULL,
                "Tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
                "VadeTarihi" DATE NULL,
                "Durum" VARCHAR(20) NOT NULL DEFAULT 'Acik',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Konsinye_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Konsinye_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_Konsinye_Yon" CHECK ("Yon" IN ('Verilen', 'Alinan')),
                CONSTRAINT "CK_Konsinye_Durum" CHECK ("Durum" IN ('Acik', 'KismiKapali', 'Kapali', 'Iptal'))
            );
            CREATE INDEX IF NOT EXISTS "IX_Konsinye_FirmaId_SubeId" ON "Konsinye" ("FirmaId", "SubeId");
            CREATE INDEX IF NOT EXISTS "IX_Konsinye_FirmaId_Durum" ON "Konsinye" ("FirmaId", "Durum");
            CREATE INDEX IF NOT EXISTS "IX_Konsinye_CariId" ON "Konsinye" ("CariId");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_Konsinye_FirmaId_KonsinyeNo"
                ON "Konsinye" ("FirmaId", "KonsinyeNo") WHERE "KonsinyeNo" <> '';

            CREATE TABLE IF NOT EXISTS "KonsinyeKalem"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "KonsinyeId" INTEGER NOT NULL,
                "UrunId" INTEGER NOT NULL,
                "Miktar" NUMERIC(18, 4) NOT NULL,
                "SatilanMiktar" NUMERIC(18, 4) NOT NULL DEFAULT 0,
                "IadeMiktar" NUMERIC(18, 4) NOT NULL DEFAULT 0,
                "BirimGram" NUMERIC(18, 4) NULL,
                "BirimHasGram" NUMERIC(18, 4) NULL,
                CONSTRAINT "FK_KonsinyeKalem_Konsinye" FOREIGN KEY ("KonsinyeId")
                    REFERENCES "Konsinye" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_KonsinyeKalem_Urun" FOREIGN KEY ("UrunId") REFERENCES "Urun" ("Id"),
                CONSTRAINT "CK_KonsinyeKalem_Miktar" CHECK ("Miktar" > 0),
                CONSTRAINT "CK_KonsinyeKalem_Toplamlar" CHECK (
                    "SatilanMiktar" >= 0 AND "IadeMiktar" >= 0 AND "SatilanMiktar" + "IadeMiktar" <= "Miktar")
            );
            CREATE INDEX IF NOT EXISTS "IX_KonsinyeKalem_KonsinyeId" ON "KonsinyeKalem" ("KonsinyeId");
            CREATE INDEX IF NOT EXISTS "IX_KonsinyeKalem_UrunId" ON "KonsinyeKalem" ("UrunId");
            """),
        new(
            110,
            "110_Masraf",
            """
            CREATE TABLE IF NOT EXISTS "MasrafKategorisi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "Kod" VARCHAR(50) NOT NULL,
                "Ad" VARCHAR(150) NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_MasrafKategorisi_FirmaId_Kod" ON "MasrafKategorisi" ("FirmaId", LOWER("Kod"));

            CREATE TABLE IF NOT EXISTS "Masraf"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "MasrafNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
                "MasrafKategorisiId" INTEGER NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL DEFAULT 'TRY',
                "KasaId" INTEGER NULL,
                "CariId" INTEGER NULL,
                "Durum" VARCHAR(10) NOT NULL DEFAULT 'Aktif',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Masraf_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_Masraf_Kategori" FOREIGN KEY ("MasrafKategorisiId") REFERENCES "MasrafKategorisi" ("Id"),
                CONSTRAINT "FK_Masraf_Kasa" FOREIGN KEY ("KasaId") REFERENCES "Kasa" ("Id"),
                CONSTRAINT "FK_Masraf_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_Masraf_Tutar" CHECK ("Tutar" > 0),
                CONSTRAINT "CK_Masraf_Durum" CHECK ("Durum" IN ('Aktif', 'Iptal'))
            );
            CREATE INDEX IF NOT EXISTS "IX_Masraf_FirmaId_Tarih" ON "Masraf" ("FirmaId", "Tarih");
            CREATE INDEX IF NOT EXISTS "IX_Masraf_KategoriId" ON "Masraf" ("MasrafKategorisiId");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_Masraf_FirmaId_MasrafNo" ON "Masraf" ("FirmaId", "MasrafNo") WHERE "MasrafNo" <> '';
            """),
        new(
            111,
            "111_DovizCevrim",
            """
            CREATE TABLE IF NOT EXISTS "DovizCevrim"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "CevrimNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
                "Yon" VARCHAR(10) NOT NULL,
                "DovizParaBirimi" VARCHAR(3) NOT NULL,
                "DovizTutar" NUMERIC(18, 2) NOT NULL,
                "Kur" NUMERIC(18, 6) NOT NULL,
                "TlTutar" NUMERIC(18, 2) NOT NULL,
                "DovizKasaId" INTEGER NOT NULL,
                "TlKasaId" INTEGER NOT NULL,
                "Durum" VARCHAR(10) NOT NULL DEFAULT 'Aktif',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_DovizCevrim_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_DovizCevrim_DovizKasa" FOREIGN KEY ("DovizKasaId") REFERENCES "Kasa" ("Id"),
                CONSTRAINT "FK_DovizCevrim_TlKasa" FOREIGN KEY ("TlKasaId") REFERENCES "Kasa" ("Id"),
                CONSTRAINT "CK_DovizCevrim_Yon" CHECK ("Yon" IN ('Alis', 'Satis')),
                CONSTRAINT "CK_DovizCevrim_Durum" CHECK ("Durum" IN ('Aktif', 'Iptal')),
                CONSTRAINT "CK_DovizCevrim_Tutar" CHECK ("DovizTutar" > 0 AND "Kur" > 0 AND "TlTutar" > 0)
            );
            CREATE INDEX IF NOT EXISTS "IX_DovizCevrim_FirmaId_Tarih" ON "DovizCevrim" ("FirmaId", "Tarih");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_DovizCevrim_FirmaId_CevrimNo"
                ON "DovizCevrim" ("FirmaId", "CevrimNo") WHERE "CevrimNo" <> '';
            """),
        new(
            112,
            "112_KarmaIslem",
            """
            CREATE TABLE IF NOT EXISTS "KarmaIslem"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "IslemNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
                "CariId" INTEGER NOT NULL,
                "Yon" VARCHAR(10) NOT NULL,
                "Durum" VARCHAR(10) NOT NULL DEFAULT 'Aktif',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_KarmaIslem_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_KarmaIslem_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_KarmaIslem_Yon" CHECK ("Yon" IN ('Tahsilat', 'Odeme')),
                CONSTRAINT "CK_KarmaIslem_Durum" CHECK ("Durum" IN ('Aktif', 'Iptal'))
            );
            CREATE INDEX IF NOT EXISTS "IX_KarmaIslem_FirmaId_Tarih" ON "KarmaIslem" ("FirmaId", "Tarih");
            CREATE INDEX IF NOT EXISTS "IX_KarmaIslem_CariId" ON "KarmaIslem" ("CariId");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_KarmaIslem_FirmaId_IslemNo"
                ON "KarmaIslem" ("FirmaId", "IslemNo") WHERE "IslemNo" <> '';

            CREATE TABLE IF NOT EXISTS "KarmaIslemSatir"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "KarmaIslemId" INTEGER NOT NULL,
                "KasaId" INTEGER NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                CONSTRAINT "FK_KarmaIslemSatir_Islem" FOREIGN KEY ("KarmaIslemId")
                    REFERENCES "KarmaIslem" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_KarmaIslemSatir_Kasa" FOREIGN KEY ("KasaId") REFERENCES "Kasa" ("Id"),
                CONSTRAINT "CK_KarmaIslemSatir_Tutar" CHECK ("Tutar" > 0)
            );
            CREATE INDEX IF NOT EXISTS "IX_KarmaIslemSatir_KarmaIslemId" ON "KarmaIslemSatir" ("KarmaIslemId");
            """),
        new(
            113,
            "113_HavaleIstegi",
            """
            CREATE TABLE IF NOT EXISTS "HavaleIstegi"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "IstekNo" VARCHAR(20) NOT NULL DEFAULT '',
                "Yon" VARCHAR(10) NOT NULL,
                "BankaHesapId" INTEGER NOT NULL,
                "CariId" INTEGER NULL,
                "Tutar" NUMERIC(18, 2) NOT NULL,
                "GonderenAlici" VARCHAR(200) NOT NULL DEFAULT '',
                "Durum" VARCHAR(15) NOT NULL DEFAULT 'Bekliyor',
                "BankaHareketId" INTEGER NULL,
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "OlusturanKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "SonuclandiranKullaniciId" INTEGER NULL,
                "SonuclanmaTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_HavaleIstegi_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "FK_HavaleIstegi_BankaHesap" FOREIGN KEY ("BankaHesapId") REFERENCES "BankaHesap" ("Id"),
                CONSTRAINT "FK_HavaleIstegi_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_HavaleIstegi_Yon" CHECK ("Yon" IN ('Gelen', 'Giden')),
                CONSTRAINT "CK_HavaleIstegi_Durum" CHECK ("Durum" IN ('Bekliyor', 'Onaylandi', 'Reddedildi')),
                CONSTRAINT "CK_HavaleIstegi_Tutar" CHECK ("Tutar" > 0)
            );
            CREATE INDEX IF NOT EXISTS "IX_HavaleIstegi_FirmaId_Durum" ON "HavaleIstegi" ("FirmaId", "Durum");
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_HavaleIstegi_FirmaId_IstekNo"
                ON "HavaleIstegi" ("FirmaId", "IstekNo") WHERE "IstekNo" <> '';
            """),
        new(
            114,
            "114_GunSonu",
            """
            CREATE TABLE IF NOT EXISTS "GunSonu"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                "Tarih" DATE NOT NULL,
                "Durum" VARCHAR(10) NOT NULL DEFAULT 'Kapali',
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "KapatanKullaniciId" INTEGER NOT NULL,
                "KapanisTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_GunSonu_Sube" FOREIGN KEY ("SubeId") REFERENCES "Subeler" ("Id"),
                CONSTRAINT "CK_GunSonu_Durum" CHECK ("Durum" IN ('Kapali'))
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_GunSonu_FirmaId_SubeId_Tarih" ON "GunSonu" ("FirmaId", "SubeId", "Tarih");

            CREATE TABLE IF NOT EXISTS "GunSonuKasa"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "GunSonuId" INTEGER NOT NULL,
                "KasaId" INTEGER NOT NULL,
                "ParaBirimi" VARCHAR(3) NOT NULL,
                "AcilisBakiye" NUMERIC(18, 2) NOT NULL,
                "Giris" NUMERIC(18, 2) NOT NULL,
                "Cikis" NUMERIC(18, 2) NOT NULL,
                "SistemBakiye" NUMERIC(18, 2) NOT NULL,
                "SayilanTutar" NUMERIC(18, 2) NOT NULL,
                "Fark" NUMERIC(18, 2) NOT NULL,
                CONSTRAINT "FK_GunSonuKasa_GunSonu" FOREIGN KEY ("GunSonuId") REFERENCES "GunSonu" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_GunSonuKasa_Kasa" FOREIGN KEY ("KasaId") REFERENCES "Kasa" ("Id")
            );
            CREATE INDEX IF NOT EXISTS "IX_GunSonuKasa_GunSonuId" ON "GunSonuKasa" ("GunSonuId");
            """),
        new(
            115,
            "115_PersonelHedef",
            """
            CREATE TABLE IF NOT EXISTS "SatisHedef"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "KullaniciId" INTEGER NOT NULL,
                "Donem" CHAR(7) NOT NULL,
                "HedefTutar" NUMERIC(18, 2) NOT NULL DEFAULT 0,
                "PrimOrani" NUMERIC(5, 2) NOT NULL DEFAULT 0,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_SatisHedef_Kullanici" FOREIGN KEY ("KullaniciId") REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "CK_SatisHedef_Tutar" CHECK ("HedefTutar" >= 0),
                CONSTRAINT "CK_SatisHedef_Prim" CHECK ("PrimOrani" >= 0 AND "PrimOrani" <= 100)
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "UX_SatisHedef_Firma_Kullanici_Donem" ON "SatisHedef" ("FirmaId", "KullaniciId", "Donem");
            """),
        new(
            116,
            "116_Kvkk",
            """
            CREATE TABLE IF NOT EXISTS "KvkkOnay"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaId" INTEGER NOT NULL,
                "CariId" INTEGER NOT NULL,
                "Tur" VARCHAR(30) NOT NULL,
                "Durum" VARCHAR(15) NOT NULL DEFAULT 'Verildi',
                "Kanal" VARCHAR(15) NOT NULL DEFAULT 'Yazili',
                "OnayTarihi" DATE NOT NULL DEFAULT CURRENT_DATE,
                "GeriAlmaTarihi" DATE NULL,
                "Aciklama" VARCHAR(500) NOT NULL DEFAULT '',
                "KaydedenKullaniciId" INTEGER NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                CONSTRAINT "FK_KvkkOnay_Cari" FOREIGN KEY ("CariId") REFERENCES "Cari" ("Id"),
                CONSTRAINT "CK_KvkkOnay_Tur" CHECK ("Tur" IN ('AydinlatmaMetni', 'AcikRiza', 'TicariIleti')),
                CONSTRAINT "CK_KvkkOnay_Durum" CHECK ("Durum" IN ('Verildi', 'GeriAlindi')),
                CONSTRAINT "CK_KvkkOnay_Kanal" CHECK ("Kanal" IN ('Yazili', 'Sozlu', 'Elektronik'))
            );
            CREATE INDEX IF NOT EXISTS "IX_KvkkOnay_FirmaId_CariId" ON "KvkkOnay" ("FirmaId", "CariId");
            CREATE INDEX IF NOT EXISTS "IX_KvkkOnay_FirmaId_Tur_Durum" ON "KvkkOnay" ("FirmaId", "Tur", "Durum");
            """),
        new(
            117,
            "117_RolYetkiAltSayfa",
            """
            ALTER TABLE "Sayfa" ADD COLUMN IF NOT EXISTS "UstSayfaKodu" VARCHAR(50) NULL;
            ALTER TABLE "RolSayfaYetki" ADD COLUMN IF NOT EXISTS "EkleyebilirMi" BOOLEAN NULL;
            ALTER TABLE "RolSayfaYetki" ADD COLUMN IF NOT EXISTS "GuncelleyebilirMi" BOOLEAN NULL;
            ALTER TABLE "RolSayfaYetki" ADD COLUMN IF NOT EXISTS "SilebilirMi" BOOLEAN NULL;
            CREATE INDEX IF NOT EXISTS "IX_Sayfa_UstSayfaKodu" ON "Sayfa" ("UstSayfaKodu");

            INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi", "UstSayfaKodu")
            SELECT v.kod, v.ad, v.sira, TRUE, v.ust
            FROM (VALUES
                ('CARI.KVKK'::VARCHAR, 'KVKK'::VARCHAR, 21::INTEGER, 'CARI'::VARCHAR),
                ('STOK.SAYIM'::VARCHAR, 'Stok Sayımı'::VARCHAR, 41::INTEGER, 'STOK'::VARCHAR),
                ('STOK.KONSINYE'::VARCHAR, 'Konsinye'::VARCHAR, 42::INTEGER, 'STOK'::VARCHAR),
                ('SATIS.HEDEF'::VARCHAR, 'Personel Hedef / Prim'::VARCHAR, 51::INTEGER, 'SATIS'::VARCHAR),
                ('KASA.CEKSENET'::VARCHAR, 'Çek / Senet'::VARCHAR, 551::INTEGER, 'KASA'::VARCHAR),
                ('KASA.SIPARISEMANET'::VARCHAR, 'Sipariş / Emanet'::VARCHAR, 552::INTEGER, 'KASA'::VARCHAR),
                ('KASA.GIDERPUSULASI'::VARCHAR, 'Gider Pusulası'::VARCHAR, 553::INTEGER, 'KASA'::VARCHAR),
                ('KASA.MASRAF'::VARCHAR, 'Masraf / Gider'::VARCHAR, 554::INTEGER, 'KASA'::VARCHAR),
                ('KASA.KARMA'::VARCHAR, 'Karma İşlem'::VARCHAR, 555::INTEGER, 'KASA'::VARCHAR),
                ('KASA.DOVIZ'::VARCHAR, 'Döviz Alış-Satış'::VARCHAR, 556::INTEGER, 'KASA'::VARCHAR),
                ('KASA.GUNSONU'::VARCHAR, 'Gün Sonu'::VARCHAR, 557::INTEGER, 'KASA'::VARCHAR),
                ('BANKA.HAVALE'::VARCHAR, 'Havale İstekleri'::VARCHAR, 561::INTEGER, 'BANKA'::VARCHAR)
            ) AS v(kod, ad, sira, ust)
            WHERE NOT EXISTS (SELECT 1 FROM "Sayfa" s WHERE s."SayfaKodu" = v.kod);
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
