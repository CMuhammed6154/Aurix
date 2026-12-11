using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IKarmaIslemYonetimServisi
{
    Task<SayfalamaYanit<KarmaIslemDto>> ListeleAsync(
        string? yon, string? durum, int? cariId, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default);
    Task<KarmaIslemDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<KarmaIslemDto> OlusturAsync(KarmaIslemOlusturDto dto, CancellationToken ct = default);
    Task<KarmaIslemDto> IptalEtAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Karma tahsilat/ödeme: aynı cariden birden çok kasa/para biriminde (örn. nakit TL + USD) tek belgeyle tahsilat
/// veya ödeme. Her satır ayrı kasa hareketi (cari bağlı) olarak yazılır; iptalde iade hareketleri atılır.
/// </summary>
public sealed class KarmaIslemYonetimServisi : TakipServisTemeli, IKarmaIslemYonetimServisi
{
    private readonly IKarmaIslemRepository _repo;
    private readonly IKasaYonetimServisi _kasa;

    public KarmaIslemYonetimServisi(
        IKarmaIslemRepository repo, IKasaYonetimServisi kasa, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http)
    {
        _repo = repo;
        _kasa = kasa;
    }

    public async Task<SayfalamaYanit<KarmaIslemDto>> ListeleAsync(
        string? yon, string? durum, int? cariId, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), yon, durum, cariId, baslangic, bitis, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<KarmaIslemDto?> GetirAsync(int id, CancellationToken ct = default) => _repo.GetirAsync(Baglam.FirmaId, id, ct);

    private Task Hareket(int kasaId, string tip, decimal tutar, DateTime tarih, int cariId, string aciklama, CancellationToken ct) =>
        _kasa.HareketOlusturAsync(
            new KasaHareketOlusturDto
            {
                KasaId = kasaId, HareketTipi = tip, Tutar = tutar, HareketTarihi = tarih, CariId = cariId, Aciklama = aciklama
            },
            ct);

    public async Task<KarmaIslemDto> OlusturAsync(KarmaIslemOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Yon is not (KarmaIslemSabitleri.Tahsilat or KarmaIslemSabitleri.Odeme))
            throw new AurixValidationException("İşlem yönü Tahsilat veya Ödeme olmalıdır.");
        if (dto.CariId <= 0) throw new AurixValidationException("Cari seçilmelidir.");
        if (dto.Satirlar is null || dto.Satirlar.Count == 0) throw new AurixValidationException("En az bir kasa satırı girin.");
        if (dto.Satirlar.Any(s => s.KasaId <= 0 || s.Tutar <= 0))
            throw new AurixValidationException("Her satırda kasa seçilmeli ve tutar sıfırdan büyük olmalıdır.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");

        SubeYazmaDogrula(ctx.AktifSubeId);
        var kayitlar = new List<KarmaIslemSatirKayit>();
        foreach (var s in dto.Satirlar)
        {
            var kasa = await _kasa.GetirAsync(s.KasaId, ct) ?? throw new AurixValidationException("Kasa bulunamadı.");
            kayitlar.Add(new KarmaIslemSatirKayit(s.KasaId, kasa.ParaBirimi, s.Tutar));
        }

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, kayitlar, ct);
        var kayit = (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
        var tahsilatMi = dto.Yon == KarmaIslemSabitleri.Tahsilat;
        var tip = tahsilatMi ? KasaHareketTipleri.Tahsilat : KasaHareketTipleri.Odeme;
        var geriTip = tahsilatMi ? KasaHareketTipleri.IadeTahsilat : KasaHareketTipleri.IadeOdeme;
        var uygulanan = new List<KarmaIslemSatirKayit>();
        try
        {
            foreach (var s in kayitlar)
            {
                await Hareket(s.KasaId, tip, s.Tutar, kayit.Tarih, dto.CariId, $"Karma {kayit.IslemNo}", ct);
                uygulanan.Add(s);
            }
        }
        catch
        {
            foreach (var s in uygulanan)
            {
                await Hareket(s.KasaId, geriTip, s.Tutar, DateTime.Today, dto.CariId, $"Karma {kayit.IslemNo} geri alma", ct);
            }

            await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
            throw;
        }

        return kayit;
    }

    public async Task<KarmaIslemDto> IptalEtAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var k = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Karma işlem bulunamadı.");
        SubeYazmaDogrula(k.SubeId);
        if (k.Durum != KarmaIslemSabitleri.Aktif) throw new AurixBusinessException("İşlem zaten iptal edilmiş.");

        var geriTip = k.Yon == KarmaIslemSabitleri.Tahsilat ? KasaHareketTipleri.IadeTahsilat : KasaHareketTipleri.IadeOdeme;
        var tersTip = k.Yon == KarmaIslemSabitleri.Tahsilat ? KasaHareketTipleri.Tahsilat : KasaHareketTipleri.Odeme;
        var uygulanan = new List<KarmaIslemSatirDto>();
        try
        {
            foreach (var s in k.Satirlar)
            {
                await Hareket(s.KasaId, geriTip, s.Tutar, DateTime.Today, k.CariId, $"Karma {k.IslemNo} iptali", ct);
                uygulanan.Add(s);
            }
        }
        catch
        {
            foreach (var s in uygulanan)
            {
                await Hareket(s.KasaId, tersTip, s.Tutar, DateTime.Today, k.CariId, $"Karma {k.IslemNo} iptal geri alma", ct);
            }

            throw;
        }

        await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
