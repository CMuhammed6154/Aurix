using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Aurix.Application.Services;

public interface IKonsinyeYonetimServisi
{
    Task<SayfalamaYanit<KonsinyeListeDto>> ListeleAsync(
        string? yon, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default);
    Task<KonsinyeDetayDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<KonsinyeDetayDto> OlusturAsync(KonsinyeOlusturDto dto, CancellationToken ct = default);
    Task<KonsinyeDetayDto> SatisBildirAsync(int id, KonsinyeIslemDto dto, CancellationToken ct = default);
    Task<KonsinyeDetayDto> IadeAlAsync(int id, KonsinyeIslemDto dto, CancellationToken ct = default);
    Task<KonsinyeDetayDto> IptalEtAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Konsinye takibi. Verilen: stoktan çıkar, iadede stoğa döner; satış stoğu değiştirmez (ürün zaten çıkmıştır).
/// Alınan: stoğa girer, iadede stoktan çıkar; satış normal Satış ekranından yapıldığı için burada yalnızca
/// takip amacıyla işaretlenir (stok iki kez düşülmez).
/// </summary>
public sealed class KonsinyeYonetimServisi : TakipServisTemeli, IKonsinyeYonetimServisi
{
    private readonly IKonsinyeRepository _repo;
    private readonly ICariRepository _cariRepo;
    private readonly IUrunRepository _urunRepo;
    private readonly IStokYonetimServisi _stok;
    private readonly ILogger<KonsinyeYonetimServisi> _log;

    public KonsinyeYonetimServisi(
        IKonsinyeRepository repo,
        ICariRepository cariRepo,
        IUrunRepository urunRepo,
        IStokYonetimServisi stok,
        IFirmaCalismaContextAccessor ctx,
        IHttpContextAccessor http,
        ILogger<KonsinyeYonetimServisi> log) : base(ctx, http)
    {
        _repo = repo;
        _cariRepo = cariRepo;
        _urunRepo = urunRepo;
        _stok = stok;
        _log = log;
    }

    public async Task<SayfalamaYanit<KonsinyeListeDto>> ListeleAsync(
        string? yon, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), yon, durum, arama, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public async Task<KonsinyeDetayDto?> GetirAsync(int id, CancellationToken ct = default)
    {
        var detay = await _repo.GetirAsync(Baglam.FirmaId, id, ct);
        if (detay is null) return null;
        if (!KimlikYardimcisi.SubeYetkisiVarMi(Kullanici, detay.Konsinye.SubeId))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, "Bu şube için yetkiniz yok.", 403);
        }

