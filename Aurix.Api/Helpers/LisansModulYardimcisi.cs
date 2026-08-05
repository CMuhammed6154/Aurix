namespace Aurix.Api.Helpers;

public static class LisansModulYardimcisi
{
    public static readonly string[] VarsayilanModuller =
    [
        "Cari",
        "Ürün",
        "Stok",
        "Satış",
        "Kasa",
        "Raporlar",
        "Ayarlar",
        "Kullanıcı Yönetimi"
    ];

    public static string ListeyiSerilestir(IEnumerable<string>? moduller)
    {
        var temiz = (moduller ?? [])
            .Select(m => m.Trim())
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return System.Text.Json.JsonSerializer.Serialize(temiz);
    }

    public static List<string> ListeyiCoz(string? modulListesi)
    {
        if (string.IsNullOrWhiteSpace(modulListesi))
        {
            return [];
        }

        try
        {
            var liste = System.Text.Json.JsonSerializer.Deserialize<List<string>>(modulListesi);
            return (liste ?? [])
                .Select(m => m.Trim())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();
        }
        catch (System.Text.Json.JsonException)
        {
            return modulListesi
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }
    }
}
