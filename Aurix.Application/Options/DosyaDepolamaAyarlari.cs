namespace Aurix.Application.Options;

public class DosyaDepolamaAyarlari
{
    public const string Bolum = "DosyaDepolama";

    /// <summary>İçerik köküne göreli veya mutlak kök (varsayılan: uploads). Public static yayınlanmaz.</summary>
    public string KokDizin { get; set; } = "uploads";

    /// <summary>Logo yüklemeleri için üst sınır (MB).</summary>
    public long LogoMaksimumBoyutMb { get; set; } = 5;

    /// <summary>Doküman / resim yüklemeleri için üst sınır (MB).</summary>
    public long DokumanMaksimumBoyutMb { get; set; } = 20;

    /// <summary>İzin verilen uzantılar (nokta ile). SVG ve çalıştırılabilirler yasaktır.</summary>
    public string[] IzinliUzantilar { get; set; } =
    [
        ".jpg", ".jpeg", ".png", ".webp", ".pdf"
    ];

    public string[] LogoUzantilari { get; set; } =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];
}