        return detay;
    }

    public async Task<KonsinyeDetayDto> OlusturAsync(KonsinyeOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (!KonsinyeSabitleri.YonGecerliMi(dto.Yon))
            throw new AurixValidationException("Konsinye yönü Verilen veya Alınan olmalıdır.");
        if (dto.CariId <= 0)
            throw new AurixValidationException("Cari seçilmelidir.");
        if (dto.Kalemler is null || dto.Kalemler.Count == 0)
            throw new AurixValidationException("En az bir ürün kalemi eklenmelidir.");
        if (dto.Kalemler.Any(k => k.UrunId <= 0 || k.Miktar <= 0))
            throw new AurixValidationException("Kalemlerde ürün seçilmeli ve miktar sıfırdan büyük olmalıdır.");
        if (dto.VadeTarihi is not null && dto.Tarih is not null && dto.VadeTarihi.Value.Date < dto.Tarih.Value.Date)
            throw new AurixValidationException("Vade tarihi konsinye tarihinden önce olamaz.");
        if ((dto.Aciklama?.Length ?? 0) > 500)
            throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");

        SubeYazmaDogrula(ctx.AktifSubeId);

        var cari = await _cariRepo.GetirAsync(ctx.FirmaId, dto.CariId, ct)
            ?? throw new AurixValidationException("Cari bulunamadı.");
        if (!cari.AktifMi)
            throw new AurixBusinessException("Pasif cari ile konsinye oluşturulamaz.");

        // Aynı ürün birden çok satırda gelirse birleştir.
        var birlesik = dto.Kalemler
            .GroupBy(k => k.UrunId)
            .Select(g => new KonsinyeKalemGirisDto { UrunId = g.Key, Miktar = g.Sum(x => x.Miktar) })
            .ToList();

        var kayitlar = new List<KonsinyeKalemKayit>();
        foreach (var k in birlesik)
        {
            var urun = await _urunRepo.GetirAsync(ctx.FirmaId, k.UrunId, ct)
                ?? throw new AurixValidationException("Ürün bulunamadı.");
            if (!urun.AktifMi)
                throw new AurixBusinessException($"Pasif ürün konsinyeye eklenemez: {urun.UrunAdi}");
            kayitlar.Add(new KonsinyeKalemKayit(k.UrunId, k.Miktar, urun.Gram, urun.HasGram));
        }

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, kayitlar, ct);
        var detay = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixBusinessException("Konsinye oluşturuldu ancak okunamadı.");

        var tip = dto.Yon == KonsinyeSabitleri.Verilen
            ? StokHareketTipleri.KonsinyeCikisi
            : StokHareketTipleri.KonsinyeGirisi;
        var tersTip = dto.Yon == KonsinyeSabitleri.Verilen
            ? StokHareketTipleri.KonsinyeGirisi
            : StokHareketTipleri.KonsinyeCikisi;

        var uygulananlar = new List<KonsinyeKalemKayit>();
        try
        {
            foreach (var k in kayitlar)
            {
                await StokHareketiUygulaAsync(ctx.AktifSubeId, id, detay.Konsinye.KonsinyeNo, k, k.Miktar, tip, ct);
                uygulananlar.Add(k);
            }
        }
        catch
        {
            // Stok hareketi uygulanamadıysa (örn. yetersiz stok) kaydı geri al: uygulananları ters çevir ve iptal et.
            foreach (var k in uygulananlar)
            {
                await TersHareketDeneAsync(ctx.AktifSubeId, id, detay.Konsinye.KonsinyeNo, k, k.Miktar, tersTip, ct);
            }

            await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
            throw;
        }

        return detay;
    }

    public Task<KonsinyeDetayDto> SatisBildirAsync(int id, KonsinyeIslemDto dto, CancellationToken ct = default) =>
        KalemIslemAsync(id, dto, iadeMi: false, ct);

    public Task<KonsinyeDetayDto> IadeAlAsync(int id, KonsinyeIslemDto dto, CancellationToken ct = default) =>
        KalemIslemAsync(id, dto, iadeMi: true, ct);

    public async Task<KonsinyeDetayDto> IptalEtAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var detay = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixNotFoundException("Konsinye bulunamadı.");
        SubeYazmaDogrula(detay.Konsinye.SubeId);

        if (detay.Konsinye.Durum is KonsinyeSabitleri.Iptal or KonsinyeSabitleri.Kapali)
            throw new AurixBusinessException("Kapalı veya iptal edilmiş konsinye iptal edilemez.");
        if (detay.Kalemler.Any(k => k.SatilanMiktar > 0))
            throw new AurixBusinessException(
                "Satışı bildirilmiş kalemi olan konsinye iptal edilemez; kalan ürünler için iade alın.");

        var verilenMi = detay.Konsinye.Yon == KonsinyeSabitleri.Verilen;
        var tip = verilenMi ? StokHareketTipleri.KonsinyeGirisi : StokHareketTipleri.KonsinyeCikisi;

        // Henüz iade edilmemiş kalan miktarları stoğa ters yansıt; hata olursa iptal yazılmaz.
        foreach (var k in detay.Kalemler.Where(k => k.KalanMiktar > 0))
        {
            var kayit = new KonsinyeKalemKayit(k.UrunId, k.KalanMiktar, k.BirimGram, k.BirimHasGram);
            await StokHareketiUygulaAsync(
                detay.Konsinye.SubeId, id, detay.Konsinye.KonsinyeNo, kayit, k.KalanMiktar, tip, ct);
        }

        await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    private async Task<KonsinyeDetayDto> KalemIslemAsync(
        int id, KonsinyeIslemDto dto, bool iadeMi, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.KalemId <= 0)
            throw new AurixValidationException("Kalem seçilmelidir.");
        if (dto.Miktar <= 0)
            throw new AurixValidationException("Miktar sıfırdan büyük olmalıdır.");

        var detay = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixNotFoundException("Konsinye bulunamadı.");
        SubeYazmaDogrula(detay.Konsinye.SubeId);

        if (detay.Konsinye.Durum is KonsinyeSabitleri.Iptal or KonsinyeSabitleri.Kapali)
            throw new AurixBusinessException("Kapalı veya iptal edilmiş konsinyede işlem yapılamaz.");

        var kalem = detay.Kalemler.FirstOrDefault(k => k.Id == dto.KalemId)
            ?? throw new AurixValidationException("Kalem bulunamadı.");
        if (dto.Miktar > kalem.KalanMiktar)
            throw new AurixBusinessException(
                $"Miktar kalan miktarı aşıyor (kalan: {kalem.KalanMiktar:0.####}).");

        // Stok önce: başarısız olursa (örn. alınan konsinyede iade için yetersiz stok) kayıt değişmez.
        var verilenMi = detay.Konsinye.Yon == KonsinyeSabitleri.Verilen;
        string? stokTipi = null;
        if (iadeMi)
        {
            stokTipi = verilenMi ? StokHareketTipleri.KonsinyeGirisi : StokHareketTipleri.KonsinyeCikisi;
        }

        var kayit = new KonsinyeKalemKayit(kalem.UrunId, dto.Miktar, kalem.BirimGram, kalem.BirimHasGram);
        if (stokTipi is not null)
        {
            await StokHareketiUygulaAsync(
                detay.Konsinye.SubeId, id, detay.Konsinye.KonsinyeNo, kayit, dto.Miktar, stokTipi, ct);
        }

        var uygulandi = await _repo.KalemIslemUygulaAsync(ctx.FirmaId, id, dto.KalemId, iadeMi, dto.Miktar, ct);
        if (!uygulandi)
        {
            if (stokTipi is not null)
            {
                var ters = stokTipi == StokHareketTipleri.KonsinyeGirisi
                    ? StokHareketTipleri.KonsinyeCikisi
                    : StokHareketTipleri.KonsinyeGirisi;
                await TersHareketDeneAsync(
                    detay.Konsinye.SubeId, id, detay.Konsinye.KonsinyeNo, kayit, dto.Miktar, ters, ct);
            }

            throw new AurixBusinessException("İşlem uygulanamadı; kalan miktar değişmiş olabilir. Sayfayı yenileyin.");
        }

        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    private Task StokHareketiUygulaAsync(
        int subeId, int konsinyeId, string konsinyeNo, KonsinyeKalemKayit kalem, decimal miktar, string tip,
        CancellationToken ct) =>
        _stok.KaynakliHareketUygulaAsync(
            subeId,
            kalem.UrunId,
            tip,
            StokHareketKaynakTipleri.Konsinye,
            konsinyeId,
            miktar,
            DateTime.Now,
            gram: kalem.BirimGram is null ? null : kalem.BirimGram * miktar,
            hasGram: kalem.BirimHasGram is null ? null : kalem.BirimHasGram * miktar,
            aciklama: $"Konsinye {konsinyeNo}",
            iptalToken: ct);

    private async Task TersHareketDeneAsync(
        int subeId, int konsinyeId, string konsinyeNo, KonsinyeKalemKayit kalem, decimal miktar, string tip,
        CancellationToken ct)
    {
        try
        {
            await StokHareketiUygulaAsync(subeId, konsinyeId, konsinyeNo, kalem, miktar, tip, ct);
        }
        catch (Exception ex)
        {
            _log.LogError(
                ex,
                "Konsinye {KonsinyeNo} (Id={KonsinyeId}) telafi stok hareketi uygulanamadı; UrunId={UrunId}, Miktar={Miktar}.",
                konsinyeNo,
                konsinyeId,
                kalem.UrunId,
                miktar);
        }
    }
}
