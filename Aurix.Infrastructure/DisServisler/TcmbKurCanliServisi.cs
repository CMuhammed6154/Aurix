using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Aurix.Domain.Rules;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aurix.Infrastructure.DisServisler;

public sealed class KurCanliAyarlari
{
    public const string Section = "KurCanli";
    public string TcmbTodayUrl { get; set; } = "https://www.tcmb.gov.tr/kurlar/today.xml";
    public string TcmbKurlarBaseUrl { get; set; } = "https://www.tcmb.gov.tr/kurlar";
    public string TcmbReeskontBaseUrl { get; set; } = "https://www.tcmb.gov.tr/reeskontkur";
    public string AltinYedekUrl { get; set; } = "https://finans.truncgil.com/v4/today.json";
    public int TimeoutSaniye { get; set; } = 12;
    public int OnbellekSaniye { get; set; } = 45;
    public int GecmisGun { get; set; } = 7;
}

/// <summary>
/// TCMB günlük döviz (alış/satış) + reeskont altın (XAU/XAS).
/// Reeskontta altın yoksa kuyumcu paneli için piyasa yedeği (açık kaynak etiketi).
/// </summary>
public sealed class TcmbKurCanliServisi : IKurCanliServisi
{
    private static readonly string[] HedefDovizler = ["USD", "EUR", "GBP", "CHF"];
    private static readonly string[] ReeskontSaatleri = ["1500", "1400", "1300", "1200", "1100", "1000"];
    private const string OnbellekAnahtar = "kur-canli:v1";

    private readonly IHttpClientFactory _httpFactory;
    private readonly IMemoryCache _onbellek;
    private readonly KurCanliAyarlari _ayar;
    private readonly ILogger<TcmbKurCanliServisi> _log;

    public TcmbKurCanliServisi(
        IHttpClientFactory httpFactory,
        IMemoryCache onbellek,
        IOptions<KurCanliAyarlari> ayar,
        ILogger<TcmbKurCanliServisi> log)
    {
        _httpFactory = httpFactory;
        _onbellek = onbellek;
        _ayar = ayar.Value;
        _log = log;
    }

    public async Task<KurCanliSonucDto> CanliGetirAsync(CancellationToken ct = default)
    {
        if (_onbellek.TryGetValue(OnbellekAnahtar, out KurCanliSonucDto? cache) && cache is not null)
            return cache;

        var sonuc = await CekAsync(ct);
        _onbellek.Set(
            OnbellekAnahtar,
            sonuc,
            TimeSpan.FromSeconds(Math.Clamp(_ayar.OnbellekSaniye, 15, 300)));
        return sonuc;
    }

    private async Task<KurCanliSonucDto> CekAsync(CancellationToken ct)
    {
        var client = _httpFactory.CreateClient("KurCanli");
        string? uyari = null;

        var (dovizler, bultenTarihi, bultenNo) = await TcmbDovizCekAsync(client, ct);
        var (altinlar, altinKaynak, altinUyari) = await AltinCekAsync(client, ct);
        if (!string.IsNullOrWhiteSpace(altinUyari))
            uyari = altinUyari;

        var gecmis = await GecmisCekAsync(client, ct);

        return new KurCanliSonucDto
        {
            CekilmeZamaniUtc = DateTime.UtcNow,
            BultenTarihi = bultenTarihi,
            BultenNo = bultenNo,
            DovizKaynak = "TCMB",
            AltinKaynak = altinKaynak,
            Uyari = uyari,
            Dovizler = dovizler,
            Altinlar = altinlar,
            Gecmis = gecmis
        };
    }

