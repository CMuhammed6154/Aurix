using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Domain.Entities;
using Aurix.Application.Interfaces;

namespace Aurix.Infrastructure.Services;

public interface ILisansPaketiYonetimServisi
{
    Task<SayfalamaYanit<LisansPaketiDto>> ListeleAsync(bool sadeceAktif = false, int sayfa = 1, int sayfaBoyutu = 20);
    Task<LisansPaketiDto?> GetirAsync(Guid id);
    Task<(LisansPaketiDto? Kayit, string? Hata)> OlusturAsync(LisansPaketiOlusturDto dto);
    Task<(LisansPaketiDto? Kayit, string? Hata)> GuncelleAsync(Guid id, LisansPaketiGuncelleDto dto);
    Task<(LisansPaketiDto? Kayit, string? Hata)> PasifYapAsync(Guid id);
    Task<(bool Basarili, string? Hata)> SilAsync(Guid id);
    List<string> ModulSecenekleriniGetir();
}

public class LisansPaketiYonetimServisi : ILisansPaketiYonetimServisi
{
    private readonly ILisansPaketiRepository _repository;

    public LisansPaketiYonetimServisi(ILisansPaketiRepository repository)
    {
        _repository = repository;
    }

    public List<string> ModulSecenekleriniGetir() => LisansModulYardimcisi.VarsayilanModuller.ToList();

    public async Task<SayfalamaYanit<LisansPaketiDto>> ListeleAsync(
        bool sadeceAktif = false,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        var sayfaSonuc = await _repository.ListeleSayfaliAsync(sadeceAktif, sayfa, sayfaBoyutu);
        return new SayfalamaYanit<LisansPaketiDto>
        {
            ToplamKayit = sayfaSonuc.ToplamKayit,
            Sayfa = sayfaSonuc.Sayfa,
            SayfaBoyutu = sayfaSonuc.SayfaBoyutu,
            ToplamSayfa = sayfaSonuc.ToplamSayfa,
            Veriler = sayfaSonuc.Veriler.Select(DtoyaCevir).ToList()
        };
    }

    public async Task<LisansPaketiDto?> GetirAsync(Guid id)
    {
        var paket = await _repository.GetirAsync(id);
        return paket is null ? null : DtoyaCevir(paket);
    }

    public async Task<(LisansPaketiDto? Kayit, string? Hata)> OlusturAsync(LisansPaketiOlusturDto dto)
    {
        var hata = Dogrula(dto.PaketAdi, dto.MaksimumKullaniciSayisi, dto.MaksimumSubeSayisi);
        if (hata is not null)
        {
            return (null, hata);
        }

        var paketAdi = dto.PaketAdi.Trim();
        if (await _repository.PaketAdiVarMiAsync(paketAdi))
        {
            return (null, "Bu paket adı zaten mevcut.");
        }

        var paket = new LisansPaketi
        {
            Id = Guid.NewGuid(),
            PaketAdi = paketAdi,
            Aciklama = dto.Aciklama?.Trim() ?? string.Empty,
            MaksimumKullaniciSayisi = dto.MaksimumKullaniciSayisi,
            MaksimumSubeSayisi = dto.MaksimumSubeSayisi,
            ModulListesi = LisansModulYardimcisi.ListeyiSerilestir(dto.ModulListesi),
            AktifMi = dto.AktifMi,
            OlusturmaTarihi = DateTime.UtcNow
        };

        var kayit = await _repository.EkleAsync(paket);
        return (DtoyaCevir(kayit), null);
    }

    public async Task<(LisansPaketiDto? Kayit, string? Hata)> GuncelleAsync(Guid id, LisansPaketiGuncelleDto dto)
    {
        var paket = await _repository.GetirAsync(id);
        if (paket is null)
        {
            return (null, null);
        }

        var hata = Dogrula(dto.PaketAdi, dto.MaksimumKullaniciSayisi, dto.MaksimumSubeSayisi);
        if (hata is not null)
        {
            return (null, hata);
        }

        var paketAdi = dto.PaketAdi.Trim();
        if (await _repository.PaketAdiVarMiAsync(paketAdi, id))
        {
            return (null, "Bu paket adı zaten mevcut.");
        }

        paket.PaketAdi = paketAdi;
        paket.Aciklama = dto.Aciklama?.Trim() ?? string.Empty;
        paket.MaksimumKullaniciSayisi = dto.MaksimumKullaniciSayisi;
        paket.MaksimumSubeSayisi = dto.MaksimumSubeSayisi;
        paket.ModulListesi = LisansModulYardimcisi.ListeyiSerilestir(dto.ModulListesi);
        paket.AktifMi = dto.AktifMi;
        paket.GuncellemeTarihi = DateTime.UtcNow;

        await _repository.GuncelleAsync(paket);
        return (DtoyaCevir(paket), null);
    }

    public async Task<(LisansPaketiDto? Kayit, string? Hata)> PasifYapAsync(Guid id)
    {
        var paket = await _repository.GetirAsync(id);
        if (paket is null)
        {
            return (null, null);
        }

        paket.AktifMi = false;
        paket.GuncellemeTarihi = DateTime.UtcNow;
        await _repository.GuncelleAsync(paket);
        return (DtoyaCevir(paket), null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(Guid id)
    {
        var paket = await _repository.GetirAsync(id);
        if (paket is null)
        {
            return (false, "Paket bulunamadı.");
        }

        var lisansSayisi = await _repository.LisansSayisiAsync(id);
        if (lisansSayisi > 0)
        {
            return (false, $"Bu paket {lisansSayisi} lisans kaydında kullanılıyor. Önce ilgili lisansları değiştirin veya pasif yapın.");
        }

        await _repository.SilAsync(paket);
        return (true, null);
    }

    private static string? Dogrula(string paketAdi, int maxKullanici, int maxSube)
    {
        if (string.IsNullOrWhiteSpace(paketAdi))
        {
            return "Paket adı zorunludur.";
        }

        if (maxKullanici < 1)
        {
            return "Maksimum kullanıcı sayısı en az 1 olmalıdır.";
        }

        if (maxSube < 1)
        {
            return "Maksimum şube sayısı en az 1 olmalıdır.";
        }

        return null;
    }

    private static LisansPaketiDto DtoyaCevir(LisansPaketi paket)
    {
        return new LisansPaketiDto
        {
            Id = paket.Id,
            PaketAdi = paket.PaketAdi,
            Aciklama = paket.Aciklama,
            MaksimumKullaniciSayisi = paket.MaksimumKullaniciSayisi,
            MaksimumSubeSayisi = paket.MaksimumSubeSayisi,
            ModulListesi = LisansModulYardimcisi.ListeyiCoz(paket.ModulListesi),
            AktifMi = paket.AktifMi,
            OlusturmaTarihi = paket.OlusturmaTarihi,
            GuncellemeTarihi = paket.GuncellemeTarihi
        };
    }
}
