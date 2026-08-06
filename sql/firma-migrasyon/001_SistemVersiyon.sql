-- ============================================================
-- Firma DB migration 001 — SistemVersiyon (baseline)
-- Takip tablosu; ERP modül tablosu yokturmez.
-- ============================================================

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
