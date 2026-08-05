namespace Aurix.Application.Options;

public class YedeklemeAyarlari
{
    public const string Bolum = "Yedekleme";

    /// <summary>Yedek kök dizini (göreli veya mutlak). Örn: backups</summary>
    public string KokDizin { get; set; } = "backups";

    /// <summary>pg_dump yolu; boşsa PATH / bilinen konumlar denenir</summary>
    public string? PgDumpYolu { get; set; }

    /// <summary>pg_restore yolu; boşsa PATH / bilinen konumlar denenir</summary>
    public string? PgRestoreYolu { get; set; }

    /// <summary>Background zamanlayıcı çalışsın mı</summary>
    public bool ZamanlayiciAktifMi { get; set; } = true;
}
