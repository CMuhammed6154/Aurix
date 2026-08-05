-- ============================================================
-- Aurix performans indexleri (merkez DB: aurix_merkez)
-- Güvenli: IF NOT EXISTS
-- ============================================================

CREATE INDEX IF NOT EXISTS "IX_Firma_AktifMi"
    ON "Firma" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_Firma_OlusturmaTarihi"
    ON "Firma" ("OlusturmaTarihi" DESC);

CREATE INDEX IF NOT EXISTS "IX_Lisans_AktifMi_BitisTarihi"
    ON "Lisans" ("AktifMi", "BitisTarihi");

CREATE INDEX IF NOT EXISTS "IX_FirmaSube_FirmaId_AktifMi"
    ON "FirmaSube" ("FirmaId", "AktifMi");

CREATE INDEX IF NOT EXISTS "IX_LisansPaketi_AktifMi"
    ON "LisansPaketi" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_Guncelleme_AktifMi"
    ON "Guncelleme" ("AktifMi");

CREATE INDEX IF NOT EXISTS "IX_SistemLog_FirmaId_OlusturmaTarihi"
    ON "SistemLog" ("FirmaId", "OlusturmaTarihi" DESC);

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_FirmaId_OlusturmaTarihi"
    ON "HataLoglari" ("FirmaId", "OlusturmaTarihi" DESC);

CREATE INDEX IF NOT EXISTS "IX_HataLoglari_Durum_OlusturmaTarihi"
    ON "HataLoglari" ("Durum", "OlusturmaTarihi" DESC);

-- ============================================================
-- Firma DB (her tenant'ta ayrı çalıştırın)
-- ============================================================
-- CREATE INDEX IF NOT EXISTS "IX_Kullanici_AktifMi" ON "Kullanici" ("AktifMi");
-- CREATE INDEX IF NOT EXISTS "IX_Kullanici_AdSoyad" ON "Kullanici" ("AdSoyad");
-- CREATE INDEX IF NOT EXISTS "IX_KullaniciRol_KullaniciId" ON "KullaniciRol" ("KullaniciId");
-- CREATE INDEX IF NOT EXISTS "IX_KullaniciSube_KullaniciId" ON "KullaniciSube" ("KullaniciId");
-- CREATE INDEX IF NOT EXISTS "IX_Rol_AktifMi" ON "Rol" ("AktifMi");
-- CREATE INDEX IF NOT EXISTS "IX_Subeler_AktifMi" ON "Subeler" ("AktifMi");
