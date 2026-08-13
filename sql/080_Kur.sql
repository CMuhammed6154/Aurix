-- ============================================================
-- Aurix V1 — Altın / Döviz Kurları (080_Kur)
-- Firma DB'de çalıştırın. DROP / TRUNCATE YOK.
-- SistemVersiyon kaydını API migrasyon runner yazar; bu scriptte INSERT yok.
-- ============================================================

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
CREATE UNIQUE INDEX IF NOT EXISTS "UX_Kur_Firma_Tur_Kod_Tarih"
    ON "Kur" ("FirmaId", "KurTuru", "Kod", "Tarih");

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
