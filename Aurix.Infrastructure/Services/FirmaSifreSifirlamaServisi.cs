using System.Security.Cryptography;
using System.Text;
using Aurix.Application.Interfaces;
using Aurix.Application.Options;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public interface IFirmaSifreSifirlamaServisi
{
    /// <summary>Kullanıcı bulunsun ya da bulunmasın aynı sonucu döner (kullanıcı keşfini engeller).</summary>
    Task TalepEtAsync(string altAlanAdi, string email, CancellationToken ct = default);

    /// <summary>Null: başarılı; aksi halde kullanıcıya gösterilecek hata mesajı.</summary>
    Task<string?> SifirlaAsync(string altAlanAdi, string token, string yeniSifre, CancellationToken ct = default);
}

public sealed class FirmaSifreSifirlamaServisi : IFirmaSifreSifirlamaServisi
{
    private static readonly TimeSpan GecerlilikSuresi = TimeSpan.FromMinutes(30);
    private const string GecersizMesaj = "Sıfırlama bağlantısı geçersiz veya süresi dolmuş.";

    private readonly IFirmaBulmaServisi _firmaBulma;
    private readonly IFirmaDatabaseBaglantiServisi _baglantiServisi;
    private readonly IEpostaGondericiServisi _eposta;
    private readonly EpostaAyarlari _ayarlar;
    private readonly ILogger<FirmaSifreSifirlamaServisi> _logger;

    public FirmaSifreSifirlamaServisi(
        IFirmaBulmaServisi firmaBulma,
        IFirmaDatabaseBaglantiServisi baglantiServisi,
        IEpostaGondericiServisi eposta,
        IOptions<EpostaAyarlari> ayarlar,
        ILogger<FirmaSifreSifirlamaServisi> logger)
    {
        _firmaBulma = firmaBulma;
        _baglantiServisi = baglantiServisi;
        _eposta = eposta;
        _ayarlar = ayarlar.Value;
        _logger = logger;
    }

