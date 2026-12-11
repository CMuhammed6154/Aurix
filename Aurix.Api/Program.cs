using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Aurix.Application.Authorization;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Api.Filters;
using Aurix.Api.Json;
using Aurix.Infrastructure.FirmaDatabase;
using Aurix.Infrastructure.FirmaDatabase.Migrasyon;
using Aurix.Infrastructure.FirmaDatabase.Transaction;
using Aurix.Infrastructure.Database.Migrasyon;
using Aurix.Application.Options;
using Aurix.Infrastructure.Data;
using Aurix.Infrastructure.Tenant;
using Aurix.Application.Interfaces;
using Aurix.Application.Helpers;
using Aurix.Api.Middleware;
using Aurix.Infrastructure.Repositories;
using Aurix.Infrastructure.Services;
using Aurix.Application.CalismaContext;
using Aurix.Application.SubeContext;
using Aurix.Application.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ApiYanitSarmalayiciFilter>();
        options.Filters.Add<FirmaIslemLogFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
    });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<GirisIstekDtoValidator>();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var istekId = IstekIdMiddleware.Al(context.HttpContext);
        var hatalar = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(e =>
                string.IsNullOrWhiteSpace(e.ErrorMessage)
                    ? $"{x.Key}: geçersiz değer."
                    : e.ErrorMessage))
            .Distinct()
            .ToList();

        var cevap = ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.Validation,
            hatalar.FirstOrDefault() ?? "Doğrulama hatası.",
            hatalar);

        return new ObjectResult(cevap)
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity
        };
    };
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.Configure<GirisGuvenlikAyarlari>(
    builder.Configuration.GetSection(GirisGuvenlikAyarlari.BolumAdi));
builder.Services.Configure<RateLimitingAyarlari>(
    builder.Configuration.GetSection(RateLimitingAyarlari.BolumAdi));

var rateLimitAyarlari = builder.Configuration
    .GetSection(RateLimitingAyarlari.BolumAdi)
    .Get<RateLimitingAyarlari>() ?? new RateLimitingAyarlari();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, iptalToken) =>
    {
        var http = context.HttpContext;
        http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        http.Response.ContentType = "application/json";

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        }

        var istekId = IstekIdMiddleware.Al(http);
        var cevap = ApiYanitFabrikasi.Hata(
            istekId,
            HataKodlari.RateLimit,
            "Çok fazla istek. Lütfen kısa süre sonra tekrar deneyin.");
        await http.Response.WriteAsJsonAsync(cevap, iptalToken);
    };

    options.AddPolicy(RateLimitingAyarlari.KimlikGirisPolicy, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = Math.Max(1, rateLimitAyarlari.PermitLimit),
                Window = TimeSpan.FromSeconds(Math.Max(1, rateLimitAyarlari.WindowSaniye)),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddSingleton<IMerkezMigrasyonDosyaOkuyucu, MerkezMigrasyonDosyaOkuyucu>();
builder.Services.AddScoped<IMerkezMigrasyonCalistirici, MerkezMigrasyonCalistirici>();
builder.Services.AddScoped<ITenantContextAccessor, TenantContextAccessor>();
builder.Services.AddScoped<ITenantCozumlemeServisi, TenantCozumlemeServisi>();
builder.Services.AddScoped<ISubeContextAccessor, SubeContextAccessor>();
builder.Services.AddScoped<ISubeContextDogrulayici, SubeContextDogrulayici>();
builder.Services.AddScoped<IFirmaCalismaContextAccessor, FirmaCalismaContextAccessor>();

var corsAyar = builder.Configuration.GetSection(CorsAyarlari.Section).Get<CorsAyarlari>()
    ?? new CorsAyarlari();
builder.Services.Configure<CorsAyarlari>(builder.Configuration.GetSection(CorsAyarlari.Section));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AurixFrontend", policy =>
    {
        // Origin whitelist: Development localhost tam liste; Production aurix.com + son ek.
        // AllowAnyOrigin yok. Credentials cookie kullanılmıyor (Bearer Authorization).
        policy.SetIsOriginAllowed(origin => CorsOriginKurallari.OriginIzinliMi(origin, corsAyar))
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
            .WithHeaders(
                "Authorization",
                "Content-Type",
                "Accept",
                "X-AltAlanAdi",
                "X-Sube-Id");
    });
});

builder.Services.Configure<Aurix.Infrastructure.DisServisler.KurCanliAyarlari>(
    builder.Configuration.GetSection(Aurix.Infrastructure.DisServisler.KurCanliAyarlari.Section));
