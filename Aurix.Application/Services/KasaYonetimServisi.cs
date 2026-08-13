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
/// Kasa kartı ve hareketleri. Şube yetkisi JWT SubeId claim'lerinden doğrulanır.
/// Transfer ve cari bağlı işlemler tek transaction içinde repository'de uygulanır.
/// </summary>
public sealed class KasaYonetimServisi : IKasaYonetimServisi
{
    private static readonly HashSet<string> ManuelHareketTipleri = new(StringComparer.Ordinal)
    {
        KasaHareketTipleri.Tahsilat,
        KasaHareketTipleri.Odeme,
        KasaHareketTipleri.KasaGirisi,
        KasaHareketTipleri.KasaCikisi,
        KasaHareketTipleri.IadeTahsilat,
        KasaHareketTipleri.IadeOdeme,
        KasaHareketTipleri.AcilisBakiyesi,
        KasaHareketTipleri.Duzeltme
    };

    private readonly IKasaRepository _kasaRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KasaYonetimServisi(
        IKasaRepository kasaRepository,
        ICariRepository cariRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _kasaRepository = kasaRepository;
        _cariRepository = cariRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<KasaListeDto>> ListeleAsync(
        KasaFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new KasaFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<KasaListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var (liste, toplam) = await _kasaRepository.ListeleAsync(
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

    public async Task<KasaDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _kasaRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return DetayDtoMap(satir);
    }

    public async Task<KasaDto> OlusturAsync(KasaOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _kasaRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            if (await _kasaRepository.KodVarMiAsync(ctx.FirmaId, subeId, dto.KasaKodu, null, iptalToken))
            {
                throw new AurixValidationException("Bu şubede aynı kasa kodu zaten kayıtlı.");
            }

            var kayit = Kasa.Olustur(
                ctx.FirmaId,
                subeId,
                dto.KasaAdi,
                dto.KasaKodu,
                dto.ParaBirimi,
                ctx.KullaniciId,
                dto.Aciklama);

            var id = await _kasaRepository.OlusturAsync(kayit, iptalToken);
            var detay = await _kasaRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Kasa oluşturuldu ancak okunamadı.");
            return DetayDtoMap(detay);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<KasaDto> GuncelleAsync(
        int id,
        KasaGuncelleDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var mevcut = await _kasaRepository.GetirEntityAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Kasa bulunamadı.");

        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            if (await _kasaRepository.KodVarMiAsync(
                    ctx.FirmaId, mevcut.SubeId, dto.KasaKodu, id, iptalToken))
            {
                throw new AurixValidationException("Bu şubede aynı kasa kodu zaten kayıtlı.");
            }

            mevcut.Guncelle(dto.KasaAdi, dto.KasaKodu, dto.Aciklama, ctx.KullaniciId);
            if (dto.AktifMi)
            {
                mevcut.AktifYap(ctx.KullaniciId);
            }
            else
            {
                mevcut.PasifYap(ctx.KullaniciId);
            }

            if (!await _kasaRepository.GuncelleAsync(mevcut, iptalToken))
            {
                throw new AurixBusinessException("Kasa güncellenemedi.");
            }

            var detay = await _kasaRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Kasa güncellendi ancak okunamadı.");
            return DetayDtoMap(detay);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<SayfalamaYanit<KasaHareketListeDto>> HareketListeleAsync(
        KasaHareketFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new KasaHareketFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<KasaHareketListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        if (filtre.KasaId is > 0)
        {
            var kasa = await _kasaRepository.GetirAsync(ctx.FirmaId, filtre.KasaId.Value, iptalToken)
                ?? throw new AurixValidationException("Kasa bulunamadı.");
            SubeYetkisiniDogrula(kasa.SubeId);
        }

        var bitis = filtre.BitisTarihi?.Date.AddDays(1);
        var (liste, toplam) = await _kasaRepository.HareketleriListeleAsync(
            ctx.FirmaId,
            yetkili,
            filtre.KasaId,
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

    public async Task<KasaHareketDto?> HareketGetirAsync(
        int hareketId,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _kasaRepository.HareketGetirAsync(ctx.FirmaId, hareketId, iptalToken);
        if (satir is null)
        {
            return null;
        }

        SubeYetkisiniDogrula(satir.SubeId);
        return HareketDetayDtoMap(satir);
    }

    public async Task<KasaHareketDto> HareketOlusturAsync(
        KasaHareketOlusturDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var tip = KasaHareketTipleri.Dogrula(dto.HareketTipi);
            if (!ManuelHareketTipleri.Contains(tip))
            {
                throw new AurixValidationException(
                    "Bu hareket tipi için transfer uç noktasını kullanın.");
            }

            var kasa = await _kasaRepository.GetirEntityAsync(ctx.FirmaId, dto.KasaId, iptalToken)
                ?? throw new AurixValidationException("Kasa bulunamadı.");
            AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), kasa.SubeId);

            if (!kasa.AktifMi)
            {
                throw new AurixBusinessException("Pasif kasaya hareket yapılamaz.");
            }

            if (dto.CariId is > 0)
            {
                var cari = await _cariRepository.GetirAsync(ctx.FirmaId, dto.CariId.Value, iptalToken);
                if (cari is null)
                {
                    throw new AurixValidationException("Cari bulunamadı.");
                }
            }
            else if (KasaHareketTipleri.CariBaglantiliMi(tip))
            {
                throw new AurixValidationException("Bu hareket tipi için cari zorunludur.");
            }

            var kaynakTipi = dto.CariId is > 0
                ? KasaHareketKaynakTipleri.Cari
                : tip == KasaHareketTipleri.AcilisBakiyesi
                    ? KasaHareketKaynakTipleri.Acilis
                    : tip == KasaHareketTipleri.Duzeltme
                        ? KasaHareketKaynakTipleri.Duzeltme
                        : KasaHareketKaynakTipleri.Manuel;

            var hareket = KasaHareket.Olustur(
                ctx.FirmaId,
                kasa.SubeId,
                kasa.Id,
                tip,
                dto.Tutar,
                kasa.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                dto.CariId,
                dto.Aciklama,
                kaynakTipi);

            var id = await _kasaRepository.HareketUygulaAsync(hareket, iptalToken);
            var kayit = await _kasaRepository.HareketGetirAsync(ctx.FirmaId, id, iptalToken)
                ?? throw new AurixBusinessException("Kasa hareketi oluşturuldu ancak okunamadı.");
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

    public async Task<KasaTransferSonucDto> TransferAsync(
        KasaTransferDto dto,
        CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            KasaHareketKurallari.TransferKasalarıDogrula(dto.KaynakKasaId, dto.HedefKasaId);

            var kaynak = await _kasaRepository.GetirEntityAsync(ctx.FirmaId, dto.KaynakKasaId, iptalToken)
                ?? throw new AurixValidationException("Kaynak kasa bulunamadı.");
            var hedef = await _kasaRepository.GetirEntityAsync(ctx.FirmaId, dto.HedefKasaId, iptalToken)
                ?? throw new AurixValidationException("Hedef kasa bulunamadı.");

            AktifSubeYazmaKurallari.TransferKaynakAktifHedefYetkiliOlmali(
                ctx, KullaniciAl(), kaynak.SubeId, hedef.SubeId);

            if (!kaynak.AktifMi || !hedef.AktifMi)
            {
                throw new AurixBusinessException("Pasif kasalar arasında transfer yapılamaz.");
            }

            if (!string.Equals(kaynak.ParaBirimi, hedef.ParaBirimi, StringComparison.Ordinal))
            {
                throw new AurixBusinessException(
                    "Transfer için kaynak ve hedef kasa para birimi aynı olmalıdır.");
            }

            var cikis = KasaHareket.Olustur(
                ctx.FirmaId,
                kaynak.SubeId,
                kaynak.Id,
                KasaHareketTipleri.TransferCikisi,
                dto.Tutar,
                kaynak.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                aciklama: dto.Aciklama,
                kaynakTipi: KasaHareketKaynakTipleri.KasaTransfer);

            var giris = KasaHareket.Olustur(
                ctx.FirmaId,
                hedef.SubeId,
                hedef.Id,
                KasaHareketTipleri.TransferGirisi,
                dto.Tutar,
                hedef.ParaBirimi,
                dto.HareketTarihi,
                ctx.KullaniciId,
                aciklama: dto.Aciklama,
                kaynakTipi: KasaHareketKaynakTipleri.KasaTransfer);

            var (cikisId, girisId) = await _kasaRepository.TransferUygulaAsync(cikis, giris, iptalToken);

            var cikisDto = await _kasaRepository.HareketGetirAsync(ctx.FirmaId, cikisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer çıkışı okunamadı.");
            var girisDto = await _kasaRepository.HareketGetirAsync(ctx.FirmaId, girisId, iptalToken)
                ?? throw new AurixBusinessException("Transfer girişi okunamadı.");

            return new KasaTransferSonucDto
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

    private static KasaListeDto ListeDtoMap(KasaListeSatir s) => new()
    {
        Id = s.Id,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        KasaAdi = s.KasaAdi,
        KasaKodu = s.KasaKodu,
        ParaBirimi = s.ParaBirimi,
        Bakiye = s.Bakiye,
        AktifMi = s.AktifMi
    };

    private static KasaDto DetayDtoMap(KasaDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        KasaAdi = s.KasaAdi,
        KasaKodu = s.KasaKodu,
        ParaBirimi = s.ParaBirimi,
        Aciklama = s.Aciklama,
        Bakiye = s.Bakiye,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi,
        GuncellemeTarihi = s.GuncellemeTarihi
    };

    private static KasaHareketListeDto HareketListeDtoMap(KasaHareketListeSatir s) => new()
    {
        Id = s.Id,
        KasaId = s.KasaId,
        KasaAdi = s.KasaAdi,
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

    private static KasaHareketDto HareketDetayDtoMap(KasaHareketDetaySatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        KasaId = s.KasaId,
        KasaAdi = s.KasaAdi,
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
