using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Memory;

namespace Aurix.Application.Services;

public interface IKurYonetimServisi
{
    Task<IReadOnlyList<KurListeDto>> GuncelListeleAsync(
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default);

    Task<KurDto?> GuncelGetirAsync(
        string kod,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default);

    Task<KurDto?> GetirAsync(int id, CancellationToken ct = default);

    Task<SayfalamaYanit<KurListeDto>> GecmisListeleAsync(
        KurFiltreDto? filtre = null,
        CancellationToken ct = default);

    Task<KurDto> OlusturAsync(KurOlusturDto dto, CancellationToken ct = default);

    /// <summary>Mevcut kayıt koduna yeni revizyon satırı ekler (geçmiş korunur).</summary>
    Task<KurDto> RevizyonEkleAsync(int kaynakId, KurRevizyonDto dto, CancellationToken ct = default);

    Task PasifeAlAsync(int id, CancellationToken ct = default);

    Task<KurHasHesapSonucDto> HasHesaplaAsync(KurHasHesapIstekDto dto, CancellationToken ct = default);

    /// <summary>
    /// Ayar bazlı kuyumculuk fiyatlandırması (C2) — merkezi hesaplama motorunu (C1) kullanır.
    /// Has kuru + ayar oranı + işçilik + taş/ek maliyet ile alış/satış fiyatını ayırır.
    /// </summary>
    Task<KurAyarFiyatHesapSonucDto> AyarFiyatHesaplaAsync(
        KurAyarFiyatHesapIstekDto dto, CancellationToken ct = default);
}

/// <summary>Firma geneli altın/döviz kurları. Güncel liste kısa süreli bellek önbelleği kullanır.</summary>
public sealed class KurYonetimServisi : IKurYonetimServisi
{
    private static readonly TimeSpan OnbellekSure = TimeSpan.FromMinutes(2);
    private readonly IKurRepository _repo;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IMemoryCache _cache;

    public KurYonetimServisi(
        IKurRepository repo,
        IFirmaCalismaContextAccessor calismaContext,
        IMemoryCache cache)
    {
        _repo = repo;
        _calismaContext = calismaContext;
        _cache = cache;
    }

