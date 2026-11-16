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

namespace Aurix.Application.Services;

/// <summary>
/// Banka hesabı kartı ve hareketleri. Şube yetkisi JWT SubeId claim'lerinden doğrulanır.
/// Transfer ve cari bağlı işlemler tek transaction içinde repository'de uygulanır (Kasa ile aynı mimari).
/// </summary>
public sealed class BankaYonetimServisi : IBankaYonetimServisi
{
    private static readonly HashSet<string> ManuelHareketTipleri = new(StringComparer.Ordinal)
    {
        BankaHareketTipleri.GelenHavale,
        BankaHareketTipleri.GidenHavale,
        BankaHareketTipleri.Tahsilat,
        BankaHareketTipleri.Odeme,
        BankaHareketTipleri.AcilisBakiyesi,
        BankaHareketTipleri.Duzeltme
    };

    private readonly IBankaHesapRepository _bankaRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BankaYonetimServisi(
        IBankaHesapRepository bankaRepository,
        ICariRepository cariRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _bankaRepository = bankaRepository;
        _cariRepository = cariRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<BankaHesapListeDto>> ListeleAsync(
        BankaHesapFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new BankaHesapFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<BankaHesapListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var (liste, toplam) = await _bankaRepository.ListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.Arama,
            subeId,
            filtre.ParaBirimi,
            filtre.AktifMi,
            b,
            (s - 1) * b,
            iptalToken);

        return SayfalamaYardimcisi.Olustur(liste.Select(ListeDtoMap).ToList(), toplam, s, b);
    }

