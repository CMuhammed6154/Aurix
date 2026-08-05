namespace Aurix.Infrastructure.Database.Migrasyon;

public sealed record MerkezMigrasyonTanimi(
    int Versiyon,
    string DosyaAdi,
    string Aciklama,
    string Sql);

public interface IMerkezMigrasyonDosyaOkuyucu
{
    IReadOnlyList<MerkezMigrasyonTanimi> Oku();
}

public interface IMerkezMigrasyonCalistirici
{
    /// <summary>Eksik merkez migration'ları sıralı uygular.</summary>
    Task<MerkezMigrasyonSonuc> UygulaEksikleriAsync(CancellationToken iptalToken = default);
}

public sealed class MerkezMigrasyonSonuc
{
    public int OncekiVersiyon { get; init; }
    public int YeniVersiyon { get; init; }
    public IReadOnlyList<string> Uygulananlar { get; init; } = Array.Empty<string>();
}
