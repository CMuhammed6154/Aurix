namespace Aurix.Api.Middleware;

/// <summary>
/// Her isteğe benzersiz IstekId atar; response header ve HttpContext.Items üzerinden paylaşır.
/// </summary>
public sealed class IstekIdMiddleware
{
    public const string ItemAnahtari = "Aurix.IstekId";
    public const string HeaderAdi = "X-Istek-Id";

    private readonly RequestDelegate _next;

    public IstekIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var istekId = Guid.NewGuid();
        if (context.Request.Headers.TryGetValue(HeaderAdi, out var gelen) &&
            Guid.TryParse(gelen.FirstOrDefault(), out var istemciId))
        {
            istekId = istemciId;
        }

        context.Items[ItemAnahtari] = istekId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderAdi] = istekId.ToString();
            return Task.CompletedTask;
        });

        using (context.RequestServices.GetRequiredService<ILoggerFactory>()
                   .CreateLogger("Aurix.IstekId")
                   .BeginScope(new Dictionary<string, object> { ["IstekId"] = istekId }))
        {
            await _next(context);
        }
    }

    public static Guid Al(HttpContext context)
    {
        if (context.Items.TryGetValue(ItemAnahtari, out var deger) && deger is Guid guid)
        {
            return guid;
        }

        return Guid.Empty;
    }
}