    public async Task<BankaHesapDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _bankaRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return DetayDtoMap(satir);
    }

    public async Task<BankaHesapDto> OlusturAsync(BankaHesapOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _bankaRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            var ibanNormalize = BankaKurallari.IbanDogrula(dto.Iban);
            if (await _bankaRepository.IbanVarMiAsync(ctx.FirmaId, ibanNormalize, null, iptalToken))
            {
                throw new AurixValidationException("Bu IBAN ile zaten kayıtlı bir hesap var.");
            }

            var kayit = BankaHesap.Olustur(
                ctx.FirmaId,
                subeId,
                dto.BankaAdi,
                dto.HesapAdi,
                ibanNormalize,
                dto.ParaBirimi,
                ctx.KullaniciId,
                dto.BankaSubeAdi,
                dto.BankaSubeKodu,
                dto.HesapNo,
                dto.Aciklama);

            var id = await _bankaRepository.OlusturAsync(kayit, iptalToken);
            var detay = await _bankaRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Banka hesabı oluşturuldu ancak okunamadı.");
            return DetayDtoMap(detay);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<BankaHesapDto> GuncelleAsync(
        int id,
        BankaHesapGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var mevcut = await _bankaRepository.GetirEntityAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Banka hesabı bulunamadı.");

        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            var ibanNormalize = BankaKurallari.IbanDogrula(dto.Iban);
            if (await _bankaRepository.IbanVarMiAsync(ctx.FirmaId, ibanNormalize, id, iptalToken))
            {
                throw new AurixValidationException("Bu IBAN ile zaten kayıtlı bir hesap var.");
            }

            mevcut.Guncelle(
                dto.BankaAdi, dto.HesapAdi, ibanNormalize,
                dto.BankaSubeAdi, dto.BankaSubeKodu, dto.HesapNo, dto.Aciklama,
                ctx.KullaniciId);
            if (dto.AktifMi)
            {
                mevcut.AktifYap(ctx.KullaniciId);
            }
            else
            {
                mevcut.PasifYap(ctx.KullaniciId);
            }

            if (!await _bankaRepository.GuncelleAsync(mevcut, iptalToken))
            {
                throw new AurixBusinessException("Banka hesabı güncellenemedi.");
            }

            var detay = await _bankaRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Banka hesabı güncellendi ancak okunamadı.");
            return DetayDtoMap(detay);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<SayfalamaYanit<BankaHareketListeDto>> HareketListeleAsync(
        BankaHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new BankaHareketFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<BankaHareketListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        if (filtre.BankaHesapId is > 0)
        {
            var hesap = await _bankaRepository.GetirAsync(ctx.FirmaId, filtre.BankaHesapId.Value, iptalToken)
                ?? throw new AurixValidationException("Banka hesabı bulunamadı.");
            SubeYetkisiniDogrula(hesap.SubeId);
        }

        var bitis = filtre.BitisTarihi?.Date.AddDays(1);
        var (liste, toplam) = await _bankaRepository.HareketleriListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.BankaHesapId,
            subeId,
            filtre.HareketTipi,
            filtre.CariId,
            filtre.ParaBirimi,
            filtre.BaslangicTarihi,
            bitis,
            b,
            (s - 1) * b,
            iptalToken);

        return SayfalamaYardimcisi.Olustur(liste.Select(HareketListeDtoMap).ToList(), toplam, s, b);
    }

    public async Task<BankaHareketDto?> HareketGetirAsync(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _bankaRepository.HareketGetirAsync(ctx.FirmaId, hareketId, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return HareketDetayDtoMap(satir);
    }

    public async Task<BankaHareketDto> HareketOlusturAsync(
        BankaHareketOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var tip = BankaHareketTipleri.Dogrula(dto.HareketTipi);
            if (!ManuelHareketTipleri.Contains(tip))
            {
                throw new AurixValidationException(
                    "Bu hareket tipi için transfer uç noktasını kullanın.");
            }

            var hesap = await _bankaRepository.GetirEntityAsync(ctx.FirmaId, dto.BankaHesapId, iptalToken)
                ?? throw new AurixValidationException("Banka hesabı bulunamadı.");
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), hesap.SubeId);

            if (!hesap.AktifMi)
            {
                throw new AurixBusinessException("Pasif banka hesabına hareket yapılamaz.");
            }

            if (dto.CariId is > 0)
            {
                var cari = await _cariRepository.GetirAsync(ctx.FirmaId, dto.CariId.Value, iptalToken);
                if (cari is null)
                {
                    throw new AurixValidationException("Cari bulunamadı.");
                }
            }
            else if (BankaHareketTipleri.CariBaglantiliMi(tip))
            {
                throw new AurixValidationException("Bu hareket tipi için cari zorunludur.");
            }

            var kaynakTipi = dto.CariId is > 0
                ? BankaHareketKaynakTipleri.Cari
                : tip == BankaHareketTipleri.AcilisBakiyesi
                    ? BankaHareketKaynakTipleri.Acilis
                    : tip == BankaHareketTipleri.Duzeltme
                        ? BankaHareketKaynakTipleri.Duzeltme
                        : BankaHareketKaynakTipleri.Manuel;

            var hareket = BankaHareket.Olustur(
                ctx.FirmaId,
                hesap.SubeId,
                hesap.Id,
                tip,
                dto.Tutar,
                hesap.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                dto.CariId,
                dto.Aciklama,
                kaynakTipi);

            var id = await _bankaRepository.HareketUygulaAsync(hareket, iptalToken);
            var kayit = await _bankaRepository.HareketGetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Banka hareketi oluşturuldu ancak okunamadı.");
            return HareketDetayDtoMap(kayit);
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

    public async Task<BankaTransferSonucDto> TransferAsync(
        BankaTransferDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            BankaHareketKurallari.TransferHesaplarınıDogrula(dto.KaynakHesapId, dto.HedefHesapId);

            var kaynak = await _bankaRepository.GetirEntityAsync(ctx.FirmaId, dto.KaynakHesapId, iptalToken)
                ?? throw new AurixValidationException("Kaynak banka hesabı bulunamadı.");
            var hedef = await _bankaRepository.GetirEntityAsync(ctx.FirmaId, dto.HedefHesapId, iptalToken)
                ?? throw new AurixValidationException("Hedef banka hesabı bulunamadı.");

            AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(
                ctx, KullaniciAl(), kaynak.SubeId, hedef.SubeId);

            if (!kaynak.AktifMi || !hedef.AktifMi)
            {
                throw new AurixBusinessException("Pasif banka hesapları arasında transfer yapılamaz.");
            }

            if (!string.Equals(kaynak.ParaBirimi, hedef.ParaBirimi, StringComparison.Ordinal))
            {
                throw new AurixBusinessException(
                    "Transfer için kaynak ve hedef banka hesabı para birimi aynı olmalıdır.");
            }

            var cikis = BankaHareket.Olustur(
                ctx.FirmaId,
                kaynak.SubeId,
                kaynak.Id,
                BankaHareketTipleri.TransferCikisi,
                dto.Tutar,
                kaynak.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                aciklama: dto.Aciklama,
                kaynakTipi: BankaHareketKaynakTipleri.BankaTransfer);

            var giris = BankaHareket.Olustur(
                ctx.FirmaId,
                hedef.SubeId,
                hedef.Id,
                BankaHareketTipleri.TransferGirisi,
                dto.Tutar,
                hedef.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                aciklama: dto.Aciklama,
                kaynakTipi: BankaHareketKaynakTipleri.BankaTransfer);

            var (cikisId, girisId) = await _bankaRepository.TransferUygulaAsync(cikis, giris, iptalToken);

            var cikisDto = await _bankaRepository.HareketGetirAsync(ctx.FirmaId, cikisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer çıkışı okunamadı.");
            var girisDto = await _bankaRepository.HareketGetirAsync(ctx.FirmaId, girisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer girişi okunamadı.");

            return new BankaTransferSonucDto
            {
                CikisHareket = HareketDetayDtoMap(cikisDto),
                GirisHareket = HareketDetayDtoMap(girisDto)
            };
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

    private static BankaHesapListeDto ListeDtoMap(BankaHesapListeSatir s) => new()
    {
        Id = s.Id,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        BankaAdi = s.BankaAdi,
        HesapAdi = s.HesapAdi,
        Iban = s.Iban,
        ParaBirimi = s.ParaBirimi,
        Bakiye = s.Bakiye,
        AktifMi = s.AktifMi
    };

    private static BankaHesapDto DetayDtoMap(BankaHesapDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        BankaAdi = s.BankaAdi,
        BankaSubeAdi = s.BankaSubeAdi,
        BankaSubeKodu = s.BankaSubeKodu,
        HesapAdi = s.HesapAdi,
        Iban = s.Iban,
        HesapNo = s.HesapNo,
        ParaBirimi = s.ParaBirimi,
        Aciklama = s.Aciklama,
        Bakiye = s.Bakiye,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi,
        GuncellemeTarihi = s.GuncellemeTarihi
    };

    private static BankaHareketListeDto HareketListeDtoMap(BankaHareketListeSatir s) => new()
    {
        Id = s.Id,
        BankaHesapId = s.BankaHesapId,
        HesapAdi = s.HesapAdi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        HareketTipi = s.HareketTipi,
        Tutar = s.Tutar,
        ParaBirimi = s.ParaBirimi,
        OncekiBakiye = s.OncekiBakiye,
        SonrakiBakiye = s.SonrakiBakiye,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        KaynakTipi = s.KaynakTipi,
        KaynakId = s.KaynakId,
        IlgiliHareketId = s.IlgiliHareketId,
        HareketTarihi = s.HareketTarihi,
        Aciklama = s.Aciklama,
        OlusturanKullaniciId = s.OlusturanKullaniciId
    };

    private static BankaHareketDto HareketDetayDtoMap(BankaHareketDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        BankaHesapId = s.BankaHesapId,
        HesapAdi = s.HesapAdi,
        HareketTipi = s.HareketTipi,
        Tutar = s.Tutar,
        ParaBirimi = s.ParaBirimi,
        OncekiBakiye = s.OncekiBakiye,
        SonrakiBakiye = s.SonrakiBakiye,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        KaynakTipi = s.KaynakTipi,
        KaynakId = s.KaynakId,
        IlgiliHareketId = s.IlgiliHareketId,
        HareketTarihi = s.HareketTarihi,
        Aciklama = s.Aciklama,
        OlusturanKullaniciId = s.OlusturanKullaniciId,
        OlusturmaTarihi = s.OlusturmaTarihi
    };
}
