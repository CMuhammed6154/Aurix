namespace Aurix.Api.Options;

public class DosyaDepolamaAyarlari
{
    public const string Bolum = "DosyaDepolama";

    /// <summary>İçerik köküne göreli veya mutlak kök (varsayılan: uploads)</summary>
    public string KokDizin { get; set; } = "uploads";

    public long MaksimumBoyutMb { get; set; } = 10;

    public string[] IzinliUzantilar { get; set; } =
    [
        ".png", ".jpg", ".jpeg", ".gif", ".webp", ".svg",
        ".pdf", ".doc", ".docx", ".xls", ".xlsx",
        ".txt", ".csv", ".zip"
    ];
}
