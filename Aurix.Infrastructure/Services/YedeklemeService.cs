using System.Diagnostics;
using System.Text;
using Aurix.Infrastructure.Data;
using Aurix.Application.DTOs;
using Aurix.Infrastructure.FirmaDatabase;
using Aurix.Domain.Entities;
using Aurix.Application.Options;
using Aurix.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Aurix.Infrastructure.Services;

public interface IYedeklemeService
{
    Task<(YedekKayitDto? Kayit, string? Hata)> YedekAlAsync(YedekAlDto istek, int? olusturanKullaniciId);
    Task<SayfalamaYanit<YedekKayitDto>> ListeleSayfaliAsync(YedekFiltreDto filtre);
    Task<List<YedekKayitDto>> ListeleAsync(YedekFiltreDto filtre);
    Task<(FileStream? Stream, string? DosyaAdi, string? ContentType, string? Hata)> IndirAsync(Guid id);
    Task<(bool Basarili, string? Hata)> SilAsync(Guid id);
    Task<YedekGeriYuklemeHazirlikDto?> GeriYuklemeHazirlaAsync(Guid id);
}

public class YedeklemeService : IYedeklemeService
{
    private readonly IYedekKayitRepository _repository;
    private readonly AurixMerkezDbContext _db;
    private readonly FirmaDatabaseOlusturucu _databaseOlusturucu;
    private readonly YedeklemeAyarlari _ayarlar;
    private readonly IWebHostEnvironment _ortam;
    private readonly IConfiguration _configuration;
    private readonly ILogger<YedeklemeService> _logger;

