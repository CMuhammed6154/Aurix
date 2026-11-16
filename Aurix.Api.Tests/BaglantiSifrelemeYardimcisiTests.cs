using System.Security.Cryptography;
using System.Text;
using Aurix.Infrastructure.Helpers;
using Microsoft.Extensions.Configuration;

namespace Aurix.Api.Tests;

/// <summary>
/// C-22: Bağlantı dizesi şifreleme — PBKDF2 + AES-256-GCM (yeni format) ve eski SHA256+AES-CBC
/// formatının geriye dönük çözülebilirliği. Statik anahtar durumu paylaşıldığından her test
/// kendi Yapilandir çağrısını yapar (sıra bağımsızlığı için).
/// </summary>
public class BaglantiSifrelemeYardimcisiTests
{
    private static IConfiguration ConfigOlustur(string anahtar) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Sifreleme:BaglantiAnahtari"] = anahtar
            })
            .Build();

    /// <summary>Üretim kodundan artık kaldırılan eski (SHA256 anahtar + AES-CBC, önek yok) formatı
    /// yalnızca test amaçlı yeniden üretir — geriye dönük çözme senaryosunu doğrulamak için.</summary>
    private static string EskiFormatlaSifrele(string anahtarMetin, string duzMetin)
    {
        var anahtar = SHA256.HashData(Encoding.UTF8.GetBytes(anahtarMetin));
        var iv = RandomNumberGenerator.GetBytes(16);
        using var aes = Aes.Create();
        aes.Key = anahtar;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var sifreleyici = aes.CreateEncryptor();
        var duzBaytlar = Encoding.UTF8.GetBytes(duzMetin);
        var sifreliBaytlar = sifreleyici.TransformFinalBlock(duzBaytlar, 0, duzBaytlar.Length);

        var sonuc = new byte[iv.Length + sifreliBaytlar.Length];
        Buffer.BlockCopy(iv, 0, sonuc, 0, iv.Length);
        Buffer.BlockCopy(sifreliBaytlar, 0, sonuc, iv.Length, sifreliBaytlar.Length);
        return Convert.ToBase64String(sonuc);
    }

    [Fact]
    public void Sifrele_yeni_format_oneki_ile_baslar()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("gizli-anahtar-123456789012345678901234"));
        var sifreli = BaglantiSifrelemeYardimcisi.Sifrele("Host=db;Password=gizli");

        Assert.StartsWith("AGCM1:", sifreli, StringComparison.Ordinal);
        Assert.True(BaglantiSifrelemeYardimcisi.YeniFormatMi(sifreli));
    }

    [Fact]
    public void Sifrele_Coz_round_trip_dogru_metni_doner()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("round-trip-anahtari-aaaaaaaaaaaaaaaaaaaa"));
        const string duz = "Host=127.0.0.1;Database=aurix_firma_1;Username=aurix;Password=Çok$Gizli!123";

        var sifreli = BaglantiSifrelemeYardimcisi.Sifrele(duz);
        var cozulen = BaglantiSifrelemeYardimcisi.Coz(sifreli);

        Assert.Equal(duz, cozulen);
    }

    [Fact]
    public void Ayni_metin_iki_kez_sifrelenince_farkli_ciphertext_uretir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("salt-testi-anahtari-bbbbbbbbbbbbbbbbbbbb"));
        const string duz = "Host=db;Password=ayni-metin";

        var s1 = BaglantiSifrelemeYardimcisi.Sifrele(duz);
        var s2 = BaglantiSifrelemeYardimcisi.Sifrele(duz);

        // Rastgele salt + nonce: aynı düz metin her seferinde farklı ciphertext üretmeli.
        Assert.NotEqual(s1, s2);
        Assert.Equal(duz, BaglantiSifrelemeYardimcisi.Coz(s1));
        Assert.Equal(duz, BaglantiSifrelemeYardimcisi.Coz(s2));
    }

    [Fact]
    public void Eski_format_hala_cozulebilir_geriye_donuk_uyumluluk()
    {
        const string anahtar = "eski-format-anahtari-cccccccccccccccccccc";
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur(anahtar));
        const string duz = "Host=legacy-db;Password=eski-kayit";

        var eskiSifreli = EskiFormatlaSifrele(anahtar, duz);
        Assert.False(BaglantiSifrelemeYardimcisi.YeniFormatMi(eskiSifreli));

        var cozulen = BaglantiSifrelemeYardimcisi.Coz(eskiSifreli);
        Assert.Equal(duz, cozulen);
    }

    [Fact]
    public void YenidenSifrele_eski_kaydi_yeni_formata_tasir_ve_degeri_korur()
    {
        const string anahtar = "tasima-anahtari-dddddddddddddddddddddddddd";
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur(anahtar));
        const string duz = "Host=migrate-db;Password=tasinacak-kayit";

        var eskiSifreli = EskiFormatlaSifrele(anahtar, duz);
        var yeniSifreli = BaglantiSifrelemeYardimcisi.YenidenSifrele(eskiSifreli);

        Assert.True(BaglantiSifrelemeYardimcisi.YeniFormatMi(yeniSifreli));
        Assert.NotEqual(eskiSifreli, yeniSifreli);
        Assert.Equal(duz, BaglantiSifrelemeYardimcisi.Coz(yeniSifreli));
    }

    [Fact]
    public void Yanlis_anahtarla_cozme_yeni_format_hata_firlatir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("dogru-anahtar-eeeeeeeeeeeeeeeeeeeeeeeeee"));
        var sifreli = BaglantiSifrelemeYardimcisi.Sifrele("Host=db;Password=gizli");

        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("yanlis-anahtar-ffffffffffffffffffffffffff"));
        var ex = Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(sifreli));
        Assert.DoesNotContain("gizli", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Yanlis_anahtarla_cozme_eski_format_hata_firlatir()
    {
        var eskiSifreli = EskiFormatlaSifrele("dogru-eski-anahtar-gggggggggggggggggggg", "Host=db;Password=gizli");

        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("yanlis-eski-anahtar-hhhhhhhhhhhhhhhhhhhh"));
        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(eskiSifreli));
    }

    [Fact]
    public void Degistirilmis_ciphertext_butunluk_hatasi_verir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("butunluk-anahtari-iiiiiiiiiiiiiiiiiiiiii"));
        var sifreli = BaglantiSifrelemeYardimcisi.Sifrele("Host=db;Password=gizli-deger");

        var govde = sifreli["AGCM1:".Length..];
        var paket = Convert.FromBase64String(govde);
        // Ciphertext bölgesindeki (salt+nonce+tag sonrası) bir baytı kurcala.
        paket[^1] ^= 0xFF;
        var kurcalanmis = "AGCM1:" + Convert.ToBase64String(paket);

        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(kurcalanmis));
    }

    [Fact]
    public void Degistirilmis_etiket_butunluk_hatasi_verir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("etiket-anahtari-jjjjjjjjjjjjjjjjjjjjjjjj"));
        var sifreli = BaglantiSifrelemeYardimcisi.Sifrele("Host=db;Password=gizli-deger");

        var govde = sifreli["AGCM1:".Length..];
        var paket = Convert.FromBase64String(govde);
        // Salt(16)+Nonce(12) sonrası ilk bayt, kimlik doğrulama etiketinin içindedir.
        paket[28] ^= 0xFF;
        var kurcalanmis = "AGCM1:" + Convert.ToBase64String(paket);

        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(kurcalanmis));
    }

    [Fact]
    public void Bozuk_base64_hata_firlatir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("bozuk-base64-anahtari-kkkkkkkkkkkkkkkkk"));
        Assert.Throws<InvalidOperationException>(
            () => BaglantiSifrelemeYardimcisi.Coz("AGCM1:bu-gecerli-bir-base64-degil-%%%"));
    }

    [Fact]
    public void Cok_kisa_yeni_format_paket_hata_firlatir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("kisa-paket-anahtari-llllllllllllllllllll"));
        var kisaPaket = "AGCM1:" + Convert.ToBase64String(new byte[10]);
        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(kisaPaket));
    }

    [Fact]
    public void Cok_kisa_eski_format_paket_hata_firlatir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("kisa-eski-anahtari-mmmmmmmmmmmmmmmmmmm"));
        var kisaPaket = Convert.ToBase64String(new byte[5]);
        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(kisaPaket));
    }

    [Fact]
    public void Bos_metin_cozme_hata_firlatir()
    {
        BaglantiSifrelemeYardimcisi.Yapilandir(ConfigOlustur("bos-metin-anahtari-nnnnnnnnnnnnnnnnnnnn"));
        Assert.Throws<InvalidOperationException>(() => BaglantiSifrelemeYardimcisi.Coz(""));
    }

    [Fact]
    public void YeniFormatMi_null_ve_bos_icin_false_doner()
    {
        Assert.False(BaglantiSifrelemeYardimcisi.YeniFormatMi(null));
        Assert.False(BaglantiSifrelemeYardimcisi.YeniFormatMi(""));
        Assert.False(BaglantiSifrelemeYardimcisi.YeniFormatMi("rastgele-metin"));
    }
}
