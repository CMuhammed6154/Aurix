using System.Net;
using System.Net.Mail;
using Aurix.Application.Interfaces;
using Aurix.Application.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aurix.Infrastructure.Services;

public sealed class SmtpEpostaGondericiServisi : IEpostaGondericiServisi
{
    private readonly EpostaAyarlari _ayarlar;
    private readonly ILogger<SmtpEpostaGondericiServisi> _logger;

    public SmtpEpostaGondericiServisi(IOptions<EpostaAyarlari> ayarlar, ILogger<SmtpEpostaGondericiServisi> logger)
    {
        _ayarlar = ayarlar.Value;
        _logger = logger;
    }

    public async Task<bool> GonderAsync(string alici, string konu, string metinGovde, CancellationToken ct = default)
    {
        if (!_ayarlar.Yapilandirildi)
        {
            _logger.LogWarning("E-posta gönderilmedi: SMTP (Eposta:*) ayarları yapılandırılmamış.");
            return false;
        }

        try
        {
            using var istemci = new SmtpClient(_ayarlar.Sunucu, _ayarlar.Port)
            {
                EnableSsl = _ayarlar.SslKullan,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 15000
            };
            if (!string.IsNullOrWhiteSpace(_ayarlar.KullaniciAdi))
            {
                istemci.Credentials = new NetworkCredential(_ayarlar.KullaniciAdi, _ayarlar.Sifre);
            }

            using var mesaj = new MailMessage
            {
                From = new MailAddress(_ayarlar.GonderenAdres, _ayarlar.GonderenAdi),
                Subject = konu,
                Body = metinGovde,
                IsBodyHtml = false
            };
            mesaj.To.Add(alici);
            await istemci.SendMailAsync(mesaj, ct);
            return true;
        }
        catch (Exception ex)
        {
            // Alıcı adresi ve ayrıntılı içerik loglanmaz.
            _logger.LogError(ex, "E-posta gönderilemedi.");
            return false;
        }
    }
}
