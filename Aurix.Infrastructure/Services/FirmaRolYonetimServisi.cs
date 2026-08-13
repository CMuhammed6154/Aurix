using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Infrastructure.FirmaDatabase;
using System.Security.Claims;

namespace Aurix.Infrastructure.Services;

public interface IFirmaRolYonetimServisi
{
    Task<SayfalamaYanit<FirmaRolDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20);
    Task<FirmaRolDto?> GetirAsync(ClaimsPrincipal kullanici, int id);
    Task<(FirmaRolDto? Kayit, string? Hata)> OlusturAsync(ClaimsPrincipal kullanici, FirmaRolOlusturDto dto);
    Task<(FirmaRolDto? Kayit, string? Hata)> GuncelleAsync(ClaimsPrincipal kullanici, int id, FirmaRolGuncelleDto dto);
    Task<(bool Basarili, string? Hata)> SilAsync(ClaimsPrincipal kullanici, int id);
    Task<List<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(ClaimsPrincipal kullanici, int rolId);
    Task<(bool Basarili, string? Hata)> RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        FirmaRolYetkiGuncelleDto dto);
    List<string> VarsayilanRolAdlariniGetir();
}

public class FirmaRolYonetimServisi : IFirmaRolYonetimServisi
{
    private readonly IFirmaRolRepository _rolRepository;
    private readonly IFirmaJwtGuvenlikServisi _jwtGuvenlik;

    public FirmaRolYonetimServisi(
        IFirmaRolRepository rolRepository,
        IFirmaJwtGuvenlikServisi jwtGuvenlik)
    {
        _rolRepository = rolRepository;
        _jwtGuvenlik = jwtGuvenlik;
    }

    public List<string> VarsayilanRolAdlariniGetir() =>
        FirmaSemaOlusturucu.VarsayilanRolAdlari.ToList();

    public async Task<SayfalamaYanit<FirmaRolDto>> ListeleAsync(
        ClaimsPrincipal kullanici,
        int sayfa = 1,
        int sayfaBoyutu = 20)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _rolRepository.ListeleAsync(kullanici, b, (s - 1) * b);
        return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
    }

    public Task<FirmaRolDto?> GetirAsync(ClaimsPrincipal kullanici, int id) =>
        _rolRepository.GetirAsync(kullanici, id);

    public async Task<(FirmaRolDto? Kayit, string? Hata)> OlusturAsync(
        ClaimsPrincipal kullanici,
        FirmaRolOlusturDto dto)
    {
        var rolAdi = dto.RolAdi.Trim();
        if (string.IsNullOrWhiteSpace(rolAdi))
        {
            return (null, "Rol adı zorunludur.");
        }

        if (await _rolRepository.RolAdiVarMiAsync(kullanici, rolAdi, null))
        {
            return (null, "Bu rol adı zaten mevcut.");
        }

        var id = await _rolRepository.OlusturAsync(
            kullanici,
            rolAdi,
            dto.Aciklama?.Trim() ?? string.Empty,
            dto.AktifMi);

        return (await _rolRepository.GetirAsync(kullanici, id), null);
    }

    public async Task<(FirmaRolDto? Kayit, string? Hata)> GuncelleAsync(
        ClaimsPrincipal kullanici,
        int id,
        FirmaRolGuncelleDto dto)
    {
        var rolAdi = dto.RolAdi.Trim();
        if (string.IsNullOrWhiteSpace(rolAdi))
        {
            return (null, "Rol adı zorunludur.");
        }

        if (await _rolRepository.GetirAsync(kullanici, id) is null)
        {
            return (null, null);
        }

        if (await _rolRepository.RolAdiVarMiAsync(kullanici, rolAdi, id))
        {
            return (null, "Bu rol adı zaten mevcut.");
        }

        await _rolRepository.GuncelleAsync(
            kullanici,
            id,
            rolAdi,
            dto.Aciklama?.Trim() ?? string.Empty,
            dto.AktifMi);

        await _jwtGuvenlik.YetkiSurumuArtirRolIcinAsync(id);
        return (await _rolRepository.GetirAsync(kullanici, id), null);
    }

    public async Task<(bool Basarili, string? Hata)> SilAsync(ClaimsPrincipal kullanici, int id)
    {
        var rol = await _rolRepository.GetirAsync(kullanici, id);
        if (rol is null)
        {
            return (false, "Rol bulunamadı.");
        }

        if (rol.KullaniciSayisi > 0)
        {
            return (false, "Bu role atanmış kullanıcılar var. Önce kullanıcıların rollerini değiştirin.");
        }

        await _rolRepository.SilAsync(kullanici, id);
        return (true, null);
    }

    public async Task<List<FirmaRolSayfaYetkiDto>> RolSayfaYetkileriniGetirAsync(
        ClaimsPrincipal kullanici,
        int rolId)
    {
        var liste = await _rolRepository.RolSayfaYetkileriniGetirAsync(kullanici, rolId);
        return liste.ToList();
    }

    public async Task<(bool Basarili, string? Hata)> RolSayfaYetkileriniGuncelleAsync(
        ClaimsPrincipal kullanici,
        int rolId,
        FirmaRolYetkiGuncelleDto dto)
    {
        if (await _rolRepository.GetirAsync(kullanici, rolId) is null)
        {
            return (false, "Rol bulunamadı.");
        }

        var kalemler = dto.SayfaYetkileri ?? new List<FirmaRolSayfaYetkiKalemDto>();
        var sayfaIdleri = kalemler.Select(k => k.SayfaId).Distinct().ToList();
        if (sayfaIdleri.Count > 0)
        {
            var sayi = await _rolRepository.AktifSayfaSayisiAsync(kullanici, sayfaIdleri);
            if (sayi != sayfaIdleri.Count)
            {
                return (false, "Seçilen sayfalardan biri geçersiz.");
            }
        }

        await _rolRepository.RolSayfaYetkileriniGuncelleAsync(kullanici, rolId, kalemler);
        await _jwtGuvenlik.YetkiSurumuArtirRolIcinAsync(rolId);
        return (true, null);
    }
}
