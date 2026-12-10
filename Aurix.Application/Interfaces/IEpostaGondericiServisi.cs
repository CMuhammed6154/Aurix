namespace Aurix.Application.Interfaces;

public interface IEpostaGondericiServisi
{
    /// <summary>SMTP yapılandırılmamışsa veya gönderim başarısızsa false döner (istisna fırlatmaz).</summary>
    Task<bool> GonderAsync(string alici, string konu, string metinGovde, CancellationToken ct = default);
}
