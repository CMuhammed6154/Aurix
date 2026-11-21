using Aurix.Application.Authorization;
using Aurix.Application.Helpers;
using Npgsql;

namespace Aurix.Infrastructure.FirmaDatabase;

public class FirmaSemaOlusturucu
{
    private static readonly (string Kod, string Ad, int Sira)[] VarsayilanSayfalar =
    [
        ("DASHBOARD", "Dashboard", 10),
        ("CARI", "Cari", 20),
        ("URUN", "Ürünler", 30),
        ("TAMIR", "Tamir / Servis", 35),
        ("STOK", "Stok", 40),
        ("ALIS", "Alış", 45),
        ("SATIS", "Satış", 50),
        ("KASA", "Kasa", 55),
        ("BANKA", "Banka Hesapları", 56),
        ("KUR", "Altın / Döviz Kurları", 58),
        ("RAPOR", "Raporlar", 60),
        ("AYARLAR", "Ayarlar", 70)
    ];

    private static readonly (string RolAdi, string Aciklama)[] VarsayilanRoller =
    [
        (ErpVarsayilanRoller.Admin, "Sistem admin — tüm sayfalar (ilk yönetici)"),
        (ErpVarsayilanRoller.FirmaYonetici, "Firma yöneticisi — tüm ERP ve ayarlar"),
        (ErpVarsayilanRoller.SatisPersoneli, "Satış odaklı — cari görüntüleme, satış/kasa"),
        (ErpVarsayilanRoller.DepoPersoneli, "Depo — stok, ürün, alış"),
        (ErpVarsayilanRoller.Muhasebe, "Muhasebe — cari, kasa, rapor, alış/satış görüntüleme")
    ];

    public static readonly string[] VarsayilanRolAdlari = ErpVarsayilanRoller.SeedRolleri;

