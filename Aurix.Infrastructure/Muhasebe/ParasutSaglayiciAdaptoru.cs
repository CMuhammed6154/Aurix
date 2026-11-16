using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Aurix.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Aurix.Infrastructure.Muhasebe;

/// <summary>
/// Paraşüt (bulut, herkese açık REST API — https://api.parasut.com) entegrasyonu.
/// OAuth2 "password" grant ile erişim token'ı alınır, ardından satış/alış hareketi
/// Paraşüt'e fatura (sales_invoices / purchase_bills) olarak gönderilir.
///
/// Basitleştirme (v1): hareketin tüm kalemleri tek bir fatura satırında toplanır
/// (ürün bazlı eşleştirme yapılmaz); karşı taraf (cari) adıyla eşleştirilir, yoksa
/// Paraşüt'te otomatik oluşturulur. Gerçek bir Paraşüt hesabıyla (sandbox/üretim)
/// doğrulanmadan üretimde güvenilmemelidir — kimlik bilgileri (Client Id/Secret,
/// kullanıcı adı/şifre, firma kodu=company id) Ayarlar sayfasından girilir.
/// </summary>
public sealed class ParasutSaglayiciAdaptoru : IMuhasebeSaglayiciAdaptoru
{
    private const string VarsayilanApiUrl = "https://api.parasut.com";
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<ParasutSaglayiciAdaptoru> _log;

    public ParasutSaglayiciAdaptoru(IHttpClientFactory httpFactory, ILogger<ParasutSaglayiciAdaptoru> log)
    {
        _httpFactory = httpFactory;
        _log = log;
    }

    public string Saglayici => MuhasebeSaglayicilari.Parasut;

    public async Task<MuhasebeGonderimSonucu> GonderAsync(
        MuhasebeEntegrasyonAyarCozulmus ayar,
        MuhasebeHareketVerisi veri,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(ayar.FirmaKodu))
        {
            return MuhasebeGonderimSonucu.HataSonucu(
                "Paraşüt firma kodu (company id) tanımlı değil. Ayarlar sayfasından girin.");
        }

        var baseUrl = string.IsNullOrWhiteSpace(ayar.ApiUrl) ? VarsayilanApiUrl : ayar.ApiUrl.TrimEnd('/');
        var client = _httpFactory.CreateClient("MuhasebeEntegrasyonu");

        try
        {
            var token = await TokenAlAsync(client, baseUrl, ayar, ct);
            var contactId = await CariIdBulVeyaOlusturAsync(client, baseUrl, ayar.FirmaKodu, token, veri.CariAdi, ct);

            var kaynak = veri.HareketTipi == MuhasebeHareketTipleri.Alis ? "purchase_bills" : "sales_invoices";
            var aciklama = $"{veri.HareketNo} ({veri.Kalemler.Count} kalem) — Aurix otomatik gönderim";

            var govde = new JsonObject
            {
                ["data"] = new JsonObject
                {
                    ["type"] = kaynak,
                    ["attributes"] = new JsonObject
                    {
                        ["item_type"] = "invoice",
                        ["description"] = aciklama,
                        ["issue_date"] = veri.Tarih.ToString("yyyy-MM-dd"),
                        ["currency"] = ParasutParaBirimi(veri.ParaBirimi)
                    },
                    ["relationships"] = new JsonObject
                    {
                        ["contact"] = new JsonObject
                        {
                            ["data"] = new JsonObject { ["id"] = contactId, ["type"] = "contacts" }
                        },
                        ["details"] = new JsonObject
                        {
                            ["data"] = new JsonArray
                            {
                                new JsonObject
                                {
                                    ["type"] = "sales_invoice_details",
                                    ["attributes"] = new JsonObject
                                    {
                                        ["quantity"] = 1,
                                        ["unit_price"] = veri.GenelToplam,
                                        ["description"] = aciklama
                                    }
                                }
                            }
                        }
                    }
                }
            };

            using var istek = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v4/{ayar.FirmaKodu}/{kaynak}")
            {
                Content = new StringContent(govde.ToJsonString(), Encoding.UTF8, "application/json")
            };
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var yanit = await client.SendAsync(istek, ct);
            var govdeMetin = await yanit.Content.ReadAsStringAsync(ct);
            if (!yanit.IsSuccessStatusCode)
            {
                _log.LogWarning(
                    "Paraşüt gönderim hatası. HareketTipi={HareketTipi}, HareketNo={HareketNo}, Status={Status}",
                    veri.HareketTipi, veri.HareketNo, (int)yanit.StatusCode);
                return MuhasebeGonderimSonucu.HataSonucu(
                    $"Paraşüt HTTP {(int)yanit.StatusCode}: {KisaltHataGovdesi(govdeMetin)}");
            }

            var disId = JsonDocument.Parse(govdeMetin).RootElement
                .GetProperty("data").GetProperty("id").GetString() ?? string.Empty;
            return MuhasebeGonderimSonucu.Basarili(disId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _log.LogError(ex, "Paraşüt gönderim istisnası. HareketNo={HareketNo}", veri.HareketNo);
            return MuhasebeGonderimSonucu.HataSonucu($"Paraşüt isteği başarısız: {ex.Message}");
        }
    }

