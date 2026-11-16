using System.Security.Claims;
using Aurix.Application.DTOs;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.Helpers;
using Aurix.Infrastructure.Muhasebe;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public interface IMuhasebeEntegrasyonYonetimServisi
{
    Task<(MuhasebeEntegrasyonAyarDto? Ayar, string? Hata)> AyarGetirAsync(ClaimsPrincipal kullanici);

    Task<(MuhasebeEntegrasyonAyarDto? Ayar, string? Hata)> AyarGuncelleAsync(
        ClaimsPrincipal kullanici, MuhasebeEntegrasyonAyarGuncelleDto dto);

    Task<(SayfalamaYanit<MuhasebeGonderimKaydiDto>? Liste, string? Hata)> KuyrukListeleAsync(
        ClaimsPrincipal kullanici, MuhasebeGonderimFiltreDto filtre);

    Task<(MuhasebeGonderimKaydiDto? Kayit, string? Hata)> YenidenDeneAsync(
        ClaimsPrincipal kullanici, int kayitId);
}

public class MuhasebeEntegrasyonYonetimServisi : IMuhasebeEntegrasyonYonetimServisi
{
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IMuhasebeSaglayiciAdaptoruFabrikasi _adaptorFabrikasi;

    public MuhasebeEntegrasyonYonetimServisi(
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IMuhasebeSaglayiciAdaptoruFabrikasi adaptorFabrikasi)
    {
        _oturumBaglanti = oturumBaglanti;
        _adaptorFabrikasi = adaptorFabrikasi;
    }

