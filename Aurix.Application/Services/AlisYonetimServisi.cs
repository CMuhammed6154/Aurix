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

public interface IAlisYonetimServisi
{
    Task<SayfalamaYanit<AlisListeDto>> ListeleAsync(
        AlisFiltreDto? filtre = null,
        CancellationToken iptalToken = default);

    Task<AlisDto?> GetirAsync(int id, CancellationToken iptalToken = default);

    Task<AlisDto> OlusturAsync(AlisOlusturDto dto, CancellationToken iptalToken = default);

    Task<AlisDto> GuncelleAsync(int id, AlisGuncelleDto dto, CancellationToken iptalToken = default);

    Task<AlisDto> TamamlaAsync(int id, CancellationToken iptalToken = default);

    Task<AlisDto> IptalEtAsync(int id, CancellationToken iptalToken = default);
}

public sealed class AlisYonetimServisi : IAlisYonetimServisi
{
    private readonly IAlisRepository _alisRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IUrunRepository _urunRepository;
    private readonly IKasaRepository _kasaRepository;
    private readonly IKurRepository _kurRepository;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AlisYonetimServisi(
        IAlisRepository alisRepository,
        ICariRepository cariRepository,
        IUrunRepository urunRepository,
        IKasaRepository kasaRepository,
        IKurRepository kurRepository,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _alisRepository = alisRepository;
        _cariRepository = cariRepository;
        _urunRepository = urunRepository;
        _kasaRepository = kasaRepository;
        _kurRepository = kurRepository;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SayfalamaYanit<AlisListeDto>> ListeleAsync(
        AlisFiltreDto? filtre = null,
        CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        filtre ??= new AlisFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        if (yetkili.Count == 0)
        {
            return SayfalamaYardimcisi.Olustur(Array.Empty<AlisListeDto>(), 0, s, b);
        }

        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var bitis = filtre.BitisTarihi?.Date.AddDays(1);
        var (liste, toplam) = await _alisRepository.ListeleAsync(
            ctx.FirmaId, yetkili, filtre.Arama, filtre.AlisNo, filtre.CariId, subeId,
            filtre.Durum, filtre.BaslangicTarihi, bitis, b, (s - 1) * b, iptalToken);
        return SayfalamaYardimcisi.Olustur(liste.Select(ListeMap).ToList(), toplam, s, b);
    }

    public async Task<AlisDto?> GetirAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var satir = await _alisRepository.GetirAsync(ctx.FirmaId, id, iptalToken);
        if (satir is null) return null;
        SubeYetkisiniDogrula(satir.SubeId);
        return await DetayMapAsync(ctx.FirmaId, satir, iptalToken);
    }

