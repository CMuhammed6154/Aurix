using Aurix.Application.DTOs;
using Aurix.Api.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// ObjectResult başarı cevaplarını ApiYanit&lt;T&gt; zarfına sarar.
/// Dosya / zaten zarflanmış cevaplara dokunmaz.
/// </summary>
public sealed class ApiYanitSarmalayiciFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is FileResult or PhysicalFileResult or FileStreamResult or FileContentResult)
        {
            await next();
            return;
        }

        var istekId = IstekIdMiddleware.Al(context.HttpContext);

        switch (context.Result)
        {
            case ObjectResult objectResult:
                await ObjectSonucIsleAsync(objectResult, istekId);
                break;
            case EmptyResult or NoContentResult:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Basarili<object?>(null, istekId, "İşlem başarılı."))
                {
                    StatusCode = StatusCodes.Status200OK
                };
                break;
            case NotFoundResult:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Hata(istekId, HataKodlari.NotFound, "Kayıt bulunamadı."))
                {
                    StatusCode = StatusCodes.Status404NotFound
                };
                break;
            case UnauthorizedResult:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Hata(istekId, HataKodlari.Unauthorized, "Oturum gerekli veya geçersiz."))
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                break;
            case ForbidResult:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Hata(
                        istekId,
                        HataKodlari.Yetki,
                        "Bu işlem için yetkiniz bulunmamaktadır."))
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                break;
            case BadRequestResult:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Hata(istekId, HataKodlari.Validation, "Geçersiz istek."))
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
                break;
            case StatusCodeResult status when status.StatusCode >= 400:
                context.Result = new ObjectResult(
                    ApiYanitFabrikasi.Hata(
                        istekId,
                        StatusKodu(status.StatusCode),
                        VarsayilanMesaj(status.StatusCode)))
                {
                    StatusCode = status.StatusCode
                };
                break;
        }

        await next();
    }

    private static Task ObjectSonucIsleAsync(ObjectResult objectResult, Guid istekId)
    {
        var status = objectResult.StatusCode ?? StatusCodes.Status200OK;
        if (status is >= 200 and < 300)
        {
            if (ZatenZarfMi(objectResult.Value))
            {
                return Task.CompletedTask;
            }

            objectResult.Value = ApiYanitFabrikasi.Basarili(objectResult.Value, istekId);
            return Task.CompletedTask;
        }

        if (status >= 400 && objectResult.Value is not ApiHataYanit)
        {
            objectResult.Value = HataZarfinaCevir(objectResult.Value, status, istekId);
        }

        return Task.CompletedTask;
    }

    private static bool ZatenZarfMi(object? deger)
    {
        if (deger is ApiHataYanit)
        {
            return true;
        }

        var tip = deger?.GetType();
        return tip is { IsGenericType: true } &&
               tip.GetGenericTypeDefinition() == typeof(ApiYanit<>);
    }

    private static ApiHataYanit HataZarfinaCevir(object? deger, int status, Guid istekId)
    {
        var kod = StatusKodu(status);

        if (deger is ApiHataCevabi eski)
        {
            return ApiYanitFabrikasi.Hata(
                istekId,
                string.IsNullOrWhiteSpace(eski.Kod) ? kod : eski.Kod,
                string.IsNullOrWhiteSpace(eski.Mesaj) ? VarsayilanMesaj(status) : eski.Mesaj,
                hataId: eski.HataId == Guid.Empty ? null : eski.HataId);
        }

        if (deger is string s)
        {
            return ApiYanitFabrikasi.Hata(istekId, kod, s);
        }

        var mesaj = deger?.GetType().GetProperty("mesaj")?.GetValue(deger)?.ToString()
            ?? deger?.GetType().GetProperty("Mesaj")?.GetValue(deger)?.ToString()
            ?? VarsayilanMesaj(status);

        return ApiYanitFabrikasi.Hata(istekId, kod, mesaj);
    }

    private static string StatusKodu(int status) => status switch
    {
        StatusCodes.Status401Unauthorized => HataKodlari.Unauthorized,
        StatusCodes.Status403Forbidden => HataKodlari.Yetki,
        StatusCodes.Status404NotFound => HataKodlari.NotFound,
        StatusCodes.Status409Conflict => HataKodlari.Conflict,
        StatusCodes.Status422UnprocessableEntity => HataKodlari.Validation,
        StatusCodes.Status500InternalServerError => HataKodlari.System,
        _ => HataKodlari.Validation
    };

    private static string VarsayilanMesaj(int status) => status switch
    {
        StatusCodes.Status401Unauthorized => "Oturum gerekli veya geçersiz.",
        StatusCodes.Status403Forbidden => "Bu işlem için yetkiniz bulunmamaktadır.",
        StatusCodes.Status404NotFound => "Kayıt bulunamadı.",
        StatusCodes.Status409Conflict => "Kayıt çakışması.",
        StatusCodes.Status422UnprocessableEntity => "Doğrulama hatası.",
        StatusCodes.Status500InternalServerError => "Beklenmeyen bir hata oluştu.",
        _ => "İşlem tamamlanamadı."
    };
}
