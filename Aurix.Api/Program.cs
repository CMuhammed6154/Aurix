using System.Text;
using Aurix.Api.Data;
using Aurix.Api.FirmaDatabase;
using Aurix.Api.Options;
using Aurix.Api.Repositories;
using Aurix.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors(options =>
{
    options.AddPolicy("YonetimPaneli", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var merkezBaglanti = builder.Configuration["BaglantiDizeleri:MerkezVeritabani"]
    ?? throw new InvalidOperationException("Merkez veritabanı bağlantı dizesi bulunamadı.");

builder.Services.AddDbContext<AurixMerkezDbContext>(options =>
    options.UseNpgsql(merkezBaglanti));

var jwtSecret = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey bulunamadı.");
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("FirmaKullanici", policy =>
        policy.AddAuthenticationSchemes("FirmaBearer")
            .RequireAuthenticatedUser()
            .RequireClaim("FirmaId"));

    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddScoped<IFirmaRepository, FirmaRepository>();
builder.Services.AddScoped<IFirmaYonetimServisi, FirmaYonetimServisi>();
builder.Services.AddSingleton<FirmaDatabaseOlusturucu>();
builder.Services.AddSingleton<FirmaSemaOlusturucu>();
builder.Services.AddScoped<IFirmaSemaOlusturmaServisi, FirmaSemaOlusturmaServisi>();
builder.Services.AddScoped<IFirmaOlusturmaServisi, FirmaOlusturmaServisi>();
builder.Services.AddScoped<ILisansRepository, LisansRepository>();
builder.Services.AddScoped<ILisansYonetimServisi, LisansYonetimServisi>();
builder.Services.AddScoped<ILisansPaketiRepository, LisansPaketiRepository>();
builder.Services.AddScoped<ILisansPaketiYonetimServisi, LisansPaketiYonetimServisi>();
builder.Services.AddScoped<ISistemYoneticisiRepository, SistemYoneticisiRepository>();
builder.Services.AddScoped<ISistemYoneticisiYonetimServisi, SistemYoneticisiYonetimServisi>();
builder.Services.AddScoped<IDashboardYonetimServisi, DashboardYonetimServisi>();
builder.Services.AddScoped<IKimlikDogrulamaServisi, KimlikDogrulamaServisi>();
builder.Services.AddScoped<IFirmaBulmaServisi, FirmaBulmaServisi>();
builder.Services.AddScoped<IFirmaDatabaseBaglantiServisi, FirmaDatabaseBaglantiServisi>();
builder.Services.AddScoped<IFirmaTokenServisi, FirmaTokenServisi>();
builder.Services.AddScoped<IFirmaRefreshTokenServisi, FirmaRefreshTokenServisi>();
builder.Services.AddScoped<IFirmaKimlikDogrulamaServisi, FirmaKimlikDogrulamaServisi>();
builder.Services.AddScoped<IGuncellemeRepository, GuncellemeRepository>();
builder.Services.AddScoped<IGuncellemeYonetimServisi, GuncellemeYonetimServisi>();
builder.Services.AddScoped<ISistemAyarRepository, SistemAyarRepository>();
builder.Services.AddScoped<ISistemAyarYonetimServisi, SistemAyarYonetimServisi>();
builder.Services.AddScoped<ISistemLogRepository, SistemLogRepository>();
builder.Services.AddScoped<ISistemLogServisi, SistemLogServisi>();
builder.Services.AddScoped<IFirmaSubeRepository, FirmaSubeRepository>();
builder.Services.AddScoped<IFirmaSubeYonetimServisi, FirmaSubeYonetimServisi>();
builder.Services.AddScoped<IFirmaOturumBaglantiServisi, FirmaOturumBaglantiServisi>();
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
builder.Services.AddExceptionHandler<Aurix.Api.Middleware.GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

var uploadsKok = builder.Configuration["DosyaDepolama:KokDizin"] ?? "uploads";
var uploadsTamYol = Path.IsPathRooted(uploadsKok)
    ? Path.GetFullPath(uploadsKok)
    : Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, uploadsKok));
Directory.CreateDirectory(uploadsTamYol);

app.UseExceptionHandler();
app.UseCors("YonetimPaneli");
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsTamYol),
    RequestPath = "/uploads"
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
