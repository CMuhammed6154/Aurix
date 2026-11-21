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

public interface ISatisYonetimServisi
{
    Task<SayfalamaYanit<SatisListeDto>> ListeleAsync(
        SatisFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<SatisDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<SatisDto> OlusturAsync(SatisOlusturDto dto, CancellationToken iptalToken = default);

    Task<SatisDto> GuncelleAsync(int id, SatisGuncelleDto dto, CancellationToken iptalToken = default);

    Task<SatisDto> TamamlaAsync(int id, CancellationToken iptalToken = default);

    Task<SatisDto> IptalEtAsync(int id, CancellationToken iptalToken = default);
}

public sealed class SatisYonetimServisi : ISatisYonetimServisi
{
    private readonly ISatisRepository _satisRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IUrunRepository _urunRepository;
    private readonly IKasaRepository _kasaRepository;
    private readonly IKurRepository _kurRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SatisYonetimServisi(
        ISatisRepository satisRepository,
        ICariRepository cariRepository,
        IUrunRepository urunRepository,
        IKasaRepository kasaRepository,
        IKurRepository kurRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _satisRepository = satisRepository;
        _cariRepository = cariRepository;
        _urunRepository = urunRepository;
        _kasaRepository = kasaRepository;
        _kurRepository = kurRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<SatisListeDto>> ListeleAsync(
        SatisFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new SatisFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<SatisListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var bitis = filtre.BitisTarihi?.Date.AddDays(1);
        var (liste, toplam) = await _satisRepository.ListeleAsync(
            ctx.FirmaId, yetkili, filtre.Arama, filtre.SatisNo, filtre.CariId, subeId,
            filtre.Durum, filtre.BaslangicTarihi, bitis, b, (s - 1) * b, iptalToken);
        return SayfalamaYardimcisi.Olustur(liste.Select(ListeMap).ToList(), toplam, s, b);
    }

    public async Task<SatisDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _satisRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null) return null;
        SubeYetkisiniDogrula(satir.SubeId);
        return await DetayMapAsync(ctx.FirmaId, satir, iptalToken);
    }

