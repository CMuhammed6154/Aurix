-- ============================================================
-- Aurix V1 — Kasa Yönetimi (050_Kasa)
-- Firma DB'de çalıştırın. DROP / TRUNCATE YOK.
-- SistemVersiyon kaydını API migrasyon runner yazar; bu scriptte INSERT yok.
-- ============================================================

-- Kasa kartı (şube bazlı)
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

-- Kasa hareket geçmişi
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