    public YedeklemeService(
        IYedekKayitRepository repository,
        AurixMerkezDbContext db,
        FirmaDatabaseOlusturucu databaseOlusturucu,
        IOptions<YedeklemeAyarlari> ayarlar,
        IWebHostEnvironment ortam,
        IConfiguration configuration,
        ILogger<YedeklemeService> logger)
    {
        _repository = repository;
        _db = db;
        _databaseOlusturucu = databaseOlusturucu;
        _ayarlar = ayarlar.Value;
        _ortam = ortam;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<SayfalamaYanit<YedekKayitDto>> ListeleSayfaliAsync(YedekFiltreDto filtre)
    {
        var sayfaSonuc = await _repository.ListeleSayfaliAsync(filtre);
        return new SayfalamaYanit<YedekKayitDto>
        {
            ToplamKayit = sayfaSonuc.ToplamKayit,
            Sayfa = sayfaSonuc.Sayfa,
            SayfaBoyutu = sayfaSonuc.SayfaBoyutu,
            ToplamSayfa = sayfaSonuc.ToplamSayfa,
            Veriler = sayfaSonuc.Veriler.Select(DtoCevir).ToList()
        };
    }

    public async Task<List<YedekKayitDto>> ListeleAsync(YedekFiltreDto filtre)
    {
        var liste = await _repository.ListeleAsync(filtre);
        return liste.Select(DtoCevir).ToList();
    }

    public async Task<(YedekKayitDto? Kayit, string? Hata)> YedekAlAsync(
        YedekAlDto istek,
        int? olusturanKullaniciId)
    {
        var tur = string.IsNullOrWhiteSpace(istek.YedekTuru)
            ? YedekTurleri.Manuel
            : istek.YedekTuru.Trim();

        if (!YedekTurleri.Tum.Contains(tur))
        {
            return (null, "Geçersiz yedek türü. Manuel veya Otomatik olmalı.");
        }

        string veritabaniAdi;
        string baglantiDizesi;
        string goreliKlasor;
        int? firmaId = istek.FirmaId;

        if (firmaId is null || firmaId <= 0)
        {
            firmaId = null;
            baglantiDizesi = _configuration["BaglantiDizeleri:MerkezVeritabani"]
                ?? throw new InvalidOperationException("Merkez bağlantı dizesi yok.");
            veritabaniAdi = new NpgsqlConnectionStringBuilder(baglantiDizesi).Database
                ?? "aurix_merkez";
            goreliKlasor = "merkez";
        }
        else
        {
            var firma = await _db.Firma.AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == firmaId.Value);
            if (firma is null)
            {
                return (null, "Firma bulunamadı.");
            }

            if (string.IsNullOrWhiteSpace(firma.VeritabaniAdi))
            {
                return (null, "Firma veritabanı adı tanımlı değil.");
            }

            veritabaniAdi = firma.VeritabaniAdi;
            baglantiDizesi = _databaseOlusturucu.BaglantiDizesiOlustur(veritabaniAdi);
            goreliKlasor = Path.Combine("firmalar", firma.Id.ToString()).Replace('\\', '/');
        }

        var zaman = DateTime.UtcNow;
        var dosyaAdi = $"{zaman:yyyy-MM-dd_HHmmss}_backup.dump";
        var goreliYol = $"{goreliKlasor}/{dosyaAdi}";

        var kayit = new YedekKayit
        {
            Id = Guid.NewGuid(),
            FirmaId = firmaId,
            DosyaAdi = dosyaAdi,
            DosyaYolu = goreliYol,
            DosyaBoyutu = 0,
            YedekTuru = tur,
            Durum = YedekDurumlari.DevamEdiyor,
            OlusturmaTarihi = zaman,
            OlusturanKullaniciId = olusturanKullaniciId,
            HataMesaji = string.Empty
        };

        await _repository.EkleAsync(kayit);

        try
        {
            var kok = KokDizinCozumle();
            var hedefKlasor = GuvenliKlasorYolu(kok, goreliKlasor);
            if (hedefKlasor is null)
            {
                throw new InvalidOperationException("Yedek klasör yolu güvenlik kontrolünden geçemedi.");
            }

            Directory.CreateDirectory(hedefKlasor);
            var tamYol = Path.Combine(hedefKlasor, dosyaAdi);

            var (basarili, hataCikti) = await PgDumpCalistirAsync(baglantiDizesi, tamYol);
            if (!basarili)
            {
                kayit.Durum = YedekDurumlari.Hata;
                kayit.HataMesaji = Truncate(HassasTemizle(hataCikti), 2000);
                kayit.TamamlanmaTarihi = DateTime.UtcNow;
                await _repository.GuncelleAsync(kayit);
                return (DtoCevir(kayit), kayit.HataMesaji);
            }

            var bilgi = new FileInfo(tamYol);
            kayit.DosyaBoyutu = bilgi.Exists ? bilgi.Length : 0;
            kayit.Durum = YedekDurumlari.Tamamlandi;
            kayit.TamamlanmaTarihi = DateTime.UtcNow;
            kayit.HataMesaji = string.Empty;
            await _repository.GuncelleAsync(kayit);

            _logger.LogInformation(
                "Yedek tamamlandı. Id={Id}, Hedef={Hedef}, Boyut={Boyut}",
                kayit.Id,
                firmaId.HasValue ? $"firma:{firmaId}" : "merkez",
                kayit.DosyaBoyutu);

            return (DtoCevir(await _repository.GetirAsync(kayit.Id) ?? kayit), null);
        }
        catch (Exception ex)
        {
            kayit.Durum = YedekDurumlari.Hata;
            kayit.HataMesaji = Truncate(HassasTemizle(ex.Message), 2000);
            kayit.TamamlanmaTarihi = DateTime.UtcNow;
            await _repository.GuncelleAsync(kayit);
            _logger.LogError(ex, "Yedek alma başarısız. Id={Id}", kayit.Id);
            return (DtoCevir(kayit), "Yedek alma sırasında hata oluştu.");
        }
    }

