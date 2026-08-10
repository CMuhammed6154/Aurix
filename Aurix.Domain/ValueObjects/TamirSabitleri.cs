namespace Aurix.Domain.ValueObjects;

/// <summary>Tamir.Durum kalıcı değerleri (DB VARCHAR).</summary>
public static class TamirDurumlari
{
    public const string Beklemede = "Beklemede";
    public const string Islemde = "Islemde";
    public const string Tamamlandi = "Tamamlandi";
    public const string TeslimeHazir = "TeslimeHazir";
    public const string TeslimEdildi = "TeslimEdildi";
    public const string Iptal = "Iptal";

    public static readonly IReadOnlyList<string> Tum =
    [
        Beklemede,
        Islemde,
        Tamamlandi,
        TeslimeHazir,
        TeslimEdildi,
        Iptal
    ];

    public static bool GecerliMi(string? deger) =>
        !string.IsNullOrWhiteSpace(deger) &&
        Tum.Contains(deger.Trim(), StringComparer.Ordinal);

    public static string Dogrula(string? deger)
    {
        if (!GecerliMi(deger))
        {
            throw new Exceptions.DomainDogrulamaException(
                "Tamir durumu geçersiz. Geçerli: Beklemede, Islemde, Tamamlandi, TeslimeHazir, TeslimEdildi, Iptal.");
        }

        return deger!.Trim();
    }

    /// <summary>Teslim edilmiş veya iptal kayıtlar "kapalı" kabul edilir.</summary>
    public static bool KapaliMi(string? durum) =>
        string.Equals(durum, TeslimEdildi, StringComparison.Ordinal) ||
        string.Equals(durum, Iptal, StringComparison.Ordinal);
}
