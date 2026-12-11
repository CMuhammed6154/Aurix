using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aurix.Api.Filters;

/// <summary>
/// Firma kullanıcılarının başarılı yazma işlemlerini (POST/PUT/PATCH/DELETE) işlem geçmişine
/// "kim, ne zaman, hangi modülde, ne yaptı" olarak kaydeder. Log hatası isteği bozmaz.
/// </summary>
public sealed class FirmaIslemLogFilter : IAsyncActionFilter
{
    private static readonly Dictionary<string, string> ModulAdlari = new(StringComparer.OrdinalIgnoreCase)
    {
        ["satis"] = "Satış",
        ["alis"] = "Alış",
        ["cari"] = "Cari",
        ["urun"] = "Ürün",
        ["urunler"] = "Ürün",
        ["stok"] = "Stok",
        ["stok-sayim"] = "Stok Sayımı",
        ["konsinye"] = "Konsinye",
        ["masraf"] = "Masraf",
        ["doviz-cevrim"] = "Döviz Alış-Satış",
        ["karma-islem"] = "Karma İşlem",
        ["havale-istegi"] = "Havale İstekleri",
        ["gun-sonu"] = "Gün Sonu",
        ["personel-hedef"] = "Personel Hedef",
        ["kvkk"] = "KVKK",
        ["kasa"] = "Kasa",
        ["banka"] = "Banka",
        ["tamir"] = "Tamir",
        ["cek-senet"] = "Çek / Senet",
        ["siparis-emanet"] = "Sipariş / Emanet",
        ["gider-pusulasi"] = "Gider Pusulası",
        ["kur"] = "Kur",
        ["ayar"] = "Ayarlar",
        ["firma-ayar"] = "Ayarlar",
        ["fiyat-listesi"] = "Fiyat Listesi",
        ["fiyat-listeleri"] = "Fiyat Listesi",
        ["kullanici"] = "Kullanıcı",
        ["kullanicilar"] = "Kullanıcı",
        ["rol"] = "Rol",
        ["roller"] = "Rol",
        ["yetki"] = "Yetki",
        ["firma-sube"] = "Şube",
        ["sube"] = "Şube",
        ["muhasebe-entegrasyon"] = "Muhasebe",
        ["auth"] = "Hesap",
    };

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var yurutulen = await next();

        try
        {
            var http = context.HttpContext;
            var metot = http.Request.Method;
            if (metot is not ("POST" or "PUT" or "PATCH" or "DELETE")) return;
            if (yurutulen.Exception is not null && !yurutulen.ExceptionHandled) return;
            if (yurutulen.Result is Microsoft.AspNetCore.Mvc.ObjectResult { StatusCode: >= 300 }) return;
            if (yurutulen.Result is Microsoft.AspNetCore.Mvc.StatusCodeResult { StatusCode: >= 300 }) return;

            var kullanici = http.User;
            var firmaId = KimlikYardimcisi.FirmaIdAl(kullanici);
            var kullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici);
            if (firmaId is null || kullaniciId is null) return;

            var parcalar = http.Request.Path.Value!
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Skip(1) // "api"
                .ToArray();
            if (parcalar.Length == 0) return;

            var anahtar = parcalar[0];
            if (anahtar is "log" or "firma-log" or "bildirim" or "uyarilar") return;
            var modul = ModulAdlari.TryGetValue(anahtar, out var ad) ? ad : null;
            if (modul is null) return;

            // Son anlamlı parça (sayısal/GUID olmayan) alt işlemi belirtir: iptal, tamamla, sifre...
            var altIslem = parcalar.Skip(1).LastOrDefault(p => !p.All(char.IsDigit) && !Guid.TryParse(p, out _));
            var fiil = metot switch
            {
                "POST" when altIslem is null => "Kayıt oluşturdu",
                "POST" => $"{Buyut(altIslem)} işlemi yaptı",
                "DELETE" => "Kayıt sildi",
                _ when altIslem is not null => $"{Buyut(altIslem)} işlemi yaptı",
                _ => "Kaydı güncelledi",
            };
            var kayitNo = parcalar.Skip(1).FirstOrDefault(p => p.All(char.IsDigit));
            var aciklama = $"{modul}: {fiil}" + (kayitNo is null ? string.Empty : $" (#{kayitNo})");

            var log = http.RequestServices.GetRequiredService<ISistemLogServisi>();
            await log.EkleAsync(new SistemLogEkleDto
            {
                FirmaId = firmaId,
                KullaniciId = kullaniciId,
                Islem = fiil,
                Modul = modul,
                Aciklama = aciklama,
            });
        }
        catch
        {
            // Denetim kaydı yazılamazsa asıl işlem etkilenmez.
        }
    }

    private static string Buyut(string? s) =>
        string.IsNullOrEmpty(s) ? string.Empty : char.ToUpper(s[0], new System.Globalization.CultureInfo("tr-TR")) + s[1..].Replace('-', ' ');
}