    public async Task TablolariOlusturAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        await using var komut = new NpgsqlCommand(
            """
            CREATE TABLE "Subeler"
            (
                "Id" INTEGER PRIMARY KEY,
                "Guid" UUID NOT NULL,
                "SubeAdi" VARCHAR(200) NOT NULL,
                "SubeKodu" VARCHAR(50) NOT NULL DEFAULT '',
                "YetkiliKisi" VARCHAR(150) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "Adres" TEXT NOT NULL DEFAULT '',
                "Il" VARCHAR(100) NOT NULL DEFAULT '',
                "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
                "PostaKodu" VARCHAR(20) NOT NULL DEFAULT '',
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNo" VARCHAR(50) NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL
            );

            CREATE INDEX "IX_Subeler_AktifMi" ON "Subeler" ("AktifMi");

            CREATE UNIQUE INDEX "IX_Subeler_SubeKodu"
                ON "Subeler" (LOWER(TRIM("SubeKodu")))
                WHERE TRIM("SubeKodu") <> '';

            CREATE TABLE "Kullanici"
            (
                "Id" SERIAL PRIMARY KEY,
                "Guid" UUID NOT NULL,
                "AdSoyad" VARCHAR(150) NOT NULL,
                "Email" VARCHAR(200) NOT NULL,
                "SifreHash" TEXT NOT NULL,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "VarsayilanSubeId" INTEGER NULL,
                "YetkiSurumu" INTEGER NOT NULL DEFAULT 1,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "BasarisizGirisSayisi" INTEGER NOT NULL DEFAULT 0,
                "SonBasarisizGirisTarihi" TIMESTAMP NULL,
                "KilitBitisTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_Kullanici_VarsayilanSube" FOREIGN KEY ("VarsayilanSubeId")
                    REFERENCES "Subeler" ("Id") ON DELETE SET NULL
            );

            CREATE UNIQUE INDEX "IX_Kullanici_Email" ON "Kullanici" ("Email");
            CREATE INDEX "IX_Kullanici_AktifMi" ON "Kullanici" ("AktifMi");
            CREATE INDEX "IX_Kullanici_AdSoyad" ON "Kullanici" ("AdSoyad");

            CREATE TABLE "Rol"
            (
                "Id" SERIAL PRIMARY KEY,
                "RolAdi" VARCHAR(100) NOT NULL,
                "Aciklama" TEXT NOT NULL DEFAULT '',
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE UNIQUE INDEX "IX_Rol_RolAdi" ON "Rol" ("RolAdi");
            CREATE INDEX "IX_Rol_AktifMi" ON "Rol" ("AktifMi");

            CREATE TABLE "Sayfa"
            (
                "Id" SERIAL PRIMARY KEY,
                "SayfaKodu" VARCHAR(50) NOT NULL,
                "SayfaAdi" VARCHAR(150) NOT NULL,
                "SiraNo" INTEGER NOT NULL DEFAULT 0,
                "AktifMi" BOOLEAN NOT NULL DEFAULT TRUE
            );

            CREATE UNIQUE INDEX "IX_Sayfa_SayfaKodu" ON "Sayfa" ("SayfaKodu");

            CREATE TABLE "RolSayfaYetki"
            (
                "Id" SERIAL PRIMARY KEY,
                "RolId" INTEGER NOT NULL,
                "SayfaId" INTEGER NOT NULL,
                "GorebilirMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "DegistirebilirMi" BOOLEAN NOT NULL DEFAULT FALSE,
                CONSTRAINT "FK_RolSayfaYetki_Rol" FOREIGN KEY ("RolId")
                    REFERENCES "Rol" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_RolSayfaYetki_Sayfa" FOREIGN KEY ("SayfaId")
                    REFERENCES "Sayfa" ("Id") ON DELETE CASCADE,
                CONSTRAINT "UQ_RolSayfaYetki" UNIQUE ("RolId", "SayfaId")
            );

            CREATE INDEX "IX_RolSayfaYetki_RolId" ON "RolSayfaYetki" ("RolId");
            CREATE INDEX "IX_RolSayfaYetki_SayfaId" ON "RolSayfaYetki" ("SayfaId");

            CREATE TABLE "KullaniciRol"
            (
                "Id" SERIAL PRIMARY KEY,
                "Guid" UUID NOT NULL,
                "KullaniciId" INTEGER NOT NULL,
                "RolId" INTEGER NOT NULL,
                CONSTRAINT "FK_KullaniciRol_Kullanici" FOREIGN KEY ("KullaniciId")
                    REFERENCES "Kullanici" ("Id"),
                CONSTRAINT "FK_KullaniciRol_Rol" FOREIGN KEY ("RolId")
                    REFERENCES "Rol" ("Id")
            );

            CREATE INDEX "IX_KullaniciRol_KullaniciId" ON "KullaniciRol" ("KullaniciId");
            CREATE INDEX "IX_KullaniciRol_RolId" ON "KullaniciRol" ("RolId");

            CREATE TABLE "SistemAyari"
            (
                "Id" SERIAL PRIMARY KEY,
                "Guid" UUID NOT NULL,
                "Anahtar" VARCHAR(200) NOT NULL,
                "Deger" TEXT NOT NULL
            );

            CREATE UNIQUE INDEX "IX_SistemAyari_Anahtar" ON "SistemAyari" ("Anahtar");

            CREATE TABLE "KullaniciSube"
            (
                "Id" SERIAL PRIMARY KEY,
                "Guid" UUID NOT NULL,
                "KullaniciId" INTEGER NOT NULL,
                "SubeId" INTEGER NOT NULL,
                CONSTRAINT "FK_KullaniciSube_Kullanici" FOREIGN KEY ("KullaniciId")
                    REFERENCES "Kullanici" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_KullaniciSube_Sube" FOREIGN KEY ("SubeId")
                    REFERENCES "Subeler" ("Id") ON DELETE CASCADE,
                CONSTRAINT "UQ_KullaniciSube" UNIQUE ("KullaniciId", "SubeId")
            );

            CREATE INDEX "IX_KullaniciSube_KullaniciId" ON "KullaniciSube" ("KullaniciId");
            CREATE INDEX "IX_KullaniciSube_SubeId" ON "KullaniciSube" ("SubeId");

            CREATE TABLE "RefreshToken"
            (
                "Id" SERIAL PRIMARY KEY,
                "KullaniciId" INTEGER NOT NULL,
                "TokenHash" TEXT NOT NULL,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "BitisTarihi" TIMESTAMP NOT NULL,
                "KullanildiMi" BOOLEAN NOT NULL DEFAULT FALSE,
                "IptalEdildiMi" BOOLEAN NOT NULL DEFAULT FALSE,
                CONSTRAINT "FK_RefreshToken_Kullanici" FOREIGN KEY ("KullaniciId")
                    REFERENCES "Kullanici" ("Id") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX "IX_RefreshToken_TokenHash" ON "RefreshToken" ("TokenHash");
            CREATE INDEX "IX_RefreshToken_KullaniciId" ON "RefreshToken" ("KullaniciId");
            CREATE INDEX "IX_RefreshToken_Gecerlilik"
                ON "RefreshToken" ("KullanildiMi", "IptalEdildiMi", "BitisTarihi");

            CREATE TABLE "FirmaAyar"
            (
                "Id" SERIAL PRIMARY KEY,
                "FirmaAdi" VARCHAR(200) NOT NULL,
                "KisaAd" VARCHAR(100) NOT NULL DEFAULT '',
                "LogoUrl" TEXT NOT NULL DEFAULT '',
                "VergiDairesi" VARCHAR(150) NOT NULL DEFAULT '',
                "VergiNo" VARCHAR(50) NOT NULL DEFAULT '',
                "Telefon" VARCHAR(50) NOT NULL DEFAULT '',
                "Email" VARCHAR(200) NOT NULL DEFAULT '',
                "WebSitesi" VARCHAR(250) NOT NULL DEFAULT '',
                "Adres" TEXT NOT NULL DEFAULT '',
                "Il" VARCHAR(100) NOT NULL DEFAULT '',
                "Ilce" VARCHAR(100) NOT NULL DEFAULT '',
                "PostaKodu" VARCHAR(20) NOT NULL DEFAULT '',
                "VarsayilanSubeId" INTEGER NULL,
                "ParaBirimi" VARCHAR(10) NOT NULL DEFAULT 'TRY',
                "TarihFormati" VARCHAR(30) NOT NULL DEFAULT 'dd.MM.yyyy',
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "GuncellemeTarihi" TIMESTAMP NULL,
                CONSTRAINT "FK_FirmaAyar_VarsayilanSube" FOREIGN KEY ("VarsayilanSubeId")
                    REFERENCES "Subeler" ("Id") ON DELETE SET NULL
            );

            CREATE UNIQUE INDEX "IX_FirmaAyar_TekKayit" ON "FirmaAyar" ((1));

            CREATE TABLE "SistemVersiyon"
            (
                "Id" SERIAL PRIMARY KEY,
                "Versiyon" INTEGER NOT NULL,
                "MigrationAdi" VARCHAR(200) NOT NULL,
                "UygulamaVersiyonu" VARCHAR(50) NOT NULL DEFAULT '',
                "BasariliMi" BOOLEAN NOT NULL DEFAULT TRUE,
                "OlusturmaTarihi" TIMESTAMP NOT NULL DEFAULT NOW(),
                "HataMesaji" TEXT NULL
            );

            CREATE UNIQUE INDEX "IX_SistemVersiyon_Versiyon_Basarili"
                ON "SistemVersiyon" ("Versiyon")
                WHERE "BasariliMi" = TRUE;

            CREATE INDEX "IX_SistemVersiyon_OlusturmaTarihi"
                ON "SistemVersiyon" ("OlusturmaTarihi" DESC);
            """, baglanti);

