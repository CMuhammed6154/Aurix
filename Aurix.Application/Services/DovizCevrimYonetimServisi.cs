using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IDovizCevrimYonetimServisi
{
    Task<SayfalamaYanit<DovizCevrimDto>> ListeleAsync(
        string? yon, string? durum, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default);
    Task<DovizCevrimDto> OlusturAsync(DovizCevrimOlusturDto dto, CancellationToken ct = default);
    Task<DovizCevrimDto> IptalEtAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Döviz alış-satış: döviz kasası ile TL kasası arasında kurla çevrim. İki kasa hareketi yazılır;
/// ikincisi başarısız olursa birincisi geri alınır, iptalde ters hareketler atılır.
/// </summary>
public sealed class DovizCevrimYonetimServisi : TakipServisTemeli, IDovizCevrimYonetimServisi
{
    private readonly IDovizCevrimRepository _repo;
    private readonly IKasaYonetimServisi _kasa;

    public DovizCevrimYonetimServisi(
        IDovizCevrimRepository repo, IKasaYonetimServisi kasa, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http)
    {
        _repo = repo;
        _kasa = kasa;
    }

    public async Task<SayfalamaYanit<DovizCevrimDto>> ListeleAsync(
        string? yon, string? durum, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), yon, durum, baslangic, bitis, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    private Task KasaHareketiAsync(int kasaId, string tip, decimal tutar, DateTime tarih, string aciklama, CancellationToken ct) =>
        _kasa.HareketOlusturAsync(
            new KasaHareketOlusturDto { KasaId = kasaId, HareketTipi = tip, Tutar = tutar, HareketTarihi = tarih, Aciklama = aciklama },
            ct);

    public async Task<DovizCevrimDto> OlusturAsync(DovizCevrimOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Yon is not (DovizCevrimSabitleri.Alis or DovizCevrimSabitleri.Satis))
            throw new AurixValidationException("İşlem yönü Alış veya Satış olmalıdır.");
        if (dto.DovizTutar <= 0) throw new AurixValidationException("Döviz tutarı sıfırdan büyük olmalıdır.");
        if (dto.Kur <= 0) throw new AurixValidationException("Kur sıfırdan büyük olmalıdır.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");

        var tl = Math.Round(dto.DovizTutar * dto.Kur, 2, MidpointRounding.AwayFromZero);
        if (tl <= 0) throw new AurixValidationException("Hesaplanan TL tutarı sıfırdan büyük olmalıdır.");

        SubeYazmaDogrula(ctx.AktifSubeId);
        var dovizKasa = await _kasa.GetirAsync(dto.DovizKasaId, ct) ?? throw new AurixValidationException("Döviz kasası bulunamadı.");
        var tlKasa = await _kasa.GetirAsync(dto.TlKasaId, ct) ?? throw new AurixValidationException("TL kasası bulunamadı.");
        if (dovizKasa.ParaBirimi == KasaParaBirimleri.Try || !KasaParaBirimleri.GecerliMi(dovizKasa.ParaBirimi))
            throw new AurixBusinessException("Döviz kasası USD veya EUR olmalıdır.");
        if (tlKasa.ParaBirimi != KasaParaBirimleri.Try)
            throw new AurixBusinessException("TL kasası TRY para birimli olmalıdır.");

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, dovizKasa.ParaBirimi, tl, ct);
        var kayit = (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
        var not = $"Döviz {(dto.Yon == DovizCevrimSabitleri.Alis ? "alış" : "satış")} {kayit.CevrimNo} · kur {dto.Kur:0.####}";

        // Önce çıkış (bakiye yetersizse burada hata alınır), sonra giriş.
        var alis = dto.Yon == DovizCevrimSabitleri.Alis;
        var cikisKasa = alis ? dto.TlKasaId : dto.DovizKasaId;
        var cikisTutar = alis ? tl : dto.DovizTutar;
        var girisKasa = alis ? dto.DovizKasaId : dto.TlKasaId;
        var girisTutar = alis ? dto.DovizTutar : tl;

        try
        {
            await KasaHareketiAsync(cikisKasa, KasaHareketTipleri.KasaCikisi, cikisTutar, kayit.Tarih, not, ct);
        }
        catch
        {
            await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
            throw;
        }

        try
        {
            await KasaHareketiAsync(girisKasa, KasaHareketTipleri.KasaGirisi, girisTutar, kayit.Tarih, not, ct);
        }
        catch
        {
            await KasaHareketiAsync(cikisKasa, KasaHareketTipleri.KasaGirisi, cikisTutar, DateTime.Today, $"{not} (geri alma)", ct);
            await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
            throw;
        }

        return kayit;
    }

    public async Task<DovizCevrimDto> IptalEtAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var k = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Döviz işlemi bulunamadı.");
        SubeYazmaDogrula(k.SubeId);
        if (k.Durum != DovizCevrimSabitleri.Aktif) throw new AurixBusinessException("İşlem zaten iptal edilmiş.");

        var alis = k.Yon == DovizCevrimSabitleri.Alis;
        var not = $"Döviz işlemi {k.CevrimNo} iptali";
        // Ters yön: alıştaysa döviz kasasından çıkış (yetersizse hata), TL kasasına giriş.
        var cikisKasa = alis ? k.DovizKasaId : k.TlKasaId;
        var cikisTutar = alis ? k.DovizTutar : k.TlTutar;
        var girisKasa = alis ? k.TlKasaId : k.DovizKasaId;
        var girisTutar = alis ? k.TlTutar : k.DovizTutar;

        await KasaHareketiAsync(cikisKasa, KasaHareketTipleri.KasaCikisi, cikisTutar, DateTime.Today, not, ct);
        try
        {
            await KasaHareketiAsync(girisKasa, KasaHareketTipleri.KasaGirisi, girisTutar, DateTime.Today, not, ct);
        }
        catch
        {
            await KasaHareketiAsync(cikisKasa, KasaHareketTipleri.KasaGirisi, cikisTutar, DateTime.Today, $"{not} (geri alma)", ct);
            throw;
        }

        await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