    public async Task<SatisDto> OlusturAsync(SatisOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _satisRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            await CariDogrulaAsync(ctx.FirmaId, dto.CariId, iptalToken);
            var kalemler = await KalemleriOlusturAsync(
                ctx.FirmaId, dto.ParaBirimi, dto.SatisTarihi, dto.Kalemler, iptalToken);
            var odemeler = await OdemeleriOlusturAsync(
                ctx.FirmaId, subeId, dto.ParaBirimi, dto.SatisTarihi, dto.Odemeler, dto.Tamamla, dto.CariId, iptalToken);

            var satis = Satis.Olustur(
                ctx.FirmaId, subeId, dto.SatisTarihi, dto.ParaBirimi, ctx.KullaniciId,
                dto.CariId, dto.IndirimTutari, dto.Aciklama);

            var id = await _satisRepository.OlusturAsync(satis, kalemler, odemeler, dto.Tamamla, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Satış oluşturuldu ancak okunamadı.");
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

    public async Task<SatisDto> GuncelleAsync(int id, SatisGuncelleDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var mevcut = await _satisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Satış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            await CariDogrulaAsync(ctx.FirmaId, dto.CariId, iptalToken);
            var kalemler = await KalemleriOlusturAsync(
                ctx.FirmaId, mevcut.ParaBirimi, dto.SatisTarihi, dto.Kalemler, iptalToken);
            var odemeler = await OdemeleriOlusturAsync(
                ctx.FirmaId, mevcut.SubeId, mevcut.ParaBirimi, dto.SatisTarihi, dto.Odemeler, tamamlaIcin: false, dto.CariId, iptalToken);

            var entity = Satis.Olustur(
                mevcut.FirmaId, mevcut.SubeId, dto.SatisTarihi, mevcut.ParaBirimi, ctx.KullaniciId,
                dto.CariId, dto.IndirimTutari, dto.Aciklama);
            entity.Id = id;
            entity.SatisNoAta(mevcut.SatisNo);
            entity.Durum = mevcut.Durum;
            entity.BilgileriGuncelle(dto.SatisTarihi, dto.CariId, dto.IndirimTutari, dto.Aciklama, ctx.KullaniciId);

            await _satisRepository.GuncelleAsync(entity, kalemler, odemeler, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Satış güncellendi ancak okunamadı.");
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

    public async Task<SatisDto> TamamlaAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var mevcut = await _satisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Satış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            await _satisRepository.TamamlaAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Satış tamamlandı ancak okunamadı.");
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

    public async Task<SatisDto> IptalEtAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var mevcut = await _satisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Satış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            await _satisRepository.IptalEtAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Satış iptal edildi ancak okunamadı.");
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

    private async Task CariDogrulaAsync(int firmaId, int? cariId, CancellationToken ct)
    {
        if (cariId is null or <= 0) return;
        var cari = await _cariRepository.GetirAsync(firmaId, cariId.Value, ct);
        if (cari is null)
        {
            throw new AurixValidationException("Cari bulunamadı.");
        }
    }

    private async Task<List<SatisKalem>> KalemleriOlusturAsync(
        int firmaId, string paraBirimi, DateTime satisTarihi, List<SatisKalemOlusturDto> kalemDto, CancellationToken ct)
    {
        if (kalemDto is null || kalemDto.Count == 0)
        {
            throw new AurixValidationException("Satışta en az bir kalem olmalıdır.");
        }

        var urunIds = kalemDto.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
        var urunler = (await _urunRepository.GetirByIdsAsync(firmaId, urunIds, ct))
            .ToDictionary(u => u.Id);
        var ayarlar = (await _urunRepository.AyarlariGetirAsync(firmaId, madenId: null, aktifMi: null, ct))
            .ToDictionary(a => a.Id, a => a.Milyem);

        // Belgeye özel (tarih bazlı) altın ve döviz kuru — belge kaydedildiği andaki değer olarak
        // her kaleme anlık görüntü (snapshot) şeklinde yazılır; sonradan kur değişse de bu belge
        // etkilenmez (C6 §4).
        var hasKur = await _kurRepository.GuncelGetirAsync(firmaId, "HAS", KurTurleri.Altin, satisTarihi, ct);
        var altinKuru = hasKur?.Satis;
        decimal? dovizKuru = null;
        if (!string.Equals(paraBirimi, KasaParaBirimleri.Try, StringComparison.Ordinal))
        {
            var dovizKur = await _kurRepository.GuncelGetirAsync(firmaId, paraBirimi, KurTurleri.Doviz, satisTarihi, ct);
            dovizKuru = dovizKur?.Satis;
        }

        var liste = new List<SatisKalem>();
        var sira = 1;
        foreach (var k in kalemDto)
        {
            if (!urunler.TryGetValue(k.UrunId, out var urun))
            {
                throw new AurixValidationException($"Ürün bulunamadı (Id={k.UrunId}).");
            }

            if (!urun.AktifMi)
            {
                throw new AurixValidationException($"Pasif ürün satılamaz: {urun.UrunNo}");
            }

            var milyem = urun.AyarId is > 0 && ayarlar.TryGetValue(urun.AyarId.Value, out var m) ? m : (decimal?)null;
            var kalemGram = k.Gram ?? urun.Gram;
            KuyumculukHesapKurallari.HasGramTutarliligniDogrula(kalemGram, k.HasGram, milyem);

            // Fire "Satis" aşamasında tanımlıysa (C6) satılan gram, fire düşülerek kredilendirilir —
            // yalnızca bu tek aşamada uygulanır (ürünün FireAsamasi'si tekil olduğundan Alış/Maliyet/
            // Üretim aşamasında aynı fire tekrar uygulanmaz).
            var efektifGram = kalemGram;
            var efektifHasGram = k.HasGram;
            decimal? fireMiktariUygulanan = null;
            if (urun.FireAsamasi == FireAsamalari.Satis && kalemGram is > 0)
            {
                var fireMiktari = KuyumculukHesapKurallari.FireMiktariHesapla(
                    urun.FireHesapTipi, urun.FireDegeri ?? 0m, kalemGram.Value);
                if (fireMiktari > 0)
                {
                    efektifGram = Math.Max(0m, kalemGram.Value - fireMiktari);
                    efektifHasGram = KuyumculukHesapKurallari.HasGramHesapla(efektifGram, milyem);
                    fireMiktariUygulanan = fireMiktari;
                }
            }

            var iscilikTutari = IscilikHesapTipleri.GecerliMi(k.IscilikHesapTipi)
                ? KuyumculukHesapKurallari.IscilikTutariHesapla(
                    k.IscilikHesapTipi!, k.IscilikDegeri ?? 0m, urun.Gram, k.BirimFiyat)
                : k.IscilikTutari ?? urun.IscilikTutari ?? 0m;
            liste.Add(SatisKalem.Olustur(
                k.UrunId, k.Miktar, k.BirimFiyat, sira++,
                k.IndirimTutari, efektifGram, efektifHasGram, k.KdvOrani, iscilikTutari,
                k.TasMaliyeti, k.DigerMaliyet,
                ayarId: urun.AyarId, milyem: milyem, brutGram: urun.BrutGram, tasGram: urun.TasGram,
                fireMiktari: fireMiktariUygulanan, altinKuru: altinKuru, dovizKuru: dovizKuru));
        }

        return liste;
    }

    private async Task<List<SatisOdeme>> OdemeleriOlusturAsync(
        int firmaId,
        int subeId,
        string paraBirimi,
        DateTime islemTarihi,
        List<SatisOdemeOlusturDto> odemeDto,
        bool tamamlaIcin,
        int? cariId,
        CancellationToken ct)
    {
        odemeDto ??= [];
        if (tamamlaIcin && odemeDto.Count == 0 && cariId is not > 0)
        {
            throw new AurixValidationException("Tamamlanan satışta en az bir ödeme olmalıdır.");
        }

        // Belge şubesi tek kez yetkilendirilir; kasalar aynı SubeId'ye bağlanır.
        SubeYetkisiniDogrula(subeId);

        var kasaIds = odemeDto.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
        var kasalar = kasaIds.Length == 0
            ? new Dictionary<int, Kasa>()
            : (await _kasaRepository.GetirByIdsAsync(firmaId, kasaIds, ct)).ToDictionary(k => k.Id);

        var liste = new List<SatisOdeme>();
        foreach (var o in odemeDto)
        {
            if (!kasalar.TryGetValue(o.KasaId, out var kasa))
            {
                throw new AurixValidationException($"Kasa bulunamadı (Id={o.KasaId}).");
            }

            if (kasa.SubeId != subeId)
            {
                throw new AurixValidationException("Kasa, satış şubesine ait olmalıdır.");
            }

            var (kasaTutari, kurDegeri) = await ParaBirimiCevirAsync(
                firmaId, o.Tutar, paraBirimi, kasa.ParaBirimi, islemTarihi, ct);

            liste.Add(SatisOdeme.Olustur(
                o.KasaId, o.Tutar, paraBirimi, kasa.ParaBirimi, kasaTutari, kurDegeri, o.OdemeTipi, o.Aciklama));
        }

        return liste;
    }

    /// <summary>
    /// Ödeme tutarını satış para biriminden kasa para birimine çevirir.
    /// Aynı para biriminde çevrim yapılmaz. Kur kaydı bulunamazsa açık hata fırlatır
    /// (sessizce 1 veya başka bir varsayılan kur kullanılmaz).
    /// </summary>
    private async Task<(decimal KasaTutari, decimal? KurDegeri)> ParaBirimiCevirAsync(
        int firmaId,
        decimal tutar,
        string kaynakParaBirimi,
        string hedefParaBirimi,
        DateTime islemTarihi,
        CancellationToken ct)
    {
        if (string.Equals(kaynakParaBirimi, hedefParaBirimi, StringComparison.Ordinal))
        {
            return (SatisKurallari.Yuvarla(tutar), null);
        }

        var yabanciKod = string.Equals(hedefParaBirimi, KasaParaBirimleri.Try, StringComparison.Ordinal)
            ? kaynakParaBirimi
            : hedefParaBirimi;

        var kur = await _kurRepository.GuncelGetirAsync(firmaId, yabanciKod, KurTurleri.Doviz, islemTarihi, ct);
        if (kur is null)
        {
            throw new AurixValidationException(
                $"{yabanciKod} için güncel kur bulunamadı; dönüşüm yapılamıyor. Önce kur girişi yapın.");
        }

        try
        {
            return KurKurallari.ParaBirimiCevir(tutar, kaynakParaBirimi, hedefParaBirimi, kur.Alis, kur.Satis);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    private async Task<SatisDto> DetayMapAsync(int firmaId, SatisDetaySatir s, CancellationToken ct)
    {
        var kalemler = await _satisRepository.KalemleriGetirAsync(firmaId, s.Id, ct);
        var odemeler = await _satisRepository.OdemeleriGetirAsync(firmaId, s.Id, ct);
        return new SatisDto
        {
            Id = s.Id,
            FirmaId = s.FirmaId,
            SubeId = s.SubeId,
            SubeAdi = s.SubeAdi,
            SatisNo = s.SatisNo,
            CariId = s.CariId,
            CariAdi = s.CariAdi,
            SatisTarihi = s.SatisTarihi,
            AraToplam = s.AraToplam,
            IndirimTutari = s.IndirimTutari,
            GenelToplam = s.GenelToplam,
            ParaBirimi = s.ParaBirimi,
            Aciklama = s.Aciklama,
            Durum = s.Durum,
            OlusturanKullaniciId = s.OlusturanKullaniciId,
            OlusturmaTarihi = s.OlusturmaTarihi,
            GuncellemeTarihi = s.GuncellemeTarihi,
            Kalemler = kalemler.Select(k => new SatisKalemDto
            {
                Id = k.Id,
                UrunId = k.UrunId,
                UrunNo = k.UrunNo,
                UrunAdi = k.UrunAdi,
                Miktar = k.Miktar,
                Gram = k.Gram,
                HasGram = k.HasGram,
                BirimFiyat = k.BirimFiyat,
                IndirimTutari = k.IndirimTutari,
                KdvOrani = k.KdvOrani,
                IscilikTutari = k.IscilikTutari,
                TasMaliyeti = k.TasMaliyeti,
                DigerMaliyet = k.DigerMaliyet,
                SatirToplami = k.SatirToplami,
                SiraNo = k.SiraNo,
                Maliyet = k.Maliyet,
                BrutKar = k.BrutKar,
                AyarId = k.AyarId,
                AyarAdi = k.AyarAdi,
                Milyem = k.Milyem,
                BrutGram = k.BrutGram,
                TasGram = k.TasGram,
                FireMiktari = k.FireMiktari,
                AltinKuru = k.AltinKuru,
                DovizKuru = k.DovizKuru
            }).ToList(),
            Odemeler = odemeler.Select(o => new SatisOdemeDto
            {
                Id = o.Id,
                OdemeTipi = o.OdemeTipi,
                KasaId = o.KasaId,
                KasaAdi = o.KasaAdi,
                Tutar = o.Tutar,
                ParaBirimi = o.ParaBirimi,
                KasaParaBirimi = o.KasaParaBirimi,
                KasaTutari = o.KasaTutari,
                KurDegeri = o.KurDegeri,
                Aciklama = o.Aciklama
            }).ToList()
        };
    }

    private static SatisListeDto ListeMap(SatisListeSatir s) => new()
    {
        Id = s.Id,
        SatisNo = s.SatisNo,
        SatisTarihi = s.SatisTarihi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        GenelToplam = s.GenelToplam,
        ParaBirimi = s.ParaBirimi,
        Durum = s.Durum,
        OlusturanKullaniciId = s.OlusturanKullaniciId
    };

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
            throw new AurixSubeException(HataKodlari.SubeYetki, "Bu şube için yetkiniz yok.", 403);
        }
    }

    private static int? SubeFiltresiCoz(IReadOnlyList<int> yetkili, int? subeId)
    {
        if (subeId is null or <= 0) return null;
        if (!yetkili.Contains(subeId.Value))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, "Seçilen şube için yetkiniz yok.", 403);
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
}