    public async Task<(FileStream? Stream, string? DosyaAdi, string? ContentType, string? Hata)> IndirAsync(
        Guid id)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return (null, null, null, "Yedek kaydı bulunamadı.");
        }

        if (kayit.Durum != YedekDurumlari.Tamamlandi)
        {
            return (null, null, null, "Yalnızca tamamlanmış yedekler indirilebilir.");
        }

        var tamYol = GuvenliDosyaYolu(KokDizinCozumle(), kayit.DosyaYolu);
        if (tamYol is null || !File.Exists(tamYol))
        {
            return (null, null, null, "Yedek dosyası bulunamadı.");
        }

        var stream = new FileStream(tamYol, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (stream, kayit.DosyaAdi, "application/octet-stream", null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(Guid id)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return (false, "Yedek kaydı bulunamadı.");
        }

        var tamYol = GuvenliDosyaYolu(KokDizinCozumle(), kayit.DosyaYolu);
        if (tamYol is not null && File.Exists(tamYol))
        {
            try
            {
                File.Delete(tamYol);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Yedek dosyası silinemedi: {Yol}", kayit.DosyaYolu);
            }
        }

        await _repository.SilAsync(kayit);
        return (true, null);
    }

    public async Task<YedekGeriYuklemeHazirlikDto?> GeriYuklemeHazirlaAsync(Guid id)
    {
        var kayit = await _repository.GetirAsync(id);
        if (kayit is null)
        {
            return null;
        }

        var tamYol = GuvenliDosyaYolu(KokDizinCozumle(), kayit.DosyaYolu);
        var dosyaVar = tamYol is not null && File.Exists(tamYol);
        var pgRestore = AracYoluBul(_ayarlar.PgRestoreYolu, "pg_restore");

        var hazirMi = kayit.Durum == YedekDurumlari.Tamamlandi && dosyaVar && pgRestore is not null;
        var mesaj = hazirMi
            ? "Yedek pg_restore için hazır. Geri yükleme işlemi ayrı onay ile çalıştırılmalıdır."
            : !dosyaVar
                ? "Yedek dosyası diskte bulunamadı."
                : kayit.Durum != YedekDurumlari.Tamamlandi
                    ? "Yedek tamamlanmamış; geri yükleme yapılamaz."
                    : "pg_restore bulunamadı. Yedekleme:PgRestoreYolu ayarını kontrol edin.";

        return new YedekGeriYuklemeHazirlikDto
        {
            Id = kayit.Id,
            HazirMi = hazirMi,
            Mesaj = mesaj,
            DosyaAdi = kayit.DosyaAdi,
            DosyaBoyutu = kayit.DosyaBoyutu
        };
    }

    private async Task<(bool Basarili, string Hata)> PgDumpCalistirAsync(
        string baglantiDizesi,
        string hedefDosya)
    {
        var pgDump = AracYoluBul(_ayarlar.PgDumpYolu, "pg_dump");
        if (pgDump is null)
        {
            return (false,
                "pg_dump bulunamadı. PostgreSQL client araçlarını kurun veya appsettings.json içinde Yedekleme:PgDumpYolu değerine pg_dump.exe tam yolunu yazın (örn. C:\\\\Program Files\\\\PostgreSQL\\\\16\\\\bin\\\\pg_dump.exe).");
        }

        var builder = new NpgsqlConnectionStringBuilder(baglantiDizesi);
        var args =
            $"-h \"{builder.Host}\" -p {builder.Port} -U \"{builder.Username}\" " +
            $"-d \"{builder.Database}\" -Fc -f \"{hedefDosya}\"";

        var psi = new ProcessStartInfo
        {
            FileName = pgDump,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        psi.Environment["PGPASSWORD"] = builder.Password ?? string.Empty;

        using var process = new Process { StartInfo = psi };
        var stderr = new StringBuilder();
        process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data)) stderr.AppendLine(e.Data);
        };

        process.Start();
        process.BeginErrorReadLine();
        var stdout = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            var hata = stderr.ToString();
            if (string.IsNullOrWhiteSpace(hata)) hata = stdout;
            if (string.IsNullOrWhiteSpace(hata)) hata = $"pg_dump çıkış kodu: {process.ExitCode}";
            return (false, hata);
        }

        return (true, string.Empty);
    }

    private string KokDizinCozumle()
    {
        var kok = string.IsNullOrWhiteSpace(_ayarlar.KokDizin) ? "backups" : _ayarlar.KokDizin.Trim();
        if (Path.IsPathRooted(kok))
        {
            return kok;
        }

        return Path.GetFullPath(Path.Combine(_ortam.ContentRootPath, kok));
    }

    private static string? GuvenliKlasorYolu(string kok, string goreliKlasor)
    {
        var birlesik = Path.GetFullPath(Path.Combine(kok, goreliKlasor.Replace('/', Path.DirectorySeparatorChar)));
        var kokTam = Path.GetFullPath(kok);
        if (!birlesik.StartsWith(kokTam, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return birlesik;
    }

    private static string? GuvenliDosyaYolu(string kok, string goreliYol)
    {
        if (string.IsNullOrWhiteSpace(goreliYol) ||
            goreliYol.Contains("..", StringComparison.Ordinal) ||
            Path.IsPathRooted(goreliYol))
        {
            return null;
        }

        var birlesik = Path.GetFullPath(Path.Combine(kok, goreliYol.Replace('/', Path.DirectorySeparatorChar)));
        var kokTam = Path.GetFullPath(kok);
        if (!birlesik.StartsWith(kokTam + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(birlesik, kokTam, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return birlesik;
    }

    private static string? AracYoluBul(string? yapilandirma, string aracAdi)
    {
        if (!string.IsNullOrWhiteSpace(yapilandirma))
        {
            var yapilandirmaYol = yapilandirma.Trim().Trim('"');
            if (File.Exists(yapilandirmaYol)) return yapilandirmaYol;
        }

        var exeAdi = OperatingSystem.IsWindows() ? $"{aracAdi}.exe" : aracAdi;

        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (var dilim in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var aday = Path.Combine(dilim.Trim().Trim('"'), exeAdi);
            if (File.Exists(aday)) return aday;
        }

        var pgBin = Environment.GetEnvironmentVariable("PGBIN")
            ?? Environment.GetEnvironmentVariable("POSTGRES_HOME");
        if (!string.IsNullOrWhiteSpace(pgBin))
        {
            var aday = Path.Combine(pgBin.Trim().Trim('"'), exeAdi);
            if (File.Exists(aday)) return aday;
            aday = Path.Combine(pgBin.Trim().Trim('"'), "bin", exeAdi);
            if (File.Exists(aday)) return aday;
        }

        if (OperatingSystem.IsWindows())
        {
            var adayKlasorler = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                @"C:\PostgreSQL",
                @"C:\Program Files\PostgreSQL",
                @"C:\psql",
            };

            foreach (var kok in adayKlasorler.Where(Directory.Exists).Distinct())
            {
                try
                {
                    var bulunan = Directory.GetFiles(kok, exeAdi, SearchOption.AllDirectories)
                        .OrderByDescending(x => x)
                        .FirstOrDefault();
                    if (bulunan is not null) return bulunan;
                }
                catch
                {
                    /* erişim yoksa atla */
                }
            }
        }

        return null;
    }

    private static YedekKayitDto DtoCevir(YedekKayit y) => new()
    {
        Id = y.Id,
        FirmaId = y.FirmaId,
        FirmaAdi = y.FirmaId is null ? "Merkez (aurix_merkez)" : (y.Firma?.FirmaAdi ?? "—"),
        DosyaAdi = y.DosyaAdi,
        DosyaBoyutu = y.DosyaBoyutu,
        YedekTuru = y.YedekTuru,
        Durum = y.Durum,
        OlusturmaTarihi = y.OlusturmaTarihi,
        TamamlanmaTarihi = y.TamamlanmaTarihi,
        HataMesaji = string.IsNullOrWhiteSpace(y.HataMesaji) ? null : y.HataMesaji
    };

    private static string HassasTemizle(string? metin) =>
        Helpers.HassasVeriTemizleyici.Temizle(metin);

    private static string Truncate(string deger, int max) =>
        deger.Length <= max ? deger : deger[..max];
}
