namespace Aurix.Domain.Exceptions;

/// <summary>
/// Domain katmanı iş kuralı / doğrulama hatalarının temel tipi.
/// Application katmanı bu tipi yakalayıp API yanıtına map edebilir.
/// </summary>
public class DomainException : Exception
{
    public string Kod { get; }

    public DomainException(string mesaj, string kod = DomainHataKodlari.Kural)
        : base(mesaj)
    {
        Kod = kod;
    }
}

/// <summary>İş kuralı ihlali (firma/şube uyumsuzluğu, pasif kayıtta işlem vb.).</summary>
public sealed class DomainKuralIhlaliException : DomainException
{
    public DomainKuralIhlaliException(string mesaj, string? kod = null)
        : base(mesaj, kod ?? DomainHataKodlari.Kural)
    {
    }
}

/// <summary>Değer / kimlik doğrulama hatası.</summary>
public sealed class DomainDogrulamaException : DomainException
{
    public DomainDogrulamaException(string mesaj, string? kod = null)
        : base(mesaj, kod ?? DomainHataKodlari.Dogrulama)
    {
    }
}

/// <summary>Domain içi hata kodları (HTTP / Application HataKodlari'ndan bağımsız).</summary>
public static class DomainHataKodlari
{
    public const string Kural = "DOMAIN_KURAL";
    public const string Dogrulama = "DOMAIN_DOGRULAMA";
    public const string FirmaUyumsuz = "DOMAIN_FIRMA_UYUMSUZ";
    public const string SubeUyumsuz = "DOMAIN_SUBE_UYUMSUZ";
    public const string PasifKayit = "DOMAIN_PASIF_KAYIT";
    public const string CalismaBaglami = "DOMAIN_CALISMA_BAGLAMI";
}