    private async Task<(IReadOnlyList<KurCanliKalemDto> Liste, string? Tarih, string? No)> TcmbDovizCekAsync(
        HttpClient client,
        CancellationToken ct)
    {
        var xml = await GetMetinAsync(client, _ayar.TcmbTodayUrl, ct)
            ?? throw new AurixDisServisException("TCMB günlük kur bülteni alınamadı.");

        var doc = XDocument.Parse(xml);
        var root = doc.Root ?? throw new AurixDisServisException("TCMB XML geçersiz.");
        var tarih = (string?)root.Attribute("Tarih") ?? (string?)root.Attribute("Date");
        var no = (string?)root.Attribute("Bulten_No");

        var liste = new List<KurCanliKalemDto>();
        foreach (var c in root.Elements("Currency"))
        {
            var kod = ((string?)c.Attribute("CurrencyCode") ?? (string?)c.Attribute("Kod") ?? "").Trim().ToUpperInvariant();
            if (!HedefDovizler.Contains(kod))
                continue;

            var birim = ParseKur((string?)c.Element("Unit")) ?? 1m;
            var alis = ParseKur((string?)c.Element("ForexBuying"));
            var satis = ParseKur((string?)c.Element("ForexSelling"));
            if (alis is null && satis is null)
                continue;

            // Unit>1 ise birim başına normalize
            if (birim > 1m)
            {
                if (alis is not null) alis /= birim;
                if (satis is not null) satis /= birim;
            }

            liste.Add(new KurCanliKalemDto
            {
                Kod = kod,
                Ad = ((string?)c.Element("Isim") ?? kod).Trim(),
                Grup = "Doviz",
                Alis = alis,
                Satis = satis,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = "Gösterge niteliğinde döviz kuru (Forex)"
            });
        }

        liste.Sort((a, b) => Array.IndexOf(HedefDovizler, a.Kod).CompareTo(Array.IndexOf(HedefDovizler, b.Kod)));
        if (liste.Count == 0)
            throw new AurixDisServisException("TCMB bülteninde hedef döviz bulunamadı.");

        return (liste, tarih, no);
    }

    private async Task<(IReadOnlyList<KurCanliKalemDto> Liste, string Kaynak, string? Uyari)> AltinCekAsync(
        HttpClient client,
        CancellationToken ct)
    {
        var tcmb = await TcmbAltinReeskontDeneAsync(client, ct);
        if (tcmb is { Count: > 0 })
            return (tcmb, "TCMB", null);

        try
        {
            var yedek = await TruncgilAltinCekAsync(client, ct);
            if (yedek.Count > 0)
            {
                return (
                    yedek,
                    "Piyasa",
                    "TCMB reeskont bülteninde güncel altın (XAU/XAS) yok; kuyumcu paneli piyasa verisiyle dolduruldu.");
            }
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Altın yedek kaynağı alınamadı.");
        }

        return (
            Array.Empty<KurCanliKalemDto>(),
            "TCMB",
            "Altın kuru şu an TCMB yayınında yok; döviz kurları güncel.");
    }