    public async Task<IReadOnlyList<KurListeDto>> GuncelListeleAsync(
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var gun = (tarih ?? DateTime.UtcNow).Date;
        var tur = string.IsNullOrWhiteSpace(kurTuru) ? null : KurTurleri.Dogrula(kurTuru);
        var anahtar = OnbellekAnahtari(ctx.FirmaId, tur, gun);

        if (_cache.TryGetValue(anahtar, out IReadOnlyList<KurListeDto>? cached) && cached is not null)
        {
            return cached;
        }

        try
        {
            var liste = await _repo.GuncelListeleAsync(ctx.FirmaId, tur, gun, ct);
            var dto = liste.Select(ListeMap).ToList();
            _cache.Set(anahtar, (IReadOnlyList<KurListeDto>)dto, OnbellekSure);
            return dto;
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurDto?> GuncelGetirAsync(
        string kod,
        string? kurTuru = null,
        DateTime? tarih = null,
        CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        try
        {
            var k = KurKurallari.KodDogrula(kod);
            var tur = string.IsNullOrWhiteSpace(kurTuru) ? null : KurTurleri.Dogrula(kurTuru);
            var satir = await _repo.GuncelGetirAsync(ctx.FirmaId, k, tur, tarih, ct);
            return satir is null ? null : DetayMap(satir);
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurDto?> GetirAsync(int id, CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var satir = await _repo.GetirAsync(ctx.FirmaId, id, ct);
        return satir is null ? null : DetayMap(satir);
    }

    public async Task<SayfalamaYanit<KurListeDto>> GecmisListeleAsync(
        KurFiltreDto? filtre = null,
        CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        filtre ??= new KurFiltreDto();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);

        try
        {
            var tur = string.IsNullOrWhiteSpace(filtre.KurTuru)
                ? null
                : KurTurleri.Dogrula(filtre.KurTuru);
            var kay = string.IsNullOrWhiteSpace(filtre.Kaynak)
                ? null
                : KurKaynaklari.Dogrula(filtre.Kaynak);

            var (liste, toplam) = await _repo.GecmisListeleAsync(
                ctx.FirmaId,
                tur,
                filtre.Kod,
                filtre.BaslangicTarihi,
                filtre.BitisTarihi,
                kay,
                filtre.AktifMi,
                b,
                (s - 1) * b,
                ct);

            return SayfalamaYardimcisi.Olustur(liste.Select(ListeMap).ToList(), toplam, s, b);
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurDto> OlusturAsync(KurOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            await AyarBaglantisiDogrulaAsync(ctx.FirmaId, dto.KurTuru, dto.AyarId, ct);

            var kayit = Kur.Olustur(
                ctx.FirmaId,
                dto.KurTuru,
                dto.Kod,
                dto.Ad,
                dto.Alis,
                dto.Satis,
                dto.ParaBirimi,
                dto.Tarih,
                ctx.KullaniciId,
                dto.Kaynak ?? KurKaynaklari.Manuel,
                dto.AyarId);

            var cakisma = await _repo.AyniBusinessKeyVarMiAsync(
                kayit.FirmaId, kayit.KurTuru, kayit.Kod, kayit.Tarih, ct);
            KurKurallari.AyniGunTekrarOlmali(cakisma);

            var id = await _repo.OlusturAsync(kayit, ct);
            OnbellegiTemizle(ctx.FirmaId);
            var detay = await _repo.GetirAsync(ctx.FirmaId, id, ct)
                ?? throw new AurixBusinessException("Kur oluşturuldu ancak okunamadı.", HataKodlari.Business);
            return DetayMap(detay);
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurDto> RevizyonEkleAsync(int kaynakId, KurRevizyonDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            var kaynak = await _repo.GetirAsync(ctx.FirmaId, kaynakId, ct)
                ?? throw new AurixNotFoundException("Kur kaydı bulunamadı.");

            var tarih = (dto.Tarih ?? DateTime.UtcNow).Date;
            var kayit = Kur.Olustur(
                ctx.FirmaId,
                kaynak.KurTuru,
                kaynak.Kod,
                string.IsNullOrWhiteSpace(dto.Ad) ? kaynak.Ad : dto.Ad!,
                dto.Alis,
                dto.Satis,
                string.IsNullOrWhiteSpace(dto.ParaBirimi) ? kaynak.ParaBirimi : dto.ParaBirimi!,
                tarih,
                ctx.KullaniciId,
                dto.Kaynak ?? KurKaynaklari.Manuel,
                kaynak.AyarId);

            var cakisma = await _repo.AyniBusinessKeyVarMiAsync(
                kayit.FirmaId, kayit.KurTuru, kayit.Kod, kayit.Tarih, ct);
            KurKurallari.AyniGunTekrarOlmali(cakisma);

            var id = await _repo.OlusturAsync(kayit, ct);
            OnbellegiTemizle(ctx.FirmaId);
            var detay = await _repo.GetirAsync(ctx.FirmaId, id, ct)
                ?? throw new AurixBusinessException("Kur revizyonu oluşturuldu ancak okunamadı.", HataKodlari.Business);
            return DetayMap(detay);
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task PasifeAlAsync(int id, CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        try
        {
            var satir = await _repo.GetirAsync(ctx.FirmaId, id, ct)
                ?? throw new AurixNotFoundException("Kur kaydı bulunamadı.");

            var entity = new Kur
            {
                Id = satir.Id,
                FirmaId = satir.FirmaId,
                KurTuru = satir.KurTuru,
                Kod = satir.Kod,
                Ad = satir.Ad,
                Alis = satir.Alis,
                Satis = satir.Satis,
                ParaBirimi = satir.ParaBirimi,
                Tarih = satir.Tarih,
                Kaynak = satir.Kaynak,
                AyarId = satir.AyarId,
                AktifMi = satir.AktifMi,
                OlusturanKullaniciId = satir.OlusturanKullaniciId,
                OlusturmaTarihi = satir.OlusturmaTarihi
            };
            entity.PasifeAl(ctx.KullaniciId);
            await _repo.PasifeAlAsync(entity, ct);
            OnbellegiTemizle(ctx.FirmaId);
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurHasHesapSonucDto> HasHesaplaAsync(KurHasHesapIstekDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            decimal milyem;
            if (dto.AyarId is > 0)
            {
                milyem = await _repo.AyarMilyemGetirAsync(ctx.FirmaId, dto.AyarId.Value, ct)
                    ?? throw new AurixValidationException("Ayar bulunamadı veya milyem tanımlı değil.");
            }
            else if (dto.Milyem.HasValue)
            {
                milyem = dto.Milyem.Value;
            }
            else if (dto.AyarSayisi.HasValue)
            {
                milyem = KurKurallari.AyarOraniHesapla(dto.AyarSayisi.Value);
            }
            else
            {
                throw new AurixValidationException("Has hesabı için Milyem, AyarSayisi veya AyarId gerekli.");
            }

            var has = KuyumculukHesapKurallari.HasGramHesapla(dto.Gram, milyem)
                ?? throw new AurixValidationException("Has gram hesaplanamadı.");
            return new KurHasHesapSonucDto
            {
                Gram = dto.Gram,
                Milyem = KurKurallari.KurYuvarla(milyem),
                HasGram = has
            };
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    public async Task<KurAyarFiyatHesapSonucDto> AyarFiyatHesaplaAsync(
        KurAyarFiyatHesapIstekDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = BaglamAl();

        try
        {
            if (dto.HasKuruAlis <= 0 || dto.HasKuruSatis <= 0)
            {
                throw new AurixValidationException("Has kuru sıfırdan büyük olmalıdır.");
            }

            decimal milyem;
            if (dto.AyarId is > 0)
            {
                milyem = await _repo.AyarMilyemGetirAsync(ctx.FirmaId, dto.AyarId.Value, ct)
                    ?? throw new AurixValidationException("Ayar bulunamadı veya milyem tanımlı değil.");
            }
            else if (dto.Milyem.HasValue)
            {
                milyem = dto.Milyem.Value;
            }
            else if (dto.AyarSayisi.HasValue)
            {
                milyem = KurKurallari.AyarOraniHesapla(dto.AyarSayisi.Value);
            }
            else
            {
                throw new AurixValidationException("Fiyat hesabı için Milyem, AyarSayisi veya AyarId gerekli.");
            }

            var hasGram = KuyumculukHesapKurallari.HasGramHesapla(dto.Gram, milyem)
                ?? throw new AurixValidationException("Has gram hesaplanamadı.");

            var metalAlis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * dto.HasKuruAlis);
            var metalSatis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * dto.HasKuruSatis);

            var iscilikTutari = IscilikHesapTipleri.GecerliMi(dto.IscilikHesapTipi)
                ? KuyumculukHesapKurallari.IscilikTutariHesapla(
                    dto.IscilikHesapTipi!, dto.IscilikDegeri ?? 0m, dto.Gram, metalAlis)
                : dto.IscilikTutari;

            var alisFiyati = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
                1m, metalAlis, iscilikTutari, dto.TasMaliyeti, dto.DigerMaliyet);
            var satisFiyati = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
                1m, metalSatis, iscilikTutari, dto.TasMaliyeti, dto.DigerMaliyet);

            return new KurAyarFiyatHesapSonucDto
            {
                Gram = dto.Gram,
                Milyem = KurKurallari.KurYuvarla(milyem),
                HasGram = hasGram,
                MetalAlisFiyati = metalAlis,
                MetalSatisFiyati = metalSatis,
                IscilikTutari = iscilikTutari,
                TasVeDigerMaliyet = KuyumculukHesapKurallari.ParaYuvarla(dto.TasMaliyeti + dto.DigerMaliyet),
                AlisFiyati = alisFiyati,
                SatisFiyati = satisFiyati
            };
        }
        catch (DomainException ex)
        {
            throw MapDomain(ex);
        }
    }

    private async Task AyarBaglantisiDogrulaAsync(
        int firmaId, string kurTuru, int? ayarId, CancellationToken ct)
    {
        if (ayarId is null or <= 0)
        {
            return;
        }

        if (!string.Equals(KurTurleri.Dogrula(kurTuru), KurTurleri.Altin, StringComparison.Ordinal))
        {
            throw new AurixValidationException("Ayar bağlantısı yalnızca altın kurlarında kullanılabilir.");
        }

        if (!await _repo.AyarVarMiAsync(firmaId, ayarId.Value, ct))
        {
            throw new AurixValidationException("Ayar bulunamadı.");
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private static string OnbellekAnahtari(int firmaId, string? tur, DateTime gun) =>
        $"kur:guncel:{firmaId}:{tur ?? "*"}:{gun:yyyyMMdd}";

    private void OnbellegiTemizle(int firmaId)
    {
        // Tarih/tür kombinasyonları az; firma bazlı önek ile bilinen anahtarları temizle.
        foreach (var tur in new string?[] { null, KurTurleri.Altin, KurTurleri.Doviz })
        {
            _cache.Remove(OnbellekAnahtari(firmaId, tur, DateTime.UtcNow.Date));
            _cache.Remove(OnbellekAnahtari(firmaId, tur, DateTime.UtcNow.Date.AddDays(-1)));
        }
    }

    private static KurListeDto ListeMap(KurSatir s) => new()
    {
        Id = s.Id,
        KurTuru = s.KurTuru,
        Kod = s.Kod,
        Ad = s.Ad,
        Alis = s.Alis,
        Satis = s.Satis,
        ParaBirimi = s.ParaBirimi,
        Tarih = s.Tarih,
        Kaynak = s.Kaynak,
        AktifMi = s.AktifMi,
        OlusturmaTarihi = s.OlusturmaTarihi,
        OlusturanKullaniciAd = string.IsNullOrWhiteSpace(s.OlusturanKullaniciAd)
            ? null
            : s.OlusturanKullaniciAd.Trim()
    };

    private static KurDto DetayMap(KurSatir s) => new()
    {
        Id = s.Id,
        FirmaId = s.FirmaId,
        KurTuru = s.KurTuru,
        Kod = s.Kod,
        Ad = s.Ad,
        Alis = s.Alis,
        Satis = s.Satis,
        ParaBirimi = s.ParaBirimi,
        Tarih = s.Tarih,
        Kaynak = s.Kaynak,
        AyarId = s.AyarId,
        AyarAd = s.AyarAd,
        AktifMi = s.AktifMi,
        OlusturanKullaniciId = s.OlusturanKullaniciId,
        OlusturanKullaniciAd = string.IsNullOrWhiteSpace(s.OlusturanKullaniciAd)
            ? null
            : s.OlusturanKullaniciAd.Trim(),
        OlusturmaTarihi = s.OlusturmaTarihi
    };

    private static Exception MapDomain(DomainException ex) => ex switch
    {
        DomainDogrulamaException => new AurixValidationException(ex.Message),
        DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
        _ => new AurixBusinessException(ex.Message, HataKodlari.Business)
    };
}
