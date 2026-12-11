using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IKvkkYonetimServisi
{
    Task<SayfalamaYanit<KvkkOnayDto>> ListeleAsync(int? cariId, string? tur, string? durum, int sayfa, int sayfaBoyutu, CancellationToken ct = default);
    Task<IReadOnlyList<KvkkCariOzetDto>> CariOzetAsync(string? arama, int limit, CancellationToken ct = default);
    Task<KvkkOnayDto> OlusturAsync(KvkkOnayOlusturDto dto, CancellationToken ct = default);
    Task<KvkkOnayDto> GeriAlAsync(int id, CancellationToken ct = default);
}

/// <summary>KVKK onay kayıtları: aydınlatma metni, açık rıza ve ticari ileti izni; geri alma tarihle izlenir.</summary>
public sealed class KvkkYonetimServisi : TakipServisTemeli, IKvkkYonetimServisi
{
    private readonly IKvkkRepository _repo;
    private readonly ICariRepository _cariRepo;

    public KvkkYonetimServisi(IKvkkRepository repo, ICariRepository cariRepo, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http)
    {
        _repo = repo;
        _cariRepo = cariRepo;
    }

    public async Task<SayfalamaYanit<KvkkOnayDto>> ListeleAsync(
        int? cariId, string? tur, string? durum, int sayfa, int sayfaBoyutu, CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(Baglam.FirmaId, cariId, tur, durum, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<IReadOnlyList<KvkkCariOzetDto>> CariOzetAsync(string? arama, int limit, CancellationToken ct = default) =>
        _repo.CariOzetAsync(Baglam.FirmaId, arama, limit, ct);

    public async Task<KvkkOnayDto> OlusturAsync(KvkkOnayOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (!KvkkSabitleri.Turler.Contains(dto.Tur)) throw new AurixValidationException("Onay türü geçersiz.");
        if (!KvkkSabitleri.Kanallar.Contains(dto.Kanal)) throw new AurixValidationException("Onay kanalı geçersiz.");
        if (dto.OnayTarihi is not null && dto.OnayTarihi.Value.Date > DateTime.Today)
            throw new AurixValidationException("Onay tarihi gelecekte olamaz.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");
        _ = await _cariRepo.GetirAsync(ctx.FirmaId, dto.CariId, ct) ?? throw new AurixValidationException("Cari bulunamadı.");

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.KullaniciId, dto, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<KvkkOnayDto> GeriAlAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        _ = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Onay kaydı bulunamadı.");
        if (!await _repo.GeriAlAsync(ctx.FirmaId, id, ct)) throw new AurixBusinessException("Onay zaten geri alınmış.");
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
