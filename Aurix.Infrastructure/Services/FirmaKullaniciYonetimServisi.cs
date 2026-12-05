using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaKullaniciYonetimServisi
{
    Task<SayfalamaYanit<FirmaKullaniciDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20);
    Task<FirmaKullaniciDto?> GetirAsync(ClaimsPrincipal kullanici, int id);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> OlusturAsync(ClaimsPrincipal kullanici, FirmaKullaniciOlusturDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> GuncelleAsync(ClaimsPrincipal kullanici, int id, FirmaKullaniciGuncelleDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> SifreDegistirAsync(ClaimsPrincipal kullanici, int id, FirmaKullaniciSifreDto dto);
    Task<(FirmaKullaniciDto? Kayit, string? Hata)> PasifYapAsync(ClaimsPrincipal kullanici, int id);
    Task<string?> KendiSifresiniDegistirAsync(ClaimsPrincipal kullanici, string mevcutSifre, string yeniSifre);
}

public class FirmaKullaniciYonetimServisi : IFirmaKullaniciYonetimServisi
{
    private readonly IFirmaKullaniciRepository _kullaniciRepository;
    private readonly IFirmaOturumBaglantiServisi _oturumBaglanti;
    private readonly IFirmaJwtGuvenlikServisi _jwtGuvenlik;
    private readonly AurixMerkezDbContext _db;

    public FirmaKullaniciYonetimServisi(
        IFirmaKullaniciRepository kullaniciRepository,
        IFirmaOturumBaglantiServisi oturumBaglanti,
        IFirmaJwtGuvenlikServisi jwtGuvenlik,
        AurixMerkezDbContext db)
    {
        _kullaniciRepository = kullaniciRepository;
        _oturumBaglanti = oturumBaglanti;
        _jwtGuvenlik = jwtGuvenlik;
        _db = db;
    }

    public async Task<SayfalamaYanit<FirmaKullaniciDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var (liste, toplam) = await _kullaniciRepository.ListeleAsync(kullanici, b, (s - 1) * b);
        var listeMutable = liste.ToList();

        if (listeMutable.Count > 0)
        {
            await SubeleriTopluDoldurAsync(kullanici, firmaId, listeMutable);
        }

        return SayfalamaYardimcisi.Olustur(listeMutable, toplam, s, b);
    }

    public async Task<FirmaKullaniciDto?> GetirAsync(ClaimsPrincipal kullanici, int id)
    {
        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var kayit = await _kullaniciRepository.GetirAsync(kullanici, id);
        if (kayit is null)
        {
            return null;
        }

        await SubeleriTopluDoldurAsync(kullanici, firmaId, [kayit]);
        return kayit;
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> OlusturAsync(
        ClaimsPrincipal kullanici,
        FirmaKullaniciOlusturDto dto)
    {
        var dogrulama = Dogrula(dto.AdSoyad, dto.Email, dto.RolIdleri, dto.SubeIdleri, dto.Sifre, sifreZorunlu: true);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(kullanici, firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

        if (await _kullaniciRepository.EmailVarMiAsync(kullanici, dto.Email.Trim(), null))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        var rolHata = await RolleriDogrulaAsync(kullanici, dto.RolIdleri);
        if (rolHata is not null)
        {
            return (null, rolHata);
        }

        var varsayilanSubeId = dto.SubeIdleri.Distinct().First();
        var kullaniciId = await _kullaniciRepository.OlusturAsync(
            kullanici,
            dto.AdSoyad.Trim(),
            dto.Email.Trim(),
            SifreYardimcisi.Hashle(dto.Sifre),
            dto.AktifMi,
            varsayilanSubeId,
            dto.RolIdleri,
            dto.SubeIdleri);

        var kayit = await GetirAsync(kullanici, kullaniciId);
        return (kayit, null);
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaKullaniciGuncelleDto dto)
    {
        var dogrulama = Dogrula(dto.AdSoyad, dto.Email, dto.RolIdleri, dto.SubeIdleri, null, sifreZorunlu: false);
        if (dogrulama is not null)
        {
            return (null, dogrulama);
        }

        var firmaId = await _oturumBaglanti.FirmaIdAlAsync(kullanici);
        var subeHata = await SubeleriDogrulaAsync(kullanici, firmaId, dto.SubeIdleri);
        if (subeHata is not null)
        {
            return (null, subeHata);
        }

        if (await _kullaniciRepository.GetirAsync(kullanici, id) is null)
        {
            return (null, null);
        }

        if (await _kullaniciRepository.EmailVarMiAsync(kullanici, dto.Email.Trim(), id))
        {
            return (null, "Bu e-posta adresi zaten kullanılıyor.");
        }

        var rolHata = await RolleriDogrulaAsync(kullanici, dto.RolIdleri);
        if (rolHata is not null)
        {
            return (null, rolHata);
        }

        var varsayilanSubeId = dto.SubeIdleri.Distinct().First();
        await _kullaniciRepository.GuncelleAsync(
            kullanici,
            id,
            dto.AdSoyad.Trim(),
            dto.Email.Trim(),
            dto.AktifMi,
            varsayilanSubeId,
            dto.SubeIdleri,
            dto.RolIdleri);

        // Rol / şube / aktiflik değişince eski JWT ve refresh geçersiz
        await _jwtGuvenlik.YetkiSurumuArtirAsync(id);
        return (await GetirAsync(kullanici, id), null);
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> SifreDegistirAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaKullaniciSifreDto dto)
    {
        var sifreHata = SifreYardimcisi.PolitikaKontrolEt(dto.YeniSifre);
        if (sifreHata is not null)
        {
            return (null, sifreHata);
        }

        if (await _kullaniciRepository.GetirAsync(kullanici, id) is null)
        {
            return (null, null);
        }

        await _kullaniciRepository.SifreHashGuncelleAsync(
            kullanici,
            id,
            SifreYardimcisi.Hashle(dto.YeniSifre));

        await _jwtGuvenlik.YetkiSurumuArtirAsync(id);
        return (await GetirAsync(kullanici, id), null);
    }

    /// <summary>Oturum açmış kullanıcının kendi parolasını (mevcut parolayı doğrulayarak) değiştirir. Hata varsa mesaj döner.</summary>
    public async Task<string?> KendiSifresiniDegistirAsync(
        ClaimsPrincipal kullanici,
        string mevcutSifre,
        string yeniSifre)
    {
        if (KimlikYardimcisi.KullaniciIdAl(kullanici) is not int id)
        {
            return "Oturum bilgisi doğrulanamadı.";
        }

        if (string.IsNullOrEmpty(mevcutSifre))
        {
            return "Mevcut parola zorunludur.";
        }

        var politikaHata = SifreYardimcisi.PolitikaKontrolEt(yeniSifre);
        if (politikaHata is not null)
        {
            return politikaHata;
        }

        var hash = await _kullaniciRepository.SifreHashGetirAsync(kullanici, id);
        if (string.IsNullOrEmpty(hash) || !SifreYardimcisi.Dogrula(mevcutSifre, hash))
        {
            return "Mevcut parola hatalı.";
        }

        await _kullaniciRepository.SifreHashGuncelleAsync(kullanici, id, SifreYardimcisi.Hashle(yeniSifre));
        await _jwtGuvenlik.YetkiSurumuArtirAsync(id);
        return null;
    }

    public async Task<(FirmaKullaniciDto? Kayit, string? Hata)> PasifYapAsync(ClaimsPrincipal kullanici, int id)
    {
        var oturumKullaniciId = KimlikYardimcisi.KullaniciIdAl(kullanici);
        if (oturumKullaniciId == id)
        {
            return (null, "Kendi hesabınızı pasif yapamazsınız.");
        }

        if (await _kullaniciRepository.GetirAsync(kullanici, id) is null)
        {
            return (null, null);
        }

        await _kullaniciRepository.PasifYapAsync(kullanici, id);
        await _jwtGuvenlik.YetkiSurumuArtirAsync(id);
        return (await GetirAsync(kullanici, id), null);
    }

    private static string? Dogrula(
        string adSoyad,
        string email,
        List<int> rolIdleri,
        List<int> subeIdleri,
        string? sifre,
        bool sifreZorunlu)
    {
        if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(email))
        {
            return "Ad Soyad ve Email zorunludur.";
        }

        if (rolIdleri.Count == 0)
        {
            return "En az bir rol seçilmelidir.";
        }

        if (subeIdleri.Count == 0)
        {
            return "Kullanıcı en az bir şubeye bağlı olmalıdır.";
        }

        if (sifreZorunlu)
        {
            var sifreHata = SifreYardimcisi.PolitikaKontrolEt(sifre);
            if (sifreHata is not null)
            {
                return sifreHata;
            }
        }

        return null;
    }

    private async Task<string?> SubeleriDogrulaAsync(
        ClaimsPrincipal kullanici,
        int firmaId,
        List<int> subeIdleri)
    {
        var benzersiz = subeIdleri.Distinct().ToArray();
        var sayi = await _kullaniciRepository.AktifSubeSayisiniDeneAsync(kullanici, benzersiz);
        if (sayi.HasValue)
        {
            if (sayi.Value != benzersiz.Length)
            {
                return "Seçilen şubelerden biri geçersiz veya pasif.";
            }

            return null;
        }

        var aktifSubeler = await _db.FirmaSube
            .AsNoTracking()
            .Where(s => s.FirmaId == firmaId && s.AktifMi && benzersiz.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        if (aktifSubeler.Count != benzersiz.Length)
        {
            return "Seçilen şubelerden biri geçersiz veya pasif.";
        }

        return null;
    }

    private async Task<string?> RolleriDogrulaAsync(ClaimsPrincipal kullanici, List<int> rolIdleri)
    {
        var sayi = await _kullaniciRepository.AktifRolSayisiAsync(kullanici, rolIdleri);
        if (sayi != rolIdleri.Distinct().Count())
        {
            return "Seçilen rollerden biri geçersiz veya pasif.";
        }

        return null;
    }

    private async Task SubeleriTopluDoldurAsync(
        ClaimsPrincipal kullanici,
        int firmaId,
        List<FirmaKullaniciDto> liste)
    {
        var ids = liste.Select(k => k.Id).ToArray();
        var map = liste.ToDictionary(k => k.Id);
        var kullaniciSube = await _kullaniciRepository.KullaniciSubeIliskileriniGetirAsync(kullanici, ids);
        if (kullaniciSube.Count == 0)
        {
            return;
        }

        var subeIdleri = kullaniciSube.Select(x => x.SubeId).Distinct().ToArray();
        var tenantAdlari = await _kullaniciRepository.SubeAdlariniDeneAsync(kullanici, subeIdleri);
        var subeAdlari = tenantAdlari is null
            ? new Dictionary<int, string>()
            : new Dictionary<int, string>(tenantAdlari);

        if (subeAdlari.Count == 0)
        {
            var merkez = await _db.FirmaSube
                .AsNoTracking()
                .Where(s => s.FirmaId == firmaId && subeIdleri.Contains(s.Id))
                .Select(s => new { s.Id, s.SubeAdi })
                .ToListAsync();
            foreach (var s in merkez)
            {
                subeAdlari[s.Id] = s.SubeAdi;
            }
        }

        foreach (var (kullaniciId, subeId) in kullaniciSube.OrderBy(x => subeAdlari.GetValueOrDefault(x.SubeId)))
        {
            if (!map.TryGetValue(kullaniciId, out var kayit) || !subeAdlari.TryGetValue(subeId, out var ad))
            {
                continue;
            }

            kayit.Subeler.Add(new FirmaKullaniciSubeDto { SubeId = subeId, SubeAdi = ad });
        }
    }
}
