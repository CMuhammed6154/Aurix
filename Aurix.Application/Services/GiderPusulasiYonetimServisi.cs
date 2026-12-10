using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IGiderPusulasiYonetimServisi
{
    Task<SayfalamaYanit<GiderPusulasiDto>> ListeleAsync(
        string? durum, string? arama, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default);
    Task<GiderPusulasiDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<GiderPusulasiDto> OlusturAsync(GiderPusulasiOlusturDto dto, CancellationToken ct = default);
    Task<GiderPusulasiDto> IptalEtAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Gider pusulası: vergi mükellefi olmayan kişiden yapılan mal/hizmet alımı belgesi.
/// Net tutar = brüt − stopaj; kasa seçilirse net tutar kasadan ödeme olarak yazılır.
/// </summary>
public sealed class GiderPusulasiYonetimServisi : TakipServisTemeli, IGiderPusulasiYonetimServisi
{
    private readonly IGiderPusulasiRepository _repo;
    private readonly IKasaYonetimServisi _kasa;

    public GiderPusulasiYonetimServisi(
        IGiderPusulasiRepository repo,
        IKasaYonetimServisi kasa,
        IFirmaCalismaContextAccessor ctx,
        IHttpContextAccessor http) : base(ctx, http)
    {
        _repo = repo;
        _kasa = kasa;
    }

    public async Task<SayfalamaYanit<GiderPusulasiDto>> ListeleAsync(
        string? durum, string? arama, DateTime? baslangic, DateTime? bitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), durum, arama, baslangic, bitis, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<GiderPusulasiDto?> GetirAsync(int id, CancellationToken ct = default) =>
        _repo.GetirAsync(Baglam.FirmaId, id, ct);

    public async Task<GiderPusulasiDto> OlusturAsync(GiderPusulasiOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (string.IsNullOrWhiteSpace(dto.SahisAdi))
            throw new AurixValidationException("Ad soyad zorunludur.");
        var tc = dto.TcKimlikNo?.Trim() ?? string.Empty;
        if (tc.Length != 11 || !tc.All(char.IsDigit))
            throw new AurixValidationException("T.C. kimlik numarası 11 haneli olmalıdır.");
        if (string.IsNullOrWhiteSpace(dto.MalHizmet))
            throw new AurixValidationException("Mal/hizmet cinsi zorunludur.");
        if (dto.BrutTutar <= 0)
            throw new AurixValidationException("Brüt tutar sıfırdan büyük olmalıdır.");
        if (dto.StopajOrani is < 0 or > 100)
            throw new AurixValidationException("Stopaj oranı 0 ile 100 arasında olmalıdır.");

        var pb = ParaBirimiNormalize(dto.ParaBirimi);
        var stopaj = Math.Round(dto.BrutTutar * dto.StopajOrani / 100m, 2, MidpointRounding.AwayFromZero);
        var net = dto.BrutTutar - stopaj;

        SubeYazmaDogrula(ctx.AktifSubeId);

        if (dto.KasaId is > 0)
        {
            var kasa = await _kasa.GetirAsync(dto.KasaId.Value, ct)
                ?? throw new AurixValidationException("Kasa bulunamadı.");
            if (!string.Equals(kasa.ParaBirimi, pb, StringComparison.OrdinalIgnoreCase))
                throw new AurixBusinessException("Kasa para birimi belge para birimiyle aynı olmalıdır.");
        }

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, pb, stopaj, net, ct);
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixBusinessException("Gider pusulası oluşturuldu ancak okunamadı.");

        if (dto.KasaId is > 0)
        {
            await _kasa.HareketOlusturAsync(
                new KasaHareketOlusturDto
                {
                    KasaId = dto.KasaId.Value,
                    HareketTipi = "KasaCikisi",
                    Tutar = net,
                    HareketTarihi = kayit.Tarih,
                    Aciklama = $"Gider pusulası {kayit.BelgeNo} · {kayit.SahisAdi}"
                },
                ct);
        }

        return kayit;
    }

    public async Task<GiderPusulasiDto> IptalEtAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixValidationException("Gider pusulası bulunamadı.");
        SubeYazmaDogrula(kayit.SubeId);
        if (kayit.Durum != GiderPusulasiSabitleri.Aktif)
            throw new AurixBusinessException("Gider pusulası zaten iptal edilmiş.");

        await _repo.IptalEtAsync(ctx.FirmaId, id, ct);

        if (kayit.KasaId is > 0)
        {
            await _kasa.HareketOlusturAsync(
                new KasaHareketOlusturDto
                {
                    KasaId = kayit.KasaId.Value,
                    HareketTipi = "KasaGirisi",
                    Tutar = kayit.NetTutar,
                    HareketTarihi = DateTime.Today,
                    Aciklama = $"Gider pusulası {kayit.BelgeNo} iptali"
                },
                ct);
        }

        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