    private static async Task<string> TokenAlAsync(
        HttpClient client,
        string baseUrl,
        MuhasebeEntegrasyonAyarCozulmus ayar,
        CancellationToken ct)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = ayar.EkBilgi,
            ["client_secret"] = ayar.ApiAnahtari,
            ["username"] = ayar.KullaniciAdi,
            ["password"] = ayar.Sifre
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/oauth/token")
        {
            Content = new FormUrlEncodedContent(form)
        };

        using var yanit = await client.SendAsync(istek, ct);
        var metin = await yanit.Content.ReadAsStringAsync(ct);
        if (!yanit.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Paraşüt kimlik doğrulama başarısız (HTTP {(int)yanit.StatusCode}): {KisaltHataGovdesi(metin)}");
        }

        var token = JsonDocument.Parse(metin).RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Paraşüt erişim token'ı alınamadı.");
        }

        return token;
    }

    private static async Task<string> CariIdBulVeyaOlusturAsync(
        HttpClient client,
        string baseUrl,
        string firmaKodu,
        string token,
        string cariAdi,
        CancellationToken ct)
    {
        using var aramaIstek = new HttpRequestMessage(
            HttpMethod.Get,
            $"{baseUrl}/v4/{firmaKodu}/contacts?filter[name]={Uri.EscapeDataString(cariAdi)}");
        aramaIstek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var aramaYanit = await client.SendAsync(aramaIstek, ct);
        if (aramaYanit.IsSuccessStatusCode)
        {
            var metin = await aramaYanit.Content.ReadAsStringAsync(ct);
            var veriler = JsonDocument.Parse(metin).RootElement.GetProperty("data");
            if (veriler.ValueKind == JsonValueKind.Array && veriler.GetArrayLength() > 0)
            {
                return veriler[0].GetProperty("id").GetString() ?? string.Empty;
            }
        }

        var olusturGovde = new JsonObject
        {
            ["data"] = new JsonObject
            {
                ["type"] = "contacts",
                ["attributes"] = new JsonObject
                {
                    ["name"] = cariAdi,
                    ["account_type"] = "customer"
                }
            }
        };

        using var olusturIstek = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v4/{firmaKodu}/contacts")
        {
            Content = new StringContent(olusturGovde.ToJsonString(), Encoding.UTF8, "application/json")
        };
        olusturIstek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var olusturYanit = await client.SendAsync(olusturIstek, ct);
        var olusturMetin = await olusturYanit.Content.ReadAsStringAsync(ct);
        if (!olusturYanit.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Paraşüt cari oluşturulamadı (HTTP {(int)olusturYanit.StatusCode}): {KisaltHataGovdesi(olusturMetin)}");
        }

        return JsonDocument.Parse(olusturMetin).RootElement
            .GetProperty("data").GetProperty("id").GetString() ?? string.Empty;
    }

    private static string ParasutParaBirimi(string paraBirimi) => paraBirimi.Trim().ToUpperInvariant() switch
    {
        "TRY" => "TRL",
        "USD" => "USD",
        "EUR" => "EUR",
        _ => "TRL"
    };

    private static string KisaltHataGovdesi(string govde) =>
        govde.Length > 300 ? govde[..300] + "…" : govde;
}