    public async Task TalepEtAsync(string altAlanAdi, string email, CancellationToken ct = default)
    {
        try
        {
            var firma = await _firmaBulma.AltAlanAdinaGoreBulAsync(altAlanAdi.Trim().ToLowerInvariant());
            if (firma is null || !firma.AktifMi || string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
            {
                return;
            }

            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            int kullaniciId;
            string adSoyad;
            string gercekEmail;
            await using (var komut = new NpgsqlCommand(
                """SELECT "Id", "AdSoyad", "Email" FROM "Kullanici" WHERE LOWER("Email") = LOWER(@email) AND "AktifMi" = TRUE LIMIT 1""",
                baglanti))
            {
                komut.Parameters.AddWithValue("email", email.Trim());
                await using var okuyucu = await komut.ExecuteReaderAsync(ct);
                if (!await okuyucu.ReadAsync(ct))
                {
                    return;
                }

                kullaniciId = okuyucu.GetInt32(0);
                adSoyad = okuyucu.GetString(1);
                gercekEmail = okuyucu.GetString(2);
            }

            var ham = Base64Url(RandomNumberGenerator.GetBytes(32));
            await using (var eski = new NpgsqlCommand(
                """UPDATE "SifreSifirlamaToken" SET "KullanildiMi" = TRUE WHERE "KullaniciId" = @id AND "KullanildiMi" = FALSE""",
                baglanti))
            {
                eski.Parameters.AddWithValue("id", kullaniciId);
                await eski.ExecuteNonQueryAsync(ct);
            }

            await using (var ekle = new NpgsqlCommand(
                """
                INSERT INTO "SifreSifirlamaToken" ("KullaniciId", "TokenHash", "SonKullanmaTarihi")
                VALUES (@id, @hash, @son)
                """, baglanti))
            {
                ekle.Parameters.AddWithValue("id", kullaniciId);
                ekle.Parameters.AddWithValue("hash", Hashle(ham));
                ekle.Parameters.AddWithValue("son", DateTime.UtcNow.Add(GecerlilikSuresi));
                await ekle.ExecuteNonQueryAsync(ct);
            }

            var temel = _ayarlar.UygulamaUrl.TrimEnd('/');
            var baglantiMetni =
                $"{temel}/sifre-sifirla?alt={Uri.EscapeDataString(altAlanAdi.Trim().ToLowerInvariant())}&token={ham}";
            var govde =
                $"Merhaba {adSoyad},\n\nAurix hesabınız için şifre sıfırlama talebi aldık. " +
                $"Yeni şifre belirlemek için aşağıdaki bağlantıyı kullanın (30 dakika geçerlidir):\n\n{baglantiMetni}\n\n" +
                "Bu talebi siz yapmadıysanız bu e-postayı yok sayabilirsiniz; şifreniz değişmez.";
            await _eposta.GonderAsync(gercekEmail, "Aurix şifre sıfırlama", govde, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Kullanıcı keşfini önlemek için hata dışarı sızdırılmaz; yalnız loglanır.
            _logger.LogError(ex, "Şifre sıfırlama talebi işlenemedi.");
        }
    }

    public async Task<string?> SifirlaAsync(string altAlanAdi, string token, string yeniSifre, CancellationToken ct = default)
    {
        var politika = SifreYardimcisi.PolitikaKontrolEt(yeniSifre);
        if (politika is not null)
        {
            return politika;
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            return GecersizMesaj;
        }

        try
        {
            var firma = await _firmaBulma.AltAlanAdinaGoreBulAsync(altAlanAdi.Trim().ToLowerInvariant());
            if (firma is null || !firma.AktifMi || string.IsNullOrWhiteSpace(firma.SifreliBaglantiBilgisi))
            {
                return GecersizMesaj;
            }

            await using var baglanti = await _baglantiServisi.AcAsync(firma.SifreliBaglantiBilgisi);
            await KullaniciGirisGuvenlikSema.GarantiEtAsync(baglanti);
            await using var islem = await baglanti.BeginTransactionAsync(ct);

            int kullaniciId;
            await using (var komut = new NpgsqlCommand(
                """
                SELECT t."KullaniciId" FROM "SifreSifirlamaToken" t
                JOIN "Kullanici" k ON k."Id" = t."KullaniciId" AND k."AktifMi" = TRUE
                WHERE t."TokenHash" = @hash AND t."KullanildiMi" = FALSE AND t."SonKullanmaTarihi" > @simdi
                FOR UPDATE OF t
                """, baglanti, islem))
            {
                komut.Parameters.AddWithValue("hash", Hashle(token.Trim()));
                komut.Parameters.AddWithValue("simdi", DateTime.UtcNow);
                await using var okuyucu = await komut.ExecuteReaderAsync(ct);
                if (!await okuyucu.ReadAsync(ct))
                {
                    return GecersizMesaj;
                }

                kullaniciId = okuyucu.GetInt32(0);
            }

            await using (var guncelle = new NpgsqlCommand(
                """
                UPDATE "Kullanici" SET "SifreHash" = @hash,
                       "BasarisizGirisSayisi" = 0, "SonBasarisizGirisTarihi" = NULL, "KilitBitisTarihi" = NULL
                WHERE "Id" = @id
                """, baglanti, islem))
            {
                guncelle.Parameters.AddWithValue("hash", SifreYardimcisi.Hashle(yeniSifre));
                guncelle.Parameters.AddWithValue("id", kullaniciId);
                await guncelle.ExecuteNonQueryAsync(ct);
            }

            await using (var kapat = new NpgsqlCommand(
                """UPDATE "SifreSifirlamaToken" SET "KullanildiMi" = TRUE WHERE "KullaniciId" = @id AND "KullanildiMi" = FALSE""",
                baglanti, islem))
            {
                kapat.Parameters.AddWithValue("id", kullaniciId);
                await kapat.ExecuteNonQueryAsync(ct);
            }

            await islem.CommitAsync(ct);
            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Şifre sıfırlama tamamlanamadı.");
            return GecersizMesaj;
        }
    }

    private static string Base64Url(byte[] b) =>
        Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string Hashle(string ham) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ham)));
}
