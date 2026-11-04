using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Aurix.Application.Services;

/// <summary>
/// Tamir / Servis iş akışı. Domain kuralları + repository; şube yetkisi JWT SubeId claim'lerinden.
/// Stok iadesi yalnızca TeslimEdildi / Iptal (Tamamlandı/TeslimeHazır stoku serbest bırakmaz).
/// </summary>
public sealed class TamirYonetimServisi : ITamirYonetimServisi
{
    private readonly ITamirRepository _tamirRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IUrunRepository _urunRepository;
    private readonly IStokYonetimServisi _stokServisi;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TamirYonetimServisi> _log;

    public TamirYonetimServisi(
        ITamirRepository tamirRepository,
        ICariRepository cariRepository,
        IUrunRepository urunRepository,
        IStokYonetimServisi stokServisi,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor,
        ILogger<TamirYonetimServisi> log)
    {
        _tamirRepository = tamirRepository;
        _cariRepository = cariRepository;
        _urunRepository = urunRepository;
        _stokServisi = stokServisi;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
        _log = log;
    }

    public async Task<SayfalamaYanit<TamirListeDto>> ListeleAsync(
        TamirFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new TamirFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<TamirListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);

        var (liste, toplam) = await _tamirRepository.ListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.Arama,
            filtre.Durum,
            subeId,
            filtre.CariId,
            filtre.KabulBaslangic,
            filtre.KabulBitis,
            b,
            (s - 1) * b,
            iptalToken);

        var dtoListe = liste.Select(ListeDtoMap).ToList();
        return SayfalamaYardimcisi.Olustur(dtoListe, toplam, s, b);
    }

    public async Task<TamirDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _tamirRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return DetayDtoMap(satir);
    }

    public async Task<TamirDto> OlusturAsync(TamirOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _tamirRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            await CariGetirVeyaHataAsync(ctx.FirmaId, dto.CariId, iptalToken);
            await UrunGetirVeyaHataAsync(ctx.FirmaId, dto.UrunId, iptalToken);

            var tamirNo = await _tamirRepository.SonrakiTamirNoUretAsync(ctx.FirmaId, iptalToken);
            var kayit = Tamir.Olustur(
                ctx.FirmaId,
                subeId,
                tamirNo,
                dto.CariId,
                dto.UrunId,
                dto.KabulTarihi,
                ctx.KullaniciId,
                dto.TeslimAlmaAciklamasi,
                dto.YapilacakIslem,
                dto.TahminiTeslimTarihi,
                dto.Maliyet,
                dto.MusteriFiyati,
                dto.Aciklama);

            await _tamirRepository.OlusturAsync(kayit, iptalToken);
            await TamirStokCikisDeneAsync(kayit, iptalToken);
            return await GetirZorunluAsync(kayit.Id, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new AurixBusinessException(ex.Message);
        }
    }

    public async Task<TamirDto> GuncelleAsync(
        int id,
        TamirGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await EntityGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), kayit.SubeId);

        try
        {
            kayit.BilgileriGuncelle(
                ctx.KullaniciId,
                dto.KabulTarihi,
                dto.TeslimAlmaAciklamasi,
                dto.YapilacakIslem,
                dto.TahminiTeslimTarihi,
                dto.Maliyet,
                dto.MusteriFiyati,
                dto.Aciklama);

            await _tamirRepository.GuncelleAsync(kayit, iptalToken);
            return await GetirZorunluAsync(id, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<TamirDto> DurumGuncelleAsync(
        int id,
        TamirDurumGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await EntityGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), kayit.SubeId);

        try
        {
            if (string.Equals(dto.Durum?.Trim(), TamirDurumlari.Iptal, StringComparison.Ordinal))
            {
                // Stok iadesi önce — başarısızsa durum değişmez
                await TamirStokGirisUygulaAsync(kayit, iptalToken);
                kayit.IptalEt(ctx.KullaniciId);
            }
            else
            {
                kayit.DurumGuncelle(dto.Durum ?? string.Empty, ctx.KullaniciId);
                // Tamamlandı / TeslimeHazır: stok iadesi YOK (teslim öncesi satılamaz)
            }

            await _tamirRepository.GuncelleAsync(kayit, iptalToken);
            return await GetirZorunluAsync(id, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<TamirDto> TeslimEtAsync(
        int id,
        TamirTeslimDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var kayit = await EntityGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), kayit.SubeId);

        try
        {
            // Stok iadesi önce — başarısızsa teslim durumu yazılmaz
            await TamirStokGirisUygulaAsync(kayit, iptalToken);
            kayit.TeslimEt(dto.TeslimTarihi, ctx.KullaniciId, dto.TeslimAciklamasi);
            await _tamirRepository.GuncelleAsync(kayit, iptalToken);
            return await GetirZorunluAsync(id, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<TamirDto> IptalEtAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var kayit = await EntityGetirVeyaHataAsync(ctx.FirmaId, id, iptalToken);
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), kayit.SubeId);

        try
        {
            await TamirStokGirisUygulaAsync(kayit, iptalToken);
            kayit.IptalEt(ctx.KullaniciId);
            await _tamirRepository.GuncelleAsync(kayit, iptalToken);
            return await GetirZorunluAsync(id, iptalToken);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    /// <summary>
    /// Tamire kabul: mağaza stoğundan çıkış.
    /// Yetersiz stokta (müşteri malı) kayıt bozulmaz; uyarı loglanır.
    /// </summary>
    private async Task TamirStokCikisDeneAsync(Tamir kayit, CancellationToken iptalToken)
    {
        try
        {
            var urun = await _urunRepository.GetirAsync(kayit.FirmaId, kayit.UrunId, iptalToken);
            await _stokServisi.KaynakliHareketUygulaAsync(
                kayit.SubeId,
                kayit.UrunId,
                StokHareketTipleri.TamirCikisi,
                StokHareketKaynakTipleri.Tamir,
                kayit.Id,
                miktar: 1,
                hareketTarihi: kayit.KabulTarihi,
                gram: urun?.Gram,
                hasGram: urun?.HasGram,
                aciklama: $"Tamir {kayit.TamirNo} kabul",
                iptalToken);
        }
        catch (Exception ex) when (ex is AurixBusinessException or AurixValidationException or AurixSubeException)
        {
            _log.LogWarning(
                ex,
                "Tamir {TamirNo} (Id={TamirId}) stok çıkışı uygulanamadı; müşteri malı / yetersiz stok senaryosu.",
                kayit.TamirNo,
                kayit.Id);
        }
    }

    /// <summary>
    /// Teslim / iptal stok iadesi. Daha önce TamirCikisi yoksa no-op.
    /// Çift TamirGirisi engellenir. Hata yutulmaz — çağıran işlem başarısız olur.
    /// </summary>
    private async Task TamirStokGirisUygulaAsync(Tamir kayit, CancellationToken iptalToken)
    {
        var cikis = await _stokServisi.KaynakHareketGetirAsync(
            StokHareketKaynakTipleri.Tamir,
            kayit.Id,
            StokHareketTipleri.TamirCikisi,
            iptalToken);
        if (cikis is null)
        {
            return;
        }

        var girisVar = await _stokServisi.KaynakHareketVarMiAsync(
            StokHareketKaynakTipleri.Tamir,
            kayit.Id,
            StokHareketTipleri.TamirGirisi,
            iptalToken);
        if (girisVar)
        {
            return;
        }

        // İade: çıkıştaki miktar/gram/has — ürün kartı değişmiş olsa bile simetri korunur.
        await _stokServisi.KaynakliHareketUygulaAsync(
            kayit.SubeId,
            kayit.UrunId,
            StokHareketTipleri.TamirGirisi,
            StokHareketKaynakTipleri.Tamir,
            kayit.Id,
            miktar: cikis.Miktar,
            hareketTarihi: DateTime.UtcNow,
            gram: cikis.Gram,
            hasGram: cikis.HasGram,
            aciklama: $"Tamir {kayit.TamirNo} stok iadesi",
            iptalToken);
    }

    private async Task<TamirDto> GetirZorunluAsync(int id, CancellationToken iptalToken)
    {
        var dto = await GetirAsync(id, iptalToken)
            ?? throw new AurixBusinessException("Tamir kaydı oluşturuldu/güncellendi ancak okunamadı.");
        return dto;
    }

    private async Task<Tamir> EntityGetirVeyaHataAsync(
        int firmaId,
        int id,
        CancellationToken iptalToken)
    {
        var kayit = await _tamirRepository.GetirEntityAsync(firmaId, id, iptalToken);
        if (kayit is null)
        {
            throw new AurixNotFoundException("Tamir kaydı bulunamadı.");
        }

        return kayit;
    }

    private async Task CariGetirVeyaHataAsync(int firmaId, int cariId, CancellationToken iptalToken)
    {
        var cari = await _cariRepository.GetirAsync(firmaId, cariId, iptalToken);
        if (cari is null)
        {
            throw new AurixValidationException("Müşteri (cari) bulunamadı.");
        }

        if (!cari.AktifMi)
        {
            throw new AurixBusinessException("Pasif cari ile tamir kaydı oluşturulamaz.");
        }
    }

    private async Task UrunGetirVeyaHataAsync(int firmaId, int urunId, CancellationToken iptalToken)
    {
        var urun = await _urunRepository.GetirAsync(firmaId, urunId, iptalToken);
        if (urun is null)
        {
            throw new AurixValidationException("Ürün bulunamadı.");
        }

        if (!urun.AktifMi)
        {
            throw new AurixBusinessException("Pasif ürün ile tamir kaydı oluşturulamaz.");
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private ClaimsPrincipal? KullaniciAl() => _httpContextAccessor.HttpContext?.User;

    private IReadOnlyList<int> YetkiliSubeleriAl()
    {
        var yetkili = KimlikYardimcisi.SubeIdleriAl(KullaniciAl());
        return yetkili.Count > 0 ? yetkili : Array.Empty<int>();
    }

    private void SubeYetkisiniDogrula(int subeId)
    {
        if (!KimlikYardimcisi.SubeYetkisiVarMi(KullaniciAl(), subeId))
        {
            throw new AurixSubeException(
                HataKodlari.SubeYetki,
                "Bu şube için yetkiniz yok.",
                403);
        }
    }

    /// <summary>
    /// Filtre şubesi: null → tüm yetkili şubeler; dolu → yetki kontrolü.
    /// </summary>
    private static int? SubeFiltresiCoz(IReadOnlyList<int> yetkili, int? subeId)
    {
        if (subeId is null or <= 0)
        {
            return null;
        }

        if (!yetkili.Contains(subeId.Value))
        {
            throw new AurixSubeException(
                HataKodlari.SubeYetki,
                "Seçilen şube için yetkiniz yok.",
                403);
        }

        return subeId.Value;
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };

    private static TamirListeDto ListeDtoMap(TamirListeSatir s) => new()
    {
        Id = s.Id,
        TamirNo = s.TamirNo,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        KabulTarihi = s.KabulTarihi,
        TahminiTeslimTarihi = s.TahminiTeslimTarihi,
        Maliyet = s.Maliyet,
        MusteriFiyati = s.MusteriFiyati,
        Durum = s.Durum
    };

    private static TamirDto DetayDtoMap(TamirDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        TamirNo = s.TamirNo,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        CariKodu = s.CariKodu,
        UrunId = s.UrunId,
        UrunNo = s.UrunNo,
        UrunAdi = s.UrunAdi,
        UrunTipi = s.UrunTipi,
        MadenAdi = s.MadenAdi,
        AyarAdi = s.AyarAdi,
        Gram = s.Gram,
        KabulTarihi = s.KabulTarihi,
        TeslimAlmaAciklamasi = s.TeslimAlmaAciklamasi,
        YapilacakIslem = s.YapilacakIslem,
        TahminiTeslimTarihi = s.TahminiTeslimTarihi,
        Maliyet = s.Maliyet,
        MusteriFiyati = s.MusteriFiyati,
        Durum = s.Durum,
        TeslimTarihi = s.TeslimTarihi,
        TeslimAciklamasi = s.TeslimAciklamasi,
        Aciklama = s.Aciklama,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi,
        GuncellemeTarihi = s.GuncellemeTarihi
    };
}