    public async Task<AlisDto> OlusturAsync(AlisOlusturDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var subeId = AktifSubeYazmaKurallari.OlusturmaSubeIdCoz(ctx, KullaniciAl(), dto.SubeId);

        try
        {
            if (!await _alisRepository.SubeVarMiAsync(subeId, iptalToken))
            {
                throw new AurixValidationException("Şube bulunamadı.");
            }

            var hurdaMi = dto.AlisTuru == AlisTurleri.Hurda;
            if (!hurdaMi && !string.IsNullOrWhiteSpace(dto.AlisTuru) && dto.AlisTuru != AlisTurleri.Normal)
            {
                throw new AurixValidationException("Alış türü geçersiz.");
            }

            if (hurdaMi) HurdaSahibiDogrula(dto.HurdaSahibiAdi, dto.HurdaSahibiKimlikNo);
            await CariDogrulaAsync(ctx.FirmaId, dto.CariId, iptalToken, cariOpsiyonel: hurdaMi);
            var kalemler = await KalemleriOlusturAsync(
                ctx.FirmaId, dto.ParaBirimi, dto.AlisTarihi, dto.Kalemler, iptalToken, hurdaMi);
            var odemeler = await OdemeleriOlusturAsync(
                ctx.FirmaId, subeId, dto.ParaBirimi, dto.AlisTarihi, dto.Odemeler, dto.Tamamla, dto.CariId, iptalToken);

            var alis = Alis.Olustur(
                ctx.FirmaId, subeId, dto.AlisTarihi, dto.ParaBirimi, ctx.KullaniciId,
                dto.CariId, dto.IndirimTutari, dto.Aciklama);
            if (hurdaMi) alis.HurdaBilgisiAta(dto.HurdaSahibiAdi, dto.HurdaSahibiKimlikNo, dto.HurdaSahibiTelefon);

            var id = await _alisRepository.OlusturAsync(alis, kalemler, odemeler, dto.Tamamla, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Alış oluşturuldu ancak okunamadı.");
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

    public async Task<AlisDto> GuncelleAsync(int id, AlisGuncelleDto dto, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();
        var mevcut = await _alisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Alış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            var hurdaMi = mevcut.AlisTuru == AlisTurleri.Hurda;
            if (hurdaMi) HurdaSahibiDogrula(dto.HurdaSahibiAdi, dto.HurdaSahibiKimlikNo);
            await CariDogrulaAsync(ctx.FirmaId, dto.CariId, iptalToken, cariOpsiyonel: hurdaMi);
            var kalemler = await KalemleriOlusturAsync(
                ctx.FirmaId, mevcut.ParaBirimi, dto.AlisTarihi, dto.Kalemler, iptalToken, hurdaMi);
            var odemeler = await OdemeleriOlusturAsync(
                ctx.FirmaId, mevcut.SubeId, mevcut.ParaBirimi, dto.AlisTarihi, dto.Odemeler, tamamlaIcin: false, dto.CariId, iptalToken);

            var entity = Alis.Olustur(
                mevcut.FirmaId, mevcut.SubeId, dto.AlisTarihi, mevcut.ParaBirimi, ctx.KullaniciId,
                dto.CariId, dto.IndirimTutari, dto.Aciklama);
            entity.Id = id;
            entity.AlisNoAta(mevcut.AlisNo);
            entity.Durum = mevcut.Durum;
            entity.BilgileriGuncelle(dto.AlisTarihi, dto.CariId, dto.IndirimTutari, dto.Aciklama, ctx.KullaniciId);
            if (hurdaMi) entity.HurdaBilgisiAta(dto.HurdaSahibiAdi, dto.HurdaSahibiKimlikNo, dto.HurdaSahibiTelefon);

            await _alisRepository.GuncelleAsync(entity, kalemler, odemeler, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Alış güncellendi ancak okunamadı.");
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

    public async Task<AlisDto> TamamlaAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var mevcut = await _alisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Alış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            await _alisRepository.TamamlaAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Alış tamamlandı ancak okunamadı.");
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

    public async Task<AlisDto> IptalEtAsync(int id, CancellationToken iptalToken = default)
    {
        var ctx = BaglamAl();
        var mevcut = await _alisRepository.GetirAsync(ctx.FirmaId, id, iptalToken)
            ?? throw new AurixNotFoundException("Alış bulunamadı.");
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(ctx, KullaniciAl(), mevcut.SubeId);

        try
        {
            await _alisRepository.IptalEtAsync(ctx.FirmaId, id, ctx.KullaniciId, iptalToken);
            return await GetirAsync(id, iptalToken)
                ?? throw new AurixBusinessException("Alış iptal edildi ancak okunamadı.");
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

    private static void HurdaSahibiDogrula(string? ad, string? kimlikNo)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new AurixValidationException("Hurda alışında müşteri adı soyadı zorunludur.");
        }

        var kimlik = (kimlikNo ?? string.Empty).Trim();
        if (kimlik.Length is < 5 or > 20)
        {
            throw new AurixValidationException("Hurda alışında kimlik no (T.C. / pasaport) zorunludur.");
        }
    }

    private async Task CariDogrulaAsync(int firmaId, int? cariId, CancellationToken ct, bool cariOpsiyonel = false)
    {
        if (cariId is null or <= 0)
        {
            if (cariOpsiyonel) return;
            throw new AurixValidationException("Tedarikçi (cari) zorunludur.");
        }

        var cari = await _cariRepository.GetirAsync(firmaId, cariId.Value, ct);
        if (cari is null)
        {
            throw new AurixValidationException("Cari bulunamadı.");
        }
    }

    private async Task<List<AlisKalem>> KalemleriOlusturAsync(
        int firmaId, string paraBirimi, DateTime alisTarihi, List<AlisKalemOlusturDto> kalemDto, CancellationToken ct,
        bool hurdaMi = false)
    {
        if (kalemDto is null || kalemDto.Count == 0)
        {
            throw new AurixValidationException("Alışta en az bir kalem olmalıdır.");
        }

        var urunIds = kalemDto.Select(k => k.UrunId).Where(i => i > 0).Distinct().ToArray();
        var urunler = (await _urunRepository.GetirByIdsAsync(firmaId, urunIds, ct))
            .ToDictionary(u => u.Id);
        var ayarlar = (await _urunRepository.AyarlariGetirAsync(firmaId, madenId: null, aktifMi: null, ct))
            .ToDictionary(a => a.Id, a => a.Milyem);

        // Belgeye özel (tarih bazlı) altın ve döviz kuru — belge kaydedildiği andaki değer olarak
        // her kaleme anlık görüntü (snapshot) şeklinde yazılır; sonradan kur değişse de bu belge
        // etkilenmez (C6 §4).
        var hasKur = await _kurRepository.GuncelGetirAsync(firmaId, "HAS", KurTurleri.Altin, alisTarihi, ct);
        var altinKuru = hasKur?.Alis;
        decimal? dovizKuru = null;
        if (!string.Equals(paraBirimi, KasaParaBirimleri.Try, StringComparison.Ordinal))
        {
            var dovizKur = await _kurRepository.GuncelGetirAsync(firmaId, paraBirimi, KurTurleri.Doviz, alisTarihi, ct);
            dovizKuru = dovizKur?.Alis;
        }

        var liste = new List<AlisKalem>();
        var sira = 1;
        foreach (var k in kalemDto)
        {
            if (!urunler.TryGetValue(k.UrunId, out var urun))
            {
                throw new AurixValidationException($"Ürün bulunamadı (Id={k.UrunId}).");
            }

            if (!urun.AktifMi)
            {
                throw new AurixValidationException($"Pasif ürün alınamaz: {urun.UrunNo}");
            }

            if (hurdaMi && urun.UrunTipi != UrunTipleri.Hurda)
            {
                throw new AurixValidationException($"Hurda alışında yalnızca Hurda tipi ürün kullanılabilir: {urun.UrunNo}");
            }

            var milyem = urun.AyarId is > 0 && ayarlar.TryGetValue(urun.AyarId.Value, out var m) ? m : (decimal?)null;
            var kalemGram = k.Gram ?? urun.Gram;
            KuyumculukHesapKurallari.HasGramTutarliligniDogrula(kalemGram, k.HasGram, milyem);

            // Fire "Alis" aşamasında tanımlıysa (C4) alınan gram, fire düşülerek kredilendirilir —
            // yalnızca bu tek aşamada uygulanır (ürünün FireAsamasi'si tekil olduğundan Maliyet/
            // Uretim aşamasında aynı fire tekrar uygulanmaz).
            var efektifGram = kalemGram;
            var efektifHasGram = k.HasGram;
            decimal? fireMiktariUygulanan = null;
            if (urun.FireAsamasi == FireAsamalari.Alis && kalemGram is > 0)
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
            liste.Add(AlisKalem.Olustur(
                k.UrunId, k.Miktar, k.BirimFiyat, sira++,
                k.IndirimTutari, efektifGram, efektifHasGram, k.KdvOrani, iscilikTutari,
                k.TasMaliyeti, k.DigerMaliyet,
                ayarId: urun.AyarId, milyem: milyem, brutGram: urun.BrutGram, tasGram: urun.TasGram,
                fireMiktari: fireMiktariUygulanan, altinKuru: altinKuru, dovizKuru: dovizKuru));
        }

        return liste;
    }

    private async Task<List<AlisOdeme>> OdemeleriOlusturAsync(
        int firmaId,
        int subeId,
        string paraBirimi,
        DateTime islemTarihi,
        List<AlisOdemeOlusturDto> odemeDto,
        bool tamamlaIcin,
        int? cariId,
        CancellationToken ct)
    {
        odemeDto ??= [];
        if (tamamlaIcin && odemeDto.Count == 0 && cariId is not > 0)
        {
            throw new AurixValidationException("Tamamlanan alışta en az bir ödeme olmalıdır.");
        }

        // Belge şubesi tek kez yetkilendirilir; kasalar aynı SubeId'ye bağlanır.
        SubeYetkisiniDogrula(subeId);

        var kasaIds = odemeDto.Select(o => o.KasaId).Where(i => i > 0).Distinct().ToArray();
        var kasalar = kasaIds.Length == 0
            ? new Dictionary<int, Kasa>()
            : (await _kasaRepository.GetirByIdsAsync(firmaId, kasaIds, ct)).ToDictionary(k => k.Id);

        var liste = new List<AlisOdeme>();
        foreach (var o in odemeDto)
        {
            if (!kasalar.TryGetValue(o.KasaId, out var kasa))
            {
                throw new AurixValidationException($"Kasa bulunamadı (Id={o.KasaId}).");
            }

            if (kasa.SubeId != subeId)
            {
                throw new AurixValidationException("Kasa, alış şubesine ait olmalıdır.");
            }

            var (kasaTutari, kurDegeri) = await ParaBirimiCevirAsync(
                firmaId, o.Tutar, paraBirimi, kasa.ParaBirimi, islemTarihi, ct);

            liste.Add(AlisOdeme.Olustur(
                o.KasaId, o.Tutar, paraBirimi, kasa.ParaBirimi, kasaTutari, kurDegeri, o.OdemeTipi, o.Aciklama));
        }

        return liste;
    }

    /// <summary>
    /// Ödeme tutarını alış para biriminden kasa para birimine çevirir.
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
            return (AlisKurallari.Yuvarla(tutar), null);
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

    private async Task<AlisDto> DetayMapAsync(int firmaId, AlisDetaySatir s, CancellationToken ct)
    {
        var kalemler = await _alisRepository.KalemleriGetirAsync(firmaId, s.Id, ct);
        var odemeler = await _alisRepository.OdemeleriGetirAsync(firmaId, s.Id, ct);
        return new AlisDto
        {
            Id = s.Id,
            FirmaId = s.FirmaId,
            SubeId = s.SubeId,
            SubeAdi = s.SubeAdi,
            AlisNo = s.AlisNo,
            CariId = s.CariId,
            CariAdi = s.CariAdi,
            AlisTarihi = s.AlisTarihi,
            AraToplam = s.AraToplam,
            IndirimTutari = s.IndirimTutari,
            GenelToplam = s.GenelToplam,
            ParaBirimi = s.ParaBirimi,
            Aciklama = s.Aciklama,
            Durum = s.Durum,
            OlusturanKullaniciId = s.OlusturanKullaniciId,
            OlusturmaTarihi = s.OlusturmaTarihi,
            GuncellemeTarihi = s.GuncellemeTarihi,
            AlisTuru = s.AlisTuru,
            HurdaSahibiAdi = s.HurdaSahibiAdi,
            HurdaSahibiKimlikNo = s.HurdaSahibiKimlikNo,
            HurdaSahibiTelefon = s.HurdaSahibiTelefon,
            Kalemler = kalemler.Select(k => new AlisKalemDto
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
                AyarId = k.AyarId,
                AyarAdi = k.AyarAdi,
                Milyem = k.Milyem,
                BrutGram = k.BrutGram,
                TasGram = k.TasGram,
                FireMiktari = k.FireMiktari,
                AltinKuru = k.AltinKuru,
                DovizKuru = k.DovizKuru
            }).ToList(),
            Odemeler = odemeler.Select(o => new AlisOdemeDto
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

    private static AlisListeDto ListeMap(AlisListeSatir s) => new()
    {
        Id = s.Id,
        AlisNo = s.AlisNo,
        AlisTarihi = s.AlisTarihi,
        SubeId = s.SubeId,
        SubeAdi = s.SubeAdi,
        CariId = s.CariId,
        CariAdi = s.CariAdi,
        GenelToplam = s.GenelToplam,
        ParaBirimi = s.ParaBirimi,
        Durum = s.Durum,
        OlusturanKullaniciId = s.OlusturanKullaniciId,
        AlisTuru = s.AlisTuru,
        HurdaSahibiAdi = s.HurdaSahibiAdi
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
