namespace Aurix.Domain.ValueObjects;

/// <summary>Rapor dışa aktarma formatları ve format başına izin verilen üst satır sınırları.</summary>
public static class DisaAktarmaFormatlari
{
    public const string Csv = "csv";
    public const string Xlsx = "xlsx";
    public const string Pdf = "pdf";

    public static readonly IReadOnlyList<string> Tum = [Csv, Xlsx, Pdf];

    public static bool GecerliMi(string? format) =>
        !string.IsNullOrWhiteSpace(format) &&
        Tum.Contains(format.Trim().ToLowerInvariant(), StringComparer.Ordinal);

    /// <summary>
    /// PDF sayfalama/düzen maliyeti yüksek olduğundan daha düşük bir üst sınır kullanılır;
    /// CSV/XLSX satır bazlı yazıldığından daha yüksek bir sınırla sınırlandırılır.
    /// </summary>
    public static int MaxSatirSayisi(string format) => format switch
    {
        Pdf => 2_000,
        _ => 20_000
    };
}