    private async Task<IReadOnlyList<KurCanliKalemDto>> TcmbAltinReeskontDeneAsync(
        HttpClient client,
        CancellationToken ct)
    {
        // İstanbul günü — en fazla 5 iş günü geriye bak
        var gun = IstanbulBugun();
        for (var i = 0; i < 8; i++)
        {
            var d = gun.AddDays(-i);
            if (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                continue;

            foreach (var saat in ReeskontSaatleri)
            {
                var url =
                    $"{_ayar.TcmbReeskontBaseUrl.TrimEnd('/')}/{d:yyyyMM}/{d:ddMMyyyy}-{saat}.xml";
                var xml = await GetMetinAsync(client, url, ct, sessiz: true);
                if (xml is null)
                    continue;

                var kalemler = ReeskontAltinParse(xml);
                if (kalemler.Count > 0)
                    return kalemler;
            }
        }

        return Array.Empty<KurCanliKalemDto>();
    }

    private static IReadOnlyList<KurCanliKalemDto> ReeskontAltinParse(string xml)
    {
        var doc = XDocument.Parse(xml);
        decimal? xau = null;
        decimal? xas = null;

        foreach (var kur in doc.Descendants("kur"))
        {
            var cins = ((string?)kur.Element("doviz_cinsi") ?? "").Trim().ToUpperInvariant();
            var alis = ParseKur((string?)kur.Element("alis"));
            if (alis is null)
                continue;
            if (cins == "XAU") xau = alis;
            if (cins == "XAS") xas = alis;
        }

        if (xau is null && xas is null)
            return Array.Empty<KurCanliKalemDto>();

        var has = xas ?? xau!.Value;
        var liste = new List<KurCanliKalemDto>
        {
            new()
            {
                Kod = "HAS",
                Ad = "Has Altın (Gram / 24 Ayar)",
                Grup = "Altin",
                Alis = has,
                Satis = null,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = "TCMB reeskont — yalnızca alış"
            },
            new()
            {
                Kod = "A24",
                Ad = "24 Ayar (Gram)",
                Grup = "Altin",
                Alis = xau ?? has,
                Satis = null,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = xau is null ? "Has üzerinden" : "TCMB XAU"
            },
            new()
            {
                Kod = "A22",
                Ad = "22 Ayar (Gram)",
                Grup = "Altin",
                Alis = KurCanliKurallari.AyarFiyati(has, 22),
                Satis = null,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = "Has × 22/24"
            },
            new()
            {
                Kod = "A18",
                Ad = "18 Ayar (Gram)",
                Grup = "Altin",
                Alis = KurCanliKurallari.AyarFiyati(has, 18),
                Satis = null,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = "Has × 18/24"
            },
            new()
            {
                Kod = "A14",
                Ad = "14 Ayar (Gram)",
                Grup = "Altin",
                Alis = KurCanliKurallari.AyarFiyati(has, 14),
                Satis = null,
                ParaBirimi = "TRY",
                Kaynak = "TCMB",
                Aciklama = "Has × 14/24"
            }
        };
        return liste;
    }

    private async Task<IReadOnlyList<KurCanliKalemDto>> TruncgilAltinCekAsync(
        HttpClient client,
        CancellationToken ct)
    {
        var json = await GetMetinAsync(client, _ayar.AltinYedekUrl, ct)
            ?? throw new InvalidOperationException("Altın yedek JSON alınamadı.");

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        decimal? AlisAl(string key) =>
            root.TryGetProperty(key, out var n) && n.TryGetProperty("Buying", out var b) && b.TryGetDecimal(out var v)
                ? v
                : null;
        decimal? SatisAl(string key) =>
            root.TryGetProperty(key, out var n) && n.TryGetProperty("Selling", out var s) && s.TryGetDecimal(out var v)
                ? v
                : null;
        decimal? DegisimAl(string key) =>
            root.TryGetProperty(key, out var n) && n.TryGetProperty("Change", out var c) && c.TryGetDecimal(out var v)
                ? v
                : null;

        var hasAlis = AlisAl("HAS") ?? AlisAl("GRA");
        var hasSatis = SatisAl("HAS") ?? SatisAl("GRA");
        if (hasAlis is null && hasSatis is null)
            return Array.Empty<KurCanliKalemDto>();

        var has = hasAlis ?? hasSatis!.Value;
        var hasS = hasSatis;

        var liste = new List<KurCanliKalemDto>
        {
            new()
            {
                Kod = "GRA",
                Ad = "Gram Altın",
                Grup = "Altin",
                Alis = AlisAl("GRA"),
                Satis = SatisAl("GRA"),
                ParaBirimi = "TRY",
                Kaynak = "Piyasa",
                DegisimYuzde = DegisimAl("GRA")
            },
            new()
            {
                Kod = "HAS",
                Ad = "Has Altın (Gram / 24 Ayar)",
                Grup = "Altin",
                Alis = AlisAl("HAS") ?? has,
                Satis = SatisAl("HAS") ?? hasS,
                ParaBirimi = "TRY",
                Kaynak = "Piyasa",
                DegisimYuzde = DegisimAl("HAS")
            },
            new()
            {
                Kod = "A24",
                Ad = "24 Ayar (Gram)",
                Grup = "Altin",
                Alis = AlisAl("HAS") ?? has,
                Satis = SatisAl("HAS") ?? hasS,
                ParaBirimi = "TRY",
                Kaynak = "Piyasa",
                Aciklama = "Has altın"
            },
            new()
            {
                Kod = "A22",
                Ad = "22 Ayar (Gram)",
                Grup = "Altin",
                Alis = KurCanliKurallari.AyarFiyati(has, 22),
                Satis = hasS is null ? null : KurCanliKurallari.AyarFiyati(hasS.Value, 22),
                ParaBirimi = "TRY",
                Kaynak = "Piyasa",
                Aciklama = "Has × 22/24"
            },
            new()
            {
                Kod = "A18",
                Ad = "18 Ayar (Gram)",
                Grup = "Altin",
                Alis = AlisAl("18AYARALTIN") ?? KurCanliKurallari.AyarFiyati(has, 18),
                Satis = SatisAl("18AYARALTIN")
                    ?? (hasS is null ? null : KurCanliKurallari.AyarFiyati(hasS.Value, 18)),
                ParaBirimi = "TRY",
                Kaynak = "Piyasa"
            },
            new()
            {
                Kod = "A14",
                Ad = "14 Ayar (Gram)",
                Grup = "Altin",
                Alis = AlisAl("14AYARALTIN") ?? KurCanliKurallari.AyarFiyati(has, 14),
                Satis = SatisAl("14AYARALTIN")
                    ?? (hasS is null ? null : KurCanliKurallari.AyarFiyati(hasS.Value, 14)),
                ParaBirimi = "TRY",
                Kaynak = "Piyasa"
            }
        };

        return liste;
    }

    private async Task<IReadOnlyList<KurCanliGecmisNoktaDto>> GecmisCekAsync(
        HttpClient client,
        CancellationToken ct)
    {
        var noktalar = new List<KurCanliGecmisNoktaDto>();
        var gun = IstanbulBugun();
        var hedef = Math.Clamp(_ayar.GecmisGun, 3, 14);
        var bulunan = 0;

        for (var i = 0; i < 20 && bulunan < hedef; i++)
        {
            var d = gun.AddDays(-i);
            if (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                continue;

            // Bugün için today.xml, geçmiş için arşiv
            string url;
            if (i == 0)
                url = _ayar.TcmbTodayUrl;
            else
                url = $"{_ayar.TcmbKurlarBaseUrl.TrimEnd('/')}/{d:yyyyMM}/{d:ddMMyyyy}.xml";

            var xml = await GetMetinAsync(client, url, ct, sessiz: true);
            if (xml is null)
                continue;

            try
            {
                var doc = XDocument.Parse(xml);
                foreach (var kod in new[] { "USD", "EUR" })
                {
                    var el = doc.Root?
                        .Elements("Currency")
                        .FirstOrDefault(c =>
                            string.Equals(
                                (string?)c.Attribute("CurrencyCode") ?? (string?)c.Attribute("Kod"),
                                kod,
                                StringComparison.OrdinalIgnoreCase));
                    var alis = ParseKur((string?)el?.Element("ForexBuying"));
                    if (alis is null)
                        continue;
                    noktalar.Add(new KurCanliGecmisNoktaDto
                    {
                        Tarih = d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        Kod = kod,
                        Alis = alis.Value
                    });
                }

                bulunan++;
            }
            catch (Exception ex)
            {
                _log.LogDebug(ex, "TCMB geçmiş bülten parse edilemedi: {Url}", url);
            }
        }

        return noktalar
            .OrderBy(n => n.Tarih)
            .ThenBy(n => n.Kod)
            .ToList();
    }

    private async Task<string?> GetMetinAsync(
        HttpClient client,
        string url,
        CancellationToken ct,
        bool sessiz = false)
    {
        for (var deneme = 0; deneme < 2; deneme++)
        {
            try
            {
                using var yanit = await client.GetAsync(url, ct);
                if (!yanit.IsSuccessStatusCode)
                {
                    if (!sessiz)
                        _log.LogWarning("Kur HTTP {Status} — {Url}", (int)yanit.StatusCode, url);
                    return null;
                }

                return await yanit.Content.ReadAsStringAsync(ct);
            }
            catch (Exception ex) when (deneme == 0)
            {
                _log.LogDebug(ex, "Kur isteği yeniden denenecek: {Url}", url);
                await Task.Delay(250, ct);
            }
            catch (Exception ex)
            {
                if (!sessiz)
                    _log.LogWarning(ex, "Kur isteği başarısız: {Url}", url);
                return null;
            }
        }

        return null;
    }

    private static DateTime IstanbulBugun()
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "Turkey Standard Time" : "Europe/Istanbul");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
        }
        catch
        {
            return DateTime.UtcNow.Date;
        }
    }

    private static decimal? ParseKur(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;
        raw = raw.Trim();
        if (raw.Contains(',') && !raw.Contains('.'))
        {
            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out var tr))
                return tr;
        }

        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var inv))
            return inv;

        return null;
    }
}