builder.Services.AddHttpClient("KurCanli", (sp, client) =>
{
    var ayar = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<Aurix.Infrastructure.DisServisler.KurCanliAyarlari>>().Value;
    client.Timeout = TimeSpan.FromSeconds(Math.Clamp(ayar.TimeoutSaniye, 5, 60));
    client.DefaultRequestHeaders.UserAgent.ParseAdd("AurixERP/1.0 (+kur-canli)");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/xml, application/json, text/xml, */*");
});
builder.Services.AddScoped<Aurix.Application.Interfaces.IKurCanliServisi, Aurix.Infrastructure.DisServisler.TcmbKurCanliServisi>();

builder.Services.AddHttpClient("MuhasebeEntegrasyonu", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("AurixERP/1.0 (+muhasebe-entegrasyonu)");
});
builder.Services.AddSingleton<Aurix.Infrastructure.Muhasebe.IMuhasebeSaglayiciAdaptoru, Aurix.Infrastructure.Muhasebe.LogoSaglayiciAdaptoru>();
builder.Services.AddSingleton<Aurix.Infrastructure.Muhasebe.IMuhasebeSaglayiciAdaptoru, Aurix.Infrastructure.Muhasebe.MikroSaglayiciAdaptoru>();
builder.Services.AddSingleton<Aurix.Infrastructure.Muhasebe.IMuhasebeSaglayiciAdaptoru, Aurix.Infrastructure.Muhasebe.ParasutSaglayiciAdaptoru>();
builder.Services.AddSingleton<Aurix.Infrastructure.Muhasebe.IMuhasebeSaglayiciAdaptoruFabrikasi, Aurix.Infrastructure.Muhasebe.MuhasebeSaglayiciAdaptoruFabrikasi>();
builder.Services.AddScoped<Aurix.Infrastructure.Services.IMuhasebeEntegrasyonYonetimServisi, Aurix.Infrastructure.Services.MuhasebeEntegrasyonYonetimServisi>();

// Hassas değerler: önce AURIX_* ortam değişkeni, yoksa User Secrets / config; appsettings'te tutulmaz.
BaglantiSifrelemeYardimcisi.Yapilandir(builder.Configuration);

var merkezBaglanti = GizliAyarOkuyucu.MerkezBaglantiAl(builder.Configuration);

builder.Services.AddDbContext<AurixMerkezDbContext>(options =>
    options.UseNpgsql(merkezBaglanti));

var jwtAdminSecret = GizliAyarOkuyucu.JwtAdminSecretAl(builder.Configuration);
var jwtFirmaSecret = GizliAyarOkuyucu.JwtFirmaSecretAl(builder.Configuration);
GizliAyarOkuyucu.JwtSecretUzunlugunuDogrula(jwtAdminSecret, "Jwt:AdminSecret");
GizliAyarOkuyucu.JwtSecretUzunlugunuDogrula(jwtFirmaSecret, "Jwt:FirmaSecret");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer bulunamadı.");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience bulunamadı.");
var jwtClientAudience = builder.Configuration["Jwt:ClientAudience"] ?? "Aurix.Client";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtAdminSecret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        JwtYetkiOlaylari.Yapilandir(options);
    })
    .AddJwtBearer("FirmaBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtClientAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtFirmaSecret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        JwtYetkiOlaylari.YapilandirFirma(options);
    });

builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, AurixAuthorizationSonucHandler>();

builder.Services.AddAuthorization(options =>
{
    // Firma JWT + authenticated (tenant subdomain/X-AltAlanAdi ile çözülür; FirmaId claim kimlik/uyum)
    options.AddPolicy("FirmaKullanici", policy =>
        policy.AddAuthenticationSchemes("FirmaBearer")
            .RequireAuthenticatedUser()
            .RequireClaim("FirmaId"));

    // Firma yöneticisi seviyesi (rol claim)
    options.AddPolicy("FirmaYoneticisi", policy =>
        policy.AddAuthenticationSchemes("FirmaBearer")
            .RequireAuthenticatedUser()
            .RequireClaim("FirmaId")
            .RequireAssertion(ctx => YetkiSeviyeleri.FirmaYoneticisiMi(ctx.User)));

    // Yalnızca Admin JWT (FirmaBearer kabul edilmez)
    options.AddPolicy("SistemYoneticisi", policy =>
        policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .RequireClaim("SistemYoneticisiId"));

    // Varsayılan: Admin JWT + SistemYoneticisi claim
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .RequireClaim("SistemYoneticisiId")
        .Build();
});

builder.Services.AddScoped<IFirmaRepository, FirmaRepository>();
builder.Services.AddScoped<IFirmaYonetimServisi, FirmaYonetimServisi>();
builder.Services.AddSingleton<FirmaDatabaseOlusturucu>();
builder.Services.AddSingleton<FirmaSemaOlusturucu>();
builder.Services.AddScoped<IFirmaSemaOlusturmaServisi, FirmaSemaOlusturmaServisi>();
builder.Services.AddScoped<IFirmaDbMigrasyonServisi, FirmaDbMigrasyonServisi>();
builder.Services.AddSingleton<IFirmaMigrasyonDosyaOkuyucu, FirmaMigrasyonDosyaOkuyucu>();
builder.Services.AddScoped<IFirmaSubeSyncKontrolServisi, FirmaSubeSyncKontrolServisi>();
builder.Services.AddScoped<IFirmaOlusturmaServisi, FirmaOlusturmaServisi>();
builder.Services.AddScoped<ILisansRepository, LisansRepository>();
builder.Services.AddScoped<ILisansYonetimServisi, LisansYonetimServisi>();
builder.Services.AddScoped<ILisansPaketiRepository, LisansPaketiRepository>();
builder.Services.AddScoped<ILisansPaketiYonetimServisi, LisansPaketiYonetimServisi>();
builder.Services.AddScoped<ISistemYoneticisiRepository, SistemYoneticisiRepository>();
builder.Services.AddScoped<ISistemYoneticisiYonetimServisi, SistemYoneticisiYonetimServisi>();
builder.Services.AddScoped<IDashboardYonetimServisi, DashboardYonetimServisi>();
builder.Services.AddScoped<ISistemYoneticisiRefreshTokenServisi, SistemYoneticisiRefreshTokenServisi>();
builder.Services.AddScoped<IKimlikDogrulamaServisi, KimlikDogrulamaServisi>();
builder.Services.AddScoped<IFirmaBulmaServisi, FirmaBulmaServisi>();
builder.Services.AddScoped<IFirmaDatabaseBaglantiServisi, FirmaDatabaseBaglantiServisi>();
builder.Services.AddScoped<IFirmaDbBaglantiFabrikasi, FirmaDbBaglantiFabrikasi>();
builder.Services.AddScoped<IFirmaDbTransactionServisi, FirmaDbTransactionServisi>();
builder.Services.AddScoped<IFirmaTokenServisi, FirmaTokenServisi>();
builder.Services.AddScoped<IFirmaRefreshTokenServisi, FirmaRefreshTokenServisi>();
builder.Services.AddScoped<IFirmaJwtGuvenlikServisi, FirmaJwtGuvenlikServisi>();
builder.Services.AddScoped<IFirmaKimlikDogrulamaServisi, FirmaKimlikDogrulamaServisi>();
builder.Services.AddScoped<IGuncellemeRepository, GuncellemeRepository>();
builder.Services.AddScoped<IGuncellemeYonetimServisi, GuncellemeYonetimServisi>();
builder.Services.AddScoped<ISistemAyarRepository, SistemAyarRepository>();
builder.Services.AddScoped<ISistemAyarYonetimServisi, SistemAyarYonetimServisi>();
builder.Services.AddScoped<ISistemLogRepository, SistemLogRepository>();
builder.Services.AddScoped<ISistemLogServisi, SistemLogServisi>();
builder.Services.AddScoped<IFirmaSubeRepository, FirmaSubeRepository>();
builder.Services.AddScoped<IFirmaSubeSenkronServisi, FirmaSubeSenkronServisi>();
builder.Services.AddScoped<IFirmaSubeYonetimServisi, FirmaSubeYonetimServisi>();
builder.Services.AddScoped<IFirmaOturumBaglantiServisi, FirmaOturumBaglantiServisi>();
builder.Services.AddScoped<IFirmaKullaniciRepository, FirmaKullaniciRepository>();
builder.Services.AddScoped<IKullaniciTercihiRepository, KullaniciTercihiRepository>();
builder.Services.AddScoped<IFirmaRolRepository, FirmaRolRepository>();
builder.Services.AddScoped<ICariRepository, CariRepository>();
builder.Services.AddScoped<ICariGrubuRepository, CariGrubuRepository>();
builder.Services.AddScoped<IFiyatListesiRepository, FiyatListesiRepository>();
builder.Services.AddScoped<IUrunRepository, UrunRepository>();
builder.Services.AddScoped<ITamirRepository, TamirRepository>();
builder.Services.AddScoped<IStokRepository, StokRepository>();
builder.Services.AddScoped<IKasaRepository, KasaRepository>();
builder.Services.AddScoped<IBankaHesapRepository, BankaHesapRepository>();
builder.Services.AddScoped<ISatisRepository, SatisRepository>();
builder.Services.AddScoped<IAlisRepository, AlisRepository>();
builder.Services.AddScoped<IKurRepository, KurRepository>();
builder.Services.AddScoped<ICekSenetRepository, CekSenetRepository>();
builder.Services.AddScoped<IUyariRepository, UyariRepository>();
builder.Services.AddScoped<ISiparisEmanetRepository, SiparisEmanetRepository>();
builder.Services.AddScoped<IGiderPusulasiRepository, GiderPusulasiRepository>();
builder.Services.AddScoped<IMasakRaporRepository, MasakRaporRepository>();
builder.Services.Configure<EpostaAyarlari>(builder.Configuration.GetSection(EpostaAyarlari.BolumAdi));
builder.Services.AddSingleton<IEpostaGondericiServisi, SmtpEpostaGondericiServisi>();
builder.Services.AddScoped<IFirmaSifreSifirlamaServisi, FirmaSifreSifirlamaServisi>();
builder.Services.AddScoped<IMasakRaporServisi, MasakRaporServisi>();
builder.Services.AddScoped<IGiderPusulasiYonetimServisi, GiderPusulasiYonetimServisi>();
builder.Services.AddScoped<IStokSayimRepository, StokSayimRepository>();
builder.Services.AddScoped<IKonsinyeRepository, KonsinyeRepository>();
builder.Services.AddScoped<IMasrafRepository, MasrafRepository>();
builder.Services.AddScoped<IDovizCevrimRepository, DovizCevrimRepository>();
builder.Services.AddScoped<IKarmaIslemRepository, KarmaIslemRepository>();
builder.Services.AddScoped<IHavaleIstegiRepository, HavaleIstegiRepository>();
builder.Services.AddScoped<IGunSonuRepository, GunSonuRepository>();
builder.Services.AddScoped<IPersonelHedefRepository, PersonelHedefRepository>();
builder.Services.AddScoped<IKvkkRepository, KvkkRepository>();
builder.Services.AddScoped<ICekSenetYonetimServisi, CekSenetYonetimServisi>();
builder.Services.AddScoped<ISiparisEmanetYonetimServisi, SiparisEmanetYonetimServisi>();
builder.Services.AddScoped<IStokSayimYonetimServisi, StokSayimYonetimServisi>();
builder.Services.AddScoped<IKonsinyeYonetimServisi, KonsinyeYonetimServisi>();
builder.Services.AddScoped<IMasrafYonetimServisi, MasrafYonetimServisi>();
builder.Services.AddScoped<IDovizCevrimYonetimServisi, DovizCevrimYonetimServisi>();
builder.Services.AddScoped<IKarmaIslemYonetimServisi, KarmaIslemYonetimServisi>();
builder.Services.AddScoped<IHavaleIstegiYonetimServisi, HavaleIstegiYonetimServisi>();
builder.Services.AddScoped<IGunSonuYonetimServisi, GunSonuYonetimServisi>();
builder.Services.AddScoped<IPersonelHedefYonetimServisi, PersonelHedefYonetimServisi>();
builder.Services.AddScoped<IKvkkYonetimServisi, KvkkYonetimServisi>();
builder.Services.AddScoped<IRaporRepository, RaporRepository>();
builder.Services.AddScoped<IRaporDisaAktarmaServisi, Aurix.Infrastructure.Export.RaporDisaAktarmaServisi>();
builder.Services.AddScoped<ICariYonetimServisi, CariYonetimServisi>();
builder.Services.AddScoped<ICariGrubuYonetimServisi, CariGrubuYonetimServisi>();
builder.Services.AddScoped<IUrunYonetimServisi, UrunYonetimServisi>();
builder.Services.AddScoped<IUrunFiyatlandirmaServisi, UrunFiyatlandirmaServisi>();
builder.Services.AddScoped<IFiyatListesiYonetimServisi, FiyatListesiYonetimServisi>();
builder.Services.AddScoped<IFiyatBelirlemeServisi, FiyatBelirlemeServisi>();
builder.Services.AddScoped<ITamirYonetimServisi, TamirYonetimServisi>();
builder.Services.AddScoped<IStokYonetimServisi, StokYonetimServisi>();
builder.Services.AddScoped<IKasaYonetimServisi, KasaYonetimServisi>();
builder.Services.AddScoped<IBankaYonetimServisi, BankaYonetimServisi>();
builder.Services.AddScoped<ISatisYonetimServisi, SatisYonetimServisi>();
builder.Services.AddScoped<IAlisYonetimServisi, AlisYonetimServisi>();
builder.Services.AddScoped<IKurYonetimServisi, KurYonetimServisi>();
builder.Services.AddScoped<IRaporYonetimServisi, RaporYonetimServisi>();
builder.Services.AddScoped<IFirmaKullaniciYonetimServisi, FirmaKullaniciYonetimServisi>();
builder.Services.AddScoped<IFirmaRolYonetimServisi, FirmaRolYonetimServisi>();
builder.Services.AddScoped<IFirmaYetkiYonetimServisi, FirmaYetkiYonetimServisi>();
builder.Services.AddScoped<IFirmaOturumSubeServisi, FirmaOturumSubeServisi>();
builder.Services.AddScoped<IFirmaAyarYonetimServisi, FirmaAyarYonetimServisi>();
builder.Services.Configure<DosyaDepolamaAyarlari>(
    builder.Configuration.GetSection(DosyaDepolamaAyarlari.Bolum));
builder.Services.Configure<YedeklemeAyarlari>(
    builder.Configuration.GetSection(YedeklemeAyarlari.Bolum));
builder.Services.AddScoped<IDosyaRepository, DosyaRepository>();
builder.Services.AddScoped<IDosyaService, DosyaService>();
builder.Services.AddScoped<IBildirimRepository, BildirimRepository>();
builder.Services.AddScoped<IBildirimService, BildirimService>();
builder.Services.AddScoped<IHataLogRepository, HataLogRepository>();
builder.Services.AddScoped<IHataLogService, HataLogService>();
builder.Services.AddScoped<IYedekKayitRepository, YedekKayitRepository>();
builder.Services.AddScoped<IYedeklemeService, YedeklemeService>();
builder.Services.AddScoped<IYedeklemeAyarRepository, YedeklemeAyarRepository>();
builder.Services.AddScoped<IYedeklemeAyarService, YedeklemeAyarService>();
builder.Services.AddHostedService<YedeklemeZamanlayiciServisi>();
builder.Services.AddHostedService<Aurix.Infrastructure.Muhasebe.MuhasebeGonderimArkaPlanServisi>();
builder.Services.AddHostedService<Aurix.Infrastructure.DisServisler.KurOtomatikGuncellemeServisi>();
builder.Services.AddExceptionHandler<Aurix.Api.Middleware.GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Merkez DB versiyonlu migration (Program.cs içinde kalıcı ALTER yok)
await using (var semaScope = app.Services.CreateAsyncScope())
{
    var merkezMigrasyon = semaScope.ServiceProvider.GetRequiredService<IMerkezMigrasyonCalistirici>();
    var sonuc = await merkezMigrasyon.UygulaEksikleriAsync();
    if (sonuc.Uygulananlar.Count > 0)
    {
        var logger = semaScope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("MerkezMigrasyon");
        logger.LogInformation(
            "Merkez migration: {Onceki} → {Yeni}. Uygulanan: {Liste}",
            sonuc.OncekiVersiyon,
            sonuc.YeniVersiyon,
            string.Join(", ", sonuc.Uygulananlar));
    }
}

// uploads/ public StaticFiles ile yayınlanmaz; erişim yalnızca /api/dosyalar/{id}/indir
var uploadsKok = builder.Configuration["DosyaDepolama:KokDizin"] ?? "uploads";
var uploadsTamYol = Path.IsPathRooted(uploadsKok)
    ? Path.GetFullPath(uploadsKok)
    : Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, uploadsKok));
Directory.CreateDirectory(uploadsTamYol);

app.UseExceptionHandler();
app.UseMiddleware<IstekIdMiddleware>();
app.UseMiddleware<YavasIstekMiddleware>();
app.UseCors("AurixFrontend");

if (app.Environment.IsProduction()
    && (corsAyar.IzinliOriginler is null || corsAyar.IzinliOriginler.Length == 0)
    && (corsAyar.IzinliHostSonEki is null || corsAyar.IzinliHostSonEki.Length == 0))
{
    app.Logger.LogWarning(
        "Production CORS whitelist boş (IzinliOriginler / IzinliHostSonEki). " +
        "Deploy'da Cors__IzinliOriginler__0 ve gerekirse Cors__IzinliHostSonEki__0 tanımlayın. " +
        "localhost production'da izinli değildir; AllowAnyOrigin kullanılmaz.");
}

app.UseHttpsRedirection();
app.UseMiddleware<TenantMiddleware>();
app.UseAuthentication();
app.UseMiddleware<SubeContextMiddleware>();
app.UseMiddleware<FirmaCalismaContextMiddleware>();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();

app.Run();