        await komut.ExecuteNonQueryAsync();
    }

    public async Task VarsayilanRolleriEkleAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        foreach (var (rolAdi, aciklama) in VarsayilanRoller)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Rol" ("RolAdi", "Aciklama", "AktifMi", "OlusturmaTarihi")
                VALUES (@rolAdi, @aciklama, TRUE, NOW())
                """, baglanti);
            komut.Parameters.AddWithValue("rolAdi", rolAdi);
            komut.Parameters.AddWithValue("aciklama", aciklama);
            await komut.ExecuteNonQueryAsync();
        }
    }

    public async Task VarsayilanSayfalariEkleAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        foreach (var (kod, ad, sira) in VarsayilanSayfalar)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Sayfa" ("SayfaKodu", "SayfaAdi", "SiraNo", "AktifMi")
                VALUES (@kod, @ad, @sira, TRUE)
                """, baglanti);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            komut.Parameters.AddWithValue("sira", sira);
            await komut.ExecuteNonQueryAsync();
        }
    }

    public async Task VarsayilanRolSayfaYetkileriniBaglaAsync(string baglantiDizesi)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        await TumSayfalariAtaAsync(baglanti, ErpVarsayilanRoller.Admin, gorebilir: true, degistirebilir: true, ayarlarHaric: false);
        await TumSayfalariAtaAsync(baglanti, ErpVarsayilanRoller.FirmaYonetici, gorebilir: true, degistirebilir: true, ayarlarHaric: false);
        await SatisPersoneliYetkileriniAtaAsync(baglanti);
        await DepoPersoneliYetkileriniAtaAsync(baglanti);
        await MuhasebeYetkileriniAtaAsync(baglanti);
    }

    /// <summary>
    /// Zorunlu sistem katalog tanımlarını (Birim/Maden/Ayar/Taş) idempotent şekilde ekler (C-23).
    /// İşletmeye özel veri OLUŞTURMAZ — yalnızca her firmanın ihtiyaç duyduğu jenerik referans
    /// kataloglarıdır (bkz. <see cref="Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri"/>).
    /// Tekrar çağrıldığında mükerrer kayıt oluşturmaz. Birim/Maden/Ayar/Tas tabloları migration
    /// 020_Urun ile oluşturulur; bu metot yalnızca o tablolar mevcutken (migrasyonlar
    /// tamamlandıktan sonra) çağrılmalıdır.
    /// </summary>
    public async Task VarsayilanKatalogVerileriniEkleAsync(string baglantiDizesi, int firmaId)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();
        await VarsayilanKatalogVerileriniEkleAsync(baglanti, firmaId);
    }

    /// <summary>
    /// Açık bağlantı alan aşırı yük — migrasyon akışı gibi zaten bağlantısı/transaction'ı açık
    /// olan çağıranlar içindir (bkz. FirmaDbMigrasyonServisi.EksikleriUygulaAsync).
    /// </summary>
    internal static async Task VarsayilanKatalogVerileriniEkleAsync(NpgsqlConnection baglanti, int firmaId)
    {
        foreach (var (kod, ad) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.Birimler)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Birim" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                SELECT @firmaId, @kod, @ad, TRUE, NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Birim" WHERE "FirmaId" = @firmaId AND "Kod" = @kod
                )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            await komut.ExecuteNonQueryAsync();
        }

        foreach (var (kod, ad) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.Madenler)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Maden" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                SELECT @firmaId, @kod, @ad, TRUE, NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Maden" WHERE "FirmaId" = @firmaId AND "Kod" = @kod
                )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            await komut.ExecuteNonQueryAsync();
        }

        foreach (var (madenKod, kod, ad, milyem) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.Ayarlar)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Ayar" ("FirmaId", "MadenId", "Kod", "Ad", "Milyem", "AktifMi", "OlusturmaTarihi")
                SELECT m."FirmaId", m."Id", @kod, @ad, @milyem, TRUE, NOW()
                FROM "Maden" m
                WHERE m."FirmaId" = @firmaId AND m."Kod" = @madenKod
                  AND NOT EXISTS (
                    SELECT 1 FROM "Ayar" a
                    WHERE a."FirmaId" = @firmaId AND a."MadenId" = m."Id" AND a."Kod" = @kod
                  )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("madenKod", madenKod);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            komut.Parameters.AddWithValue("milyem", milyem);
            await komut.ExecuteNonQueryAsync();
        }

        foreach (var (kod, ad) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.Taslar)
        {
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Tas" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                SELECT @firmaId, @kod, @ad, TRUE, NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Tas" WHERE "FirmaId" = @firmaId AND "Kod" = @kod
                )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            await komut.ExecuteNonQueryAsync();
        }

        foreach (var (kod, ad) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.TaslarEk)
        {
            // C9 ek taş kodu (migration 020_Urun'un dondurulmuş metnine dahil değil — bkz. TaslarEk).
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "Tas" ("FirmaId", "Kod", "Ad", "AktifMi", "OlusturmaTarihi")
                SELECT @firmaId, @kod, @ad, TRUE, NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Tas" WHERE "FirmaId" = @firmaId AND "Kod" = @kod
                )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            await komut.ExecuteNonQueryAsync();
        }

        foreach (var (kod, ad) in Aurix.Domain.ValueObjects.FirmaVarsayilanKatalogVerileri.Kategoriler)
        {
            // Kategoriler — UrunGrubu ağacının kök (UstGrupId NULL) düğümleri (C9).
            await using var komut = new NpgsqlCommand(
                """
                INSERT INTO "UrunGrubu" ("FirmaId", "UstGrupId", "Kod", "Ad", "SiraNo", "AktifMi", "OlusturmaTarihi")
                SELECT @firmaId, NULL, @kod, @ad, 0, TRUE, NOW()
                WHERE NOT EXISTS (
                    SELECT 1 FROM "UrunGrubu" WHERE "FirmaId" = @firmaId AND "UstGrupId" IS NULL AND "Kod" = @kod
                )
                """, baglanti);
            komut.Parameters.AddWithValue("firmaId", firmaId);
            komut.Parameters.AddWithValue("kod", kod);
            komut.Parameters.AddWithValue("ad", ad);
            await komut.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> IlkYoneticiOlusturAsync(
        string baglantiDizesi,
        string adSoyad,
        string email,
        string sifre)
    {
        var sifreHash = SifreYardimcisi.Hashle(sifre);

        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();
        await using var transaction = await baglanti.BeginTransactionAsync();

        int kullaniciId;
        await using (var kullaniciKomut = new NpgsqlCommand(
            """
            INSERT INTO "Kullanici" ("Guid", "AdSoyad", "Email", "SifreHash", "AktifMi", "OlusturmaTarihi")
            VALUES (@guid, @adSoyad, @email, @sifreHash, TRUE, NOW())
            RETURNING "Id"
            """, baglanti, transaction))
        {
            kullaniciKomut.Parameters.AddWithValue("guid", Guid.NewGuid());
            kullaniciKomut.Parameters.AddWithValue("adSoyad", adSoyad);
            kullaniciKomut.Parameters.AddWithValue("email", email);
            kullaniciKomut.Parameters.AddWithValue("sifreHash", sifreHash);
            kullaniciId = Convert.ToInt32(await kullaniciKomut.ExecuteScalarAsync());
        }

        int adminRolId;
        await using (var rolKomut = new NpgsqlCommand(
            """SELECT "Id" FROM "Rol" WHERE "RolAdi" = 'Admin' LIMIT 1""",
            baglanti, transaction))
        {
            var rol = await rolKomut.ExecuteScalarAsync();
            if (rol is null)
            {
                throw new InvalidOperationException("Admin rolü bulunamadı.");
            }

            adminRolId = Convert.ToInt32(rol);
        }

        await using (var baglantiKomut = new NpgsqlCommand(
            """
            INSERT INTO "KullaniciRol" ("Guid", "KullaniciId", "RolId")
            VALUES (@guid, @kullaniciId, @rolId)
            """, baglanti, transaction))
        {
            baglantiKomut.Parameters.AddWithValue("guid", Guid.NewGuid());
            baglantiKomut.Parameters.AddWithValue("kullaniciId", kullaniciId);
            baglantiKomut.Parameters.AddWithValue("rolId", adminRolId);
            await baglantiKomut.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return kullaniciId;
    }

    public async Task SubeEkleAsync(
        string baglantiDizesi,
        int subeId,
        Guid subeGuid,
        string subeAdi,
        string subeKodu)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "Subeler" (
                "Id", "Guid", "SubeAdi", "SubeKodu", "YetkiliKisi", "Telefon", "Email",
                "Adres", "Il", "Ilce", "PostaKodu", "VergiDairesi", "VergiNo",
                "AktifMi", "OlusturmaTarihi")
            VALUES (
                @id, @guid, @subeAdi, @subeKodu, '', '', '',
                '', '', '', '', '', '', TRUE, NOW())
            ON CONFLICT ("Id") DO UPDATE SET
                "SubeAdi" = EXCLUDED."SubeAdi",
                "SubeKodu" = EXCLUDED."SubeKodu",
                "AktifMi" = TRUE;
            """, baglanti);

        komut.Parameters.AddWithValue("id", subeId);
        komut.Parameters.AddWithValue("guid", subeGuid == Guid.Empty ? Guid.NewGuid() : subeGuid);
        komut.Parameters.AddWithValue("subeAdi", subeAdi);
        komut.Parameters.AddWithValue("subeKodu", subeKodu);
        await komut.ExecuteNonQueryAsync();
    }

    public async Task KullaniciSubeyeBaglaAsync(string baglantiDizesi, int kullaniciId, int subeId)
    {
        await using var baglanti = new NpgsqlConnection(baglantiDizesi);
        await baglanti.OpenAsync();

        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "KullaniciSube" ("Guid", "KullaniciId", "SubeId")
            VALUES (@guid, @kullaniciId, @subeId)
            ON CONFLICT ("KullaniciId", "SubeId") DO NOTHING;
            UPDATE "Kullanici" SET "VarsayilanSubeId" = @subeId
            WHERE "Id" = @kullaniciId AND "VarsayilanSubeId" IS NULL;
            """, baglanti);

        komut.Parameters.AddWithValue("guid", Guid.NewGuid());
        komut.Parameters.AddWithValue("kullaniciId", kullaniciId);
        komut.Parameters.AddWithValue("subeId", subeId);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task TumSayfalariAtaAsync(
        NpgsqlConnection baglanti,
        string rolAdi,
        bool gorebilir,
        bool degistirebilir,
        bool ayarlarHaric)
    {
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", @gorebilir, @degistirebilir
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = @rolAdi
              AND (@ayarlarHaric = FALSE OR s."SayfaKodu" <> 'AYARLAR')
            """, baglanti);
        komut.Parameters.AddWithValue("rolAdi", rolAdi);
        komut.Parameters.AddWithValue("gorebilir", gorebilir);
        komut.Parameters.AddWithValue("degistirebilir", degistirebilir);
        komut.Parameters.AddWithValue("ayarlarHaric", ayarlarHaric);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task SatisPersoneliYetkileriniAtaAsync(NpgsqlConnection baglanti)
    {
        // Dashboard, Cari (görüntüle), Satış (tam), Kasa (tam), Tamir (tam), Rapor (görüntüle)
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE,
                   CASE WHEN s."SayfaKodu" IN ('SATIS', 'KASA', 'TAMIR') THEN TRUE ELSE FALSE END
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = @rolAdi
              AND s."SayfaKodu" IN ('DASHBOARD', 'CARI', 'SATIS', 'KASA', 'RAPOR', 'TAMIR', 'KUR')
            """, baglanti);
        komut.Parameters.AddWithValue("rolAdi", ErpVarsayilanRoller.SatisPersoneli);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task DepoPersoneliYetkileriniAtaAsync(NpgsqlConnection baglanti)
    {
        // Dashboard, Stok/Ürün/Alış (tam)
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE, TRUE
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = @rolAdi
              AND s."SayfaKodu" IN ('DASHBOARD', 'STOK', 'URUN', 'ALIS')
            """, baglanti);
        komut.Parameters.AddWithValue("rolAdi", ErpVarsayilanRoller.DepoPersoneli);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task MuhasebeYetkileriniAtaAsync(NpgsqlConnection baglanti)
    {
        // Cari/Kasa/Banka/Rapor tam; Alış/Satış/Tamir görüntüle
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "RolSayfaYetki" ("RolId", "SayfaId", "GorebilirMi", "DegistirebilirMi")
            SELECT r."Id", s."Id", TRUE,
                   CASE WHEN s."SayfaKodu" IN ('CARI', 'KASA', 'BANKA', 'RAPOR', 'KUR') THEN TRUE ELSE FALSE END
            FROM "Rol" r
            CROSS JOIN "Sayfa" s
            WHERE r."RolAdi" = @rolAdi
              AND s."SayfaKodu" IN ('DASHBOARD', 'CARI', 'KASA', 'BANKA', 'RAPOR', 'ALIS', 'SATIS', 'TAMIR', 'KUR')
            """, baglanti);
        komut.Parameters.AddWithValue("rolAdi", ErpVarsayilanRoller.Muhasebe);
        await komut.ExecuteNonQueryAsync();
    }
}
