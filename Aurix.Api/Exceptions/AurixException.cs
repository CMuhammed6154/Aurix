namespace Aurix.Api.Exceptions;

/// <summary>İş kuralı / bilinen uygulama hataları — GlobalExceptionHandler tarafından sınıflandırılır.</summary>
public class AurixException : Exception
{
    public string Kod { get; }
    public string Kategori { get; }
    public int StatusCode { get; }

    public AurixException(
        string mesaj,
        string kod,
        string kategori,
        int statusCode = 400) : base(mesaj)
    {
        Kod = kod;
        Kategori = kategori;
        StatusCode = statusCode;
    }
}

public sealed class AurixValidationException : AurixException
{
    public AurixValidationException(string mesaj)
        : base(mesaj, DTOs.HataKodlari.Validation, DTOs.HataKategorileri.Validation, 422)
    {
    }
}

public sealed class AurixConflictException : AurixException
{
    public AurixConflictException(string mesaj)
        : base(mesaj, DTOs.HataKodlari.Conflict, DTOs.HataKategorileri.Business, 409)
    {
    }
}

public sealed class AurixBusinessException : AurixException
{
    public AurixBusinessException(string mesaj, string? kod = null)
        : base(mesaj, kod ?? DTOs.HataKodlari.Business, DTOs.HataKategorileri.Business, 400)
    {
    }
}

public sealed class AurixNotFoundException : AurixException
{
    public AurixNotFoundException(string mesaj = "Kayıt bulunamadı.")
        : base(mesaj, DTOs.HataKodlari.NotFound, DTOs.HataKategorileri.NotFound, 404)
    {
    }
}

public sealed class AurixAuthorizationException : AurixException
{
    public AurixAuthorizationException(
        string mesaj = "Bu işlem için yetkiniz bulunmamaktadır.",
        bool yetkisizMi = false)
        : base(
            mesaj,
            yetkisizMi ? DTOs.HataKodlari.Unauthorized : DTOs.HataKodlari.Yetki,
            DTOs.HataKategorileri.Authorization,
            yetkisizMi ? 401 : 403)
    {
    }
}

/// <summary>Şube bağlamı hataları (ERR_SUBE_*).</summary>
public sealed class AurixSubeException : AurixException
{
    public AurixSubeException(string kod, string mesaj, int statusCode = 403)
        : base(mesaj, kod, DTOs.HataKategorileri.Authorization, statusCode)
    {
    }
}
