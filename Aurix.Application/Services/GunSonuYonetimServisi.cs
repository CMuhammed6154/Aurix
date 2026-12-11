using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IGunSonuYonetimServisi
{
    Task<IReadOnlyList<GunSonuKasaDto>> OnizlemeAsync(DateTime tarih, CancellationToken ct = default);
    Task<GunSonuDto> KapatAsync(GunSonuKaydetDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<GunSonuDto>> ListeleAsync(DateTime? baslangic, DateTime? bitis, int limit, CancellationToken ct = default);
    Task<GunSonuDto?> GetirAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Gün sonu: aktif şubenin kasaları için gün hareket özeti ve sayım. Sistem rakamları sunucuda hesaplanır;
/// kullanıcı yalnızca sayılan tutarı girer, fark kaydedilir. Aynı şube/gün bir kez kapatılabilir.
/// </summary>
public sealed class GunSonuYonetimServisi : TakipServisTemeli, IGunSonuYonetimServisi
{
    private readonly IGunSonuRepository _repo;

    public GunSonuYonetimServisi(IGunSonuRepository repo, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http) => _repo = repo;

    public Task<IReadOnlyList<GunSonuKasaDto>> OnizlemeAsync(DateTime tarih, CancellationToken ct = default) =>
        _repo.OnizlemeAsync(Baglam.FirmaId, Baglam.AktifSubeId, tarih, ct);

    public async Task<GunSonuDto> KapatAsync(GunSonuKaydetDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Tarih.Date > DateTime.Today) throw new AurixValidationException("Gelecek tarih için gün sonu alınamaz.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");
        SubeYazmaDogrula(ctx.AktifSubeId);

        if (await _repo.VarMiAsync(ctx.FirmaId, ctx.AktifSubeId, dto.Tarih, ct))
            throw new AurixBusinessException("Bu şube için seçilen günün gün sonu zaten alınmış.");

        var onizleme = await _repo.OnizlemeAsync(ctx.FirmaId, ctx.AktifSubeId, dto.Tarih, ct);
        if (onizleme.Count == 0) throw new AurixBusinessException("Şubede aktif kasa bulunmuyor.");

        var girilen = (dto.Satirlar ?? new()).GroupBy(s => s.KasaId).ToDictionary(g => g.Key, g => g.Last().SayilanTutar);
        foreach (var k in onizleme)
        {
            if (!girilen.TryGetValue(k.KasaId, out var sayilan))
                throw new AurixValidationException($"“{k.KasaAdi}” kasası için sayılan tutar girilmelidir.");
            if (sayilan < 0) throw new AurixValidationException("Sayılan tutar negatif olamaz.");
            k.SayilanTutar = sayilan;
            k.Fark = sayilan - k.SistemBakiye;
        }

        var id = await _repo.KaydetAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto.Tarih, dto.Aciklama?.Trim() ?? string.Empty, onizleme, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<IReadOnlyList<GunSonuDto>> ListeleAsync(DateTime? baslangic, DateTime? bitis, int limit, CancellationToken ct = default) =>
        await _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), baslangic, bitis, limit, ct);

    public Task<GunSonuDto?> GetirAsync(int id, CancellationToken ct = default) => _repo.GetirAsync(Baglam.FirmaId, id, ct);
}
