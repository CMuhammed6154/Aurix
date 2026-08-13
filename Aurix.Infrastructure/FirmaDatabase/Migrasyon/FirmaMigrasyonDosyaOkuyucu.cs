using System.Text.RegularExpressions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Aurix.Infrastructure.FirmaDatabase.Migrasyon;

public interface IFirmaMigrasyonDosyaOkuyucu
{
    /// <summary>Sıralı firma migration listesi (dosya veya gömülü).</summary>
    IReadOnlyList<FirmaMigrasyonTanimi> Oku();
}

/// <summary>
/// Firma DB migration SQL dosyalarını okur.
/// Öncelik: ContentRoot/sql/firma-migrasyon → çıktı dizini → repo kökü → gömülü.
/// Dosya adı: 001_Aciklama.sql veya V001__Aciklama.sql (000_STANDART atlanır).
/// </summary>
public sealed class FirmaMigrasyonDosyaOkuyucu : IFirmaMigrasyonDosyaOkuyucu
{
    private static readonly Regex DosyaDeseni = new(
        @"^(?:V)?(?<no>\d+)(?:__|_)(?<ad>.+)\.sql$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly IHostEnvironment _ortam;
    private readonly ILogger<FirmaMigrasyonDosyaOkuyucu> _logger;

    public FirmaMigrasyonDosyaOkuyucu(
        IHostEnvironment ortam,
        ILogger<FirmaMigrasyonDosyaOkuyucu> logger)
    {
        _ortam = ortam;
        _logger = logger;
    }

    public IReadOnlyList<FirmaMigrasyonTanimi> Oku()
    {
        foreach (var klasor in AdayKlasorler())
        {
            if (!Directory.Exists(klasor))
            {
                continue;
            }

            var dosyalar = Directory.GetFiles(klasor, "*.sql", SearchOption.TopDirectoryOnly);
            if (dosyalar.Length == 0)
            {
                continue;
            }

            var liste = dosyalar
                .Select(ParseEt)
                .Where(t => t is not null)
                .Cast<FirmaMigrasyonTanimi>()
                .OrderBy(t => t.Versiyon)
                .ToList();

            // STANDART (000) ve boş SQL'ler elenir; en az bir gerçek migration olmalı
            if (liste.Count > 0)
            {
                // Dosya listesi eksik/eski olsa bile gömülü zinciri kaybetme:
                // aynı versiyonu dosya ile ez, gömülüdü olmayan yeni dosya versiyonlarını ekle.
                var gomulu = FirmaMigrasyonKayitDefteri.Gomulu;
                var dosyaMap = liste
                    .GroupBy(m => m.Versiyon)
                    .ToDictionary(g => g.Key, g => g.Last());
                var birlesik = gomulu
                    .Select(g => dosyaMap.TryGetValue(g.Versiyon, out var d) ? d : g)
                    .Concat(liste.Where(d => gomulu.All(g => g.Versiyon != d.Versiyon)))
                    .OrderBy(m => m.Versiyon)
                    .ToList();

                _logger.LogInformation(
                    "Firma migration dosyaları okundu (gömülü ile birleştirildi). Klasor={Klasor} DosyaAdet={DosyaAdet} Toplam={Toplam}",
                    klasor,
                    liste.Count,
                    birlesik.Count);
                return birlesik;
            }
        }

        _logger.LogWarning(
            "Firma migration SQL klasörü bulunamadı; gömülü FirmaMigrasyonKayitDefteri kullanılıyor.");
        return FirmaMigrasyonKayitDefteri.Gomulu;
    }

    private IEnumerable<string> AdayKlasorler()
    {
        yield return Path.Combine(_ortam.ContentRootPath, "sql", "firma-migrasyon");
        yield return Path.Combine(AppContext.BaseDirectory, "sql", "firma-migrasyon");

        var ust = Directory.GetParent(_ortam.ContentRootPath)?.FullName;
        if (!string.IsNullOrEmpty(ust))
        {
            yield return Path.Combine(ust, "sql", "firma-migrasyon");
        }
    }

    private static FirmaMigrasyonTanimi? ParseEt(string yol)
    {
        var dosyaAdi = Path.GetFileName(yol);
        var m = DosyaDeseni.Match(dosyaAdi);
        if (!m.Success)
        {
            return null;
        }

        var no = int.Parse(m.Groups["no"].Value, System.Globalization.CultureInfo.InvariantCulture);
        // 000_STANDART yalnızca dokümantasyon — uygulanmaz
        if (no <= 0)
        {
            return null;
        }

        var ad = m.Groups["ad"].Value.Trim();
        if (ad.Equals("STANDART", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var sql = File.ReadAllText(yol).Trim();
        if (string.IsNullOrWhiteSpace(sql) ||
            sql.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .All(satir => satir.StartsWith("--", StringComparison.Ordinal)))
        {
            // Yalnızca yorum içeren dosya (iskelet) uygulanmaz
            return null;
        }

        var migrationAdi = Path.GetFileNameWithoutExtension(dosyaAdi);
        return new FirmaMigrasyonTanimi(no, migrationAdi, sql);
    }
}