    public async Task<(MuhasebeEntegrasyonAyarDto? Ayar, string? Hata)> AyarGetirAsync(ClaimsPrincipal kullanici)
    {
        try
        {
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);
            var mevcut = await KayitOkuAsync(baglanti) ?? await VarsayilanOlusturAsync(baglanti);
            return (mevcut, null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
    }

    public async Task<(MuhasebeEntegrasyonAyarDto? Ayar, string? Hata)> AyarGuncelleAsync(
        ClaimsPrincipal kullanici,
        MuhasebeEntegrasyonAyarGuncelleDto dto)
    {
        if (!MuhasebeSaglayicilari.GecerliMi(dto.Saglayici))
        {
            return (null, "Muhasebe sağlayıcısı geçersiz. Geçerli: Yok, Logo, Mikro, Parasut.");
        }

        try
        {
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);
            var mevcut = await KayitOkuAsync(baglanti) ?? await VarsayilanOlusturAsync(baglanti);

            var apiAnahtari = await GizliAlanGuncelleAsync(baglanti, mevcut.Id, "ApiAnahtari", dto.ApiAnahtari);
            var sifre = await GizliAlanGuncelleAsync(baglanti, mevcut.Id, "Sifre", dto.Sifre);

            await using var komut = new NpgsqlCommand(
                """
                UPDATE "MuhasebeEntegrasyonAyari"
                SET
                    "Saglayici" = @saglayici,
                    "AktifMi" = @aktifMi,
                    "OtomatikGonderimMi" = @otomatikGonderimMi,
                    "ApiUrl" = @apiUrl,
                    "KullaniciAdi" = @kullaniciAdi,
                    "FirmaKodu" = @firmaKodu,
                    "EkBilgi" = @ekBilgi,
                    "ApiAnahtari" = @apiAnahtari,
                    "Sifre" = @sifre,
                    "GuncellemeTarihi" = @guncellemeTarihi
                WHERE "Id" = @id
                """, baglanti);

            komut.Parameters.AddWithValue("id", mevcut.Id);
            komut.Parameters.AddWithValue("saglayici", dto.Saglayici.Trim());
            komut.Parameters.AddWithValue("aktifMi", dto.AktifMi);
            komut.Parameters.AddWithValue("otomatikGonderimMi", dto.OtomatikGonderimMi);
            komut.Parameters.AddWithValue("apiUrl", Temizle(dto.ApiUrl));
            komut.Parameters.AddWithValue("kullaniciAdi", Temizle(dto.KullaniciAdi));
            komut.Parameters.AddWithValue("firmaKodu", Temizle(dto.FirmaKodu));
            komut.Parameters.AddWithValue("ekBilgi", Temizle(dto.EkBilgi));
            komut.Parameters.AddWithValue("apiAnahtari", apiAnahtari);
            komut.Parameters.AddWithValue("sifre", sifre);
            komut.Parameters.AddWithValue("guncellemeTarihi", DateTime.UtcNow);

            await komut.ExecuteNonQueryAsync();
            return (await KayitOkuAsync(baglanti), null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
    }

    public async Task<(SayfalamaYanit<MuhasebeGonderimKaydiDto>? Liste, string? Hata)> KuyrukListeleAsync(
        ClaimsPrincipal kullanici,
        MuhasebeGonderimFiltreDto filtre)
    {
        try
        {
            var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);
            await KuyrukTablosunuGarantiEtAsync(baglanti);

            var (sayfa, sayfaBoyutu) = Aurix.Application.Helpers.SayfalamaYardimcisi.NormalizeEt(
                filtre.Sayfa, filtre.SayfaBoyutu);
            var durum = string.IsNullOrWhiteSpace(filtre.Durum) ? null : filtre.Durum.Trim();

            await using var sayimKomut = new NpgsqlCommand(
                """
                SELECT COUNT(*) FROM "MuhasebeGonderimKaydi"
                WHERE "FirmaId" = @firmaId AND (@durum::varchar IS NULL OR "Durum" = @durum)
                """, baglanti);
            sayimKomut.Parameters.AddWithValue("firmaId", firmaId);
            sayimKomut.Parameters.AddWithValue("durum", (object?)durum ?? DBNull.Value);
            var toplam = Convert.ToInt32(await sayimKomut.ExecuteScalarAsync());

            await using var listeKomut = new NpgsqlCommand(
                """
                SELECT k."Id", k."HareketTipi", k."HareketId", k."Durum", k."DenemeSayisi",
                       k."HataMesaji", k."DisKayitId", k."OlusturmaTarihi", k."SonDenemeTarihi",
                       CASE WHEN k."HareketTipi" = 'Satis' THEN s."SatisNo" ELSE a."AlisNo" END AS "HareketNo"
                FROM "MuhasebeGonderimKaydi" k
                LEFT JOIN "Satis" s ON k."HareketTipi" = 'Satis' AND s."Id" = k."HareketId"
                LEFT JOIN "Alis" a ON k."HareketTipi" = 'Alis' AND a."Id" = k."HareketId"
                WHERE k."FirmaId" = @firmaId AND (@durum::varchar IS NULL OR k."Durum" = @durum)
                ORDER BY k."OlusturmaTarihi" DESC, k."Id" DESC
                LIMIT @limit OFFSET @offset
                """, baglanti);
            listeKomut.Parameters.AddWithValue("firmaId", firmaId);
            listeKomut.Parameters.AddWithValue("durum", (object?)durum ?? DBNull.Value);
            listeKomut.Parameters.AddWithValue("limit", sayfaBoyutu);
            listeKomut.Parameters.AddWithValue("offset", (sayfa - 1) * sayfaBoyutu);

            var veriler = new List<MuhasebeGonderimKaydiDto>();
            await using var okuyucu = await listeKomut.ExecuteReaderAsync();
            while (await okuyucu.ReadAsync())
            {
                veriler.Add(new MuhasebeGonderimKaydiDto
                {
                    Id = okuyucu.GetInt32(0),
                    HareketTipi = okuyucu.GetString(1),
                    HareketId = okuyucu.GetInt32(2),
                    Durum = okuyucu.GetString(3),
                    DenemeSayisi = okuyucu.GetInt32(4),
                    HataMesaji = okuyucu.GetString(5),
                    DisKayitId = okuyucu.IsDBNull(6) ? null : okuyucu.GetString(6),
                    OlusturmaTarihi = okuyucu.GetDateTime(7),
                    SonDenemeTarihi = okuyucu.IsDBNull(8) ? null : okuyucu.GetDateTime(8),
                    HareketNo = okuyucu.IsDBNull(9) ? null : okuyucu.GetString(9)
                });
            }

            return (Aurix.Application.Helpers.SayfalamaYardimcisi.Olustur(veriler, toplam, sayfa, sayfaBoyutu), null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
    }

    public async Task<(MuhasebeGonderimKaydiDto? Kayit, string? Hata)> YenidenDeneAsync(
        ClaimsPrincipal kullanici,
        int kayitId)
    {
        try
        {
            var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
            await using var baglanti = await _oturumBaglanti.AcAsync(kullanici);
            await TabloyuGarantiEtAsync(baglanti);
            await KuyrukTablosunuGarantiEtAsync(baglanti);

            var ayarDto = await KayitOkuAsync(baglanti);
            if (ayarDto is null || ayarDto.Saglayici == MuhasebeSaglayicilari.Yok)
            {
                return (null, "Muhasebe entegrasyonu yapılandırılmamış.");
            }

            var (hareketTipi, hareketId) = await KuyrukKaydiHareketBilgisiAsync(baglanti, firmaId, kayitId);
            if (hareketTipi is null)
            {
                return (null, "Gönderim kaydı bulunamadı.");
            }

            var ayarCozulmus = await AyarCozulmusAlAsync(baglanti);
            var veri = await HareketVerisiOkuAsync(baglanti, firmaId, hareketTipi, hareketId);
            if (veri is null)
            {
                return (null, "Hareket bulunamadı veya silinmiş.");
            }

            var adaptor = _adaptorFabrikasi.Al(ayarDto.Saglayici);
            var sonuc = await adaptor.GonderAsync(ayarCozulmus, veri, CancellationToken.None);

            await using var guncelleKomut = new NpgsqlCommand(
                """
                UPDATE "MuhasebeGonderimKaydi"
                SET "Durum" = @durum, "HataMesaji" = @hataMesaji, "DisKayitId" = @disKayitId,
                    "DenemeSayisi" = "DenemeSayisi" + 1, "SonDenemeTarihi" = @sonDenemeTarihi
                WHERE "Id" = @id AND "FirmaId" = @firmaId
                """, baglanti);
            guncelleKomut.Parameters.AddWithValue("id", kayitId);
            guncelleKomut.Parameters.AddWithValue("firmaId", firmaId);
            guncelleKomut.Parameters.AddWithValue("durum", sonuc.Durum);
            guncelleKomut.Parameters.AddWithValue("hataMesaji", sonuc.HataMesaji ?? string.Empty);
            guncelleKomut.Parameters.AddWithValue("disKayitId", (object?)sonuc.DisKayitId ?? DBNull.Value);
            guncelleKomut.Parameters.AddWithValue("sonDenemeTarihi", DateTime.UtcNow);
            await guncelleKomut.ExecuteNonQueryAsync();

            var (_, guncellenen) = await KuyrukKaydiOkuAsync(baglanti, firmaId, kayitId);
            return (guncellenen, null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return (null, ex.Message);
        }
    }

    /// <summary>null → mevcut şifreli değeri korur, "" → siler, dolu → şifreleyip günceller.</summary>
    private static async Task<string> GizliAlanGuncelleAsync(
        NpgsqlConnection baglanti, int id, string alan, string? yeniDeger)
    {
        if (yeniDeger is null)
        {
            await using var komut = new NpgsqlCommand(
                $"""SELECT "{alan}" FROM "MuhasebeEntegrasyonAyari" WHERE "Id" = @id""", baglanti);
            komut.Parameters.AddWithValue("id", id);
            return (string?)await komut.ExecuteScalarAsync() ?? string.Empty;
        }

        return string.IsNullOrWhiteSpace(yeniDeger)
            ? string.Empty
            : BaglantiSifrelemeYardimcisi.Sifrele(yeniDeger.Trim());
    }

    private async Task<MuhasebeEntegrasyonAyarCozulmus> AyarCozulmusAlAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "Saglayici", "ApiUrl", "KullaniciAdi", "Sifre", "ApiAnahtari", "FirmaKodu", "EkBilgi"
            FROM "MuhasebeEntegrasyonAyari" ORDER BY "Id" LIMIT 1
            """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        await okuyucu.ReadAsync();

        return new MuhasebeEntegrasyonAyarCozulmus
        {
            Saglayici = okuyucu.GetString(0),
            ApiUrl = okuyucu.GetString(1),
            KullaniciAdi = okuyucu.GetString(2),
            Sifre = CozGuvenli(okuyucu.GetString(3)),
            ApiAnahtari = CozGuvenli(okuyucu.GetString(4)),
            FirmaKodu = okuyucu.GetString(5),
            EkBilgi = okuyucu.GetString(6)
        };
    }

    private static string CozGuvenli(string deger) =>
        string.IsNullOrWhiteSpace(deger) ? string.Empty : BaglantiSifrelemeYardimcisi.Coz(deger);

    private static async Task<(string? HareketTipi, int HareketId)> KuyrukKaydiHareketBilgisiAsync(
        NpgsqlConnection baglanti, int firmaId, int kayitId)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "HareketTipi", "HareketId" FROM "MuhasebeGonderimKaydi"
            WHERE "Id" = @id AND "FirmaId" = @firmaId
            """, baglanti);
        komut.Parameters.AddWithValue("id", kayitId);
        komut.Parameters.AddWithValue("firmaId", firmaId);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return (null, 0);
        }

        return (okuyucu.GetString(0), okuyucu.GetInt32(1));
    }

    private static async Task<(string? HareketTipi, MuhasebeGonderimKaydiDto? Dto)> KuyrukKaydiOkuAsync(
        NpgsqlConnection baglanti, int firmaId, int kayitId)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT k."Id", k."HareketTipi", k."HareketId", k."Durum", k."DenemeSayisi",
                   k."HataMesaji", k."DisKayitId", k."OlusturmaTarihi", k."SonDenemeTarihi",
                   CASE WHEN k."HareketTipi" = 'Satis' THEN s."SatisNo" ELSE a."AlisNo" END AS "HareketNo"
            FROM "MuhasebeGonderimKaydi" k
            LEFT JOIN "Satis" s ON k."HareketTipi" = 'Satis' AND s."Id" = k."HareketId"
            LEFT JOIN "Alis" a ON k."HareketTipi" = 'Alis' AND a."Id" = k."HareketId"
            WHERE k."Id" = @id AND k."FirmaId" = @firmaId
            """, baglanti);
        komut.Parameters.AddWithValue("id", kayitId);
        komut.Parameters.AddWithValue("firmaId", firmaId);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return (null, null);
        }

        var dto = new MuhasebeGonderimKaydiDto
        {
            Id = okuyucu.GetInt32(0),
            HareketTipi = okuyucu.GetString(1),
            HareketId = okuyucu.GetInt32(2),
            Durum = okuyucu.GetString(3),
            DenemeSayisi = okuyucu.GetInt32(4),
            HataMesaji = okuyucu.GetString(5),
            DisKayitId = okuyucu.IsDBNull(6) ? null : okuyucu.GetString(6),
            OlusturmaTarihi = okuyucu.GetDateTime(7),
            SonDenemeTarihi = okuyucu.IsDBNull(8) ? null : okuyucu.GetDateTime(8),
            HareketNo = okuyucu.IsDBNull(9) ? null : okuyucu.GetString(9)
        };
        return (dto.HareketTipi, dto);
    }

    internal static async Task<MuhasebeHareketVerisi?> HareketVerisiOkuAsync(
        NpgsqlConnection baglanti, int firmaId, string hareketTipi, int hareketId)
    {
        if (hareketTipi == MuhasebeHareketTipleri.Satis)
        {
            await using var basKomut = new NpgsqlCommand(
                """
                SELECT s."SatisNo", s."SatisTarihi", COALESCE(c."Unvan", 'Perakende'), s."ParaBirimi", s."GenelToplam"
                FROM "Satis" s LEFT JOIN "Cari" c ON c."Id" = s."CariId"
                WHERE s."Id" = @id AND s."FirmaId" = @firmaId
                """, baglanti);
            basKomut.Parameters.AddWithValue("id", hareketId);
            basKomut.Parameters.AddWithValue("firmaId", firmaId);
            await using var basOkuyucu = await basKomut.ExecuteReaderAsync();
            if (!await basOkuyucu.ReadAsync())
            {
                return null;
            }

            var basSatisNo = basOkuyucu.GetString(0);
            var basTarih = basOkuyucu.GetDateTime(1);
            var basCariAdi = basOkuyucu.GetString(2);
            var basParaBirimi = basOkuyucu.GetString(3);
            var basGenelToplam = basOkuyucu.GetDecimal(4);
            await basOkuyucu.CloseAsync();

            await using var kalemKomut = new NpgsqlCommand(
                """
                SELECT COALESCE(u."UrunAdi", 'Kalem'), k."Miktar", k."BirimFiyat", k."SatirToplami"
                FROM "SatisKalem" k LEFT JOIN "Urun" u ON u."Id" = k."UrunId"
                WHERE k."SatisId" = @id ORDER BY k."SiraNo"
                """, baglanti);
            kalemKomut.Parameters.AddWithValue("id", hareketId);
            var kalemler = await KalemleriOkuAsync(kalemKomut);

            return new MuhasebeHareketVerisi
            {
                HareketTipi = MuhasebeHareketTipleri.Satis,
                HareketNo = basSatisNo,
                Tarih = basTarih,
                CariAdi = basCariAdi,
                ParaBirimi = basParaBirimi,
                GenelToplam = basGenelToplam,
                Kalemler = kalemler
            };
        }

        await using var alisBasKomut = new NpgsqlCommand(
            """
            SELECT a."AlisNo", a."AlisTarihi", COALESCE(c."Unvan", 'Tedarikçi'), a."ParaBirimi", a."GenelToplam"
            FROM "Alis" a LEFT JOIN "Cari" c ON c."Id" = a."CariId"
            WHERE a."Id" = @id AND a."FirmaId" = @firmaId
            """, baglanti);
        alisBasKomut.Parameters.AddWithValue("id", hareketId);
        alisBasKomut.Parameters.AddWithValue("firmaId", firmaId);
        await using var alisOkuyucu = await alisBasKomut.ExecuteReaderAsync();
        if (!await alisOkuyucu.ReadAsync())
        {
            return null;
        }

        var alisNo = alisOkuyucu.GetString(0);
        var alisTarih = alisOkuyucu.GetDateTime(1);
        var alisCariAdi = alisOkuyucu.GetString(2);
        var alisParaBirimi = alisOkuyucu.GetString(3);
        var alisGenelToplam = alisOkuyucu.GetDecimal(4);
        await alisOkuyucu.CloseAsync();

        await using var alisKalemKomut = new NpgsqlCommand(
            """
            SELECT COALESCE(u."UrunAdi", 'Kalem'), k."Miktar", k."BirimFiyat", k."SatirToplami"
            FROM "AlisKalem" k LEFT JOIN "Urun" u ON u."Id" = k."UrunId"
            WHERE k."AlisId" = @id ORDER BY k."SiraNo"
            """, baglanti);
        alisKalemKomut.Parameters.AddWithValue("id", hareketId);
        var alisKalemler = await KalemleriOkuAsync(alisKalemKomut);

        return new MuhasebeHareketVerisi
        {
            HareketTipi = MuhasebeHareketTipleri.Alis,
            HareketNo = alisNo,
            Tarih = alisTarih,
            CariAdi = alisCariAdi,
            ParaBirimi = alisParaBirimi,
            GenelToplam = alisGenelToplam,
            Kalemler = alisKalemler
        };
    }

    private static async Task<IReadOnlyList<MuhasebeHareketKalemi>> KalemleriOkuAsync(NpgsqlCommand komut)
    {
        var liste = new List<MuhasebeHareketKalemi>();
        await using var okuyucu = await komut.ExecuteReaderAsync();
        while (await okuyucu.ReadAsync())
        {
            liste.Add(new MuhasebeHareketKalemi
            {
                UrunAdi = okuyucu.GetString(0),
                Miktar = okuyucu.GetDecimal(1),
                BirimFiyat = okuyucu.GetDecimal(2),
                SatirToplami = okuyucu.GetDecimal(3)
            });
        }

        return liste;
    }

    private static async Task TabloyuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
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
                "GuncellemeTarihi" TIMESTAMP NULL
            );
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task KuyrukTablosunuGarantiEtAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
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
                "SonDenemeTarihi" TIMESTAMP NULL
            );
            """, baglanti);
        await komut.ExecuteNonQueryAsync();
    }

    private static async Task<MuhasebeEntegrasyonAyarDto> VarsayilanOlusturAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            INSERT INTO "MuhasebeEntegrasyonAyari" ("Saglayici", "OlusturmaTarihi")
            VALUES ('Yok', @olusturma)
            RETURNING
                "Id", "Saglayici", "AktifMi", "OtomatikGonderimMi", "ApiUrl", "KullaniciAdi", "FirmaKodu",
                "ApiAnahtari", "Sifre", "OlusturmaTarihi", "GuncellemeTarihi"
            """, baglanti);
        komut.Parameters.AddWithValue("olusturma", DateTime.UtcNow);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        await okuyucu.ReadAsync();
        return OkuyucudanDto(okuyucu);
    }

    private static async Task<MuhasebeEntegrasyonAyarDto?> KayitOkuAsync(NpgsqlConnection baglanti)
    {
        await using var komut = new NpgsqlCommand(
            """
            SELECT "Id", "Saglayici", "AktifMi", "OtomatikGonderimMi", "ApiUrl", "KullaniciAdi", "FirmaKodu",
                   "ApiAnahtari", "Sifre", "OlusturmaTarihi", "GuncellemeTarihi"
            FROM "MuhasebeEntegrasyonAyari" ORDER BY "Id" LIMIT 1
            """, baglanti);
        await using var okuyucu = await komut.ExecuteReaderAsync();
        if (!await okuyucu.ReadAsync())
        {
            return null;
        }

        return OkuyucudanDto(okuyucu);
    }

    private static MuhasebeEntegrasyonAyarDto OkuyucudanDto(NpgsqlDataReader okuyucu) => new()
    {
        Id = okuyucu.GetInt32(0),
        Saglayici = okuyucu.GetString(1),
        AktifMi = okuyucu.GetBoolean(2),
        OtomatikGonderimMi = okuyucu.GetBoolean(3),
        ApiUrl = okuyucu.GetString(4),
        KullaniciAdi = okuyucu.GetString(5),
        FirmaKodu = okuyucu.GetString(6),
        ApiAnahtariTanimliMi = !okuyucu.IsDBNull(7) && !string.IsNullOrWhiteSpace(okuyucu.GetString(7)),
        SifreTanimliMi = !okuyucu.IsDBNull(8) && !string.IsNullOrWhiteSpace(okuyucu.GetString(8)),
        OlusturmaTarihi = okuyucu.GetDateTime(9),
        GuncellemeTarihi = okuyucu.IsDBNull(10) ? null : okuyucu.GetDateTime(10)
    };

    private static string Temizle(string? deger) => deger?.Trim() ?? string.Empty;
}
