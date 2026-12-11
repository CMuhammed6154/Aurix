using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IHavaleIstegiYonetimServisi
{
    Task<SayfalamaYanit<HavaleIstegiDto>> ListeleAsync(
        string? yon, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default);
    Task<HavaleIstegiDto> OlusturAsync(HavaleIstegiOlusturDto dto, CancellationToken ct = default);
    Task<HavaleIstegiDto> OnaylaAsync(int id, CancellationToken ct = default);
    Task<HavaleIstegiDto> ReddetAsync(int id, CancellationToken ct = default);
}

/// <summary>
/// Havale istekleri: istek bekleyen olarak açılır; onaylanınca banka hesabına hareket yazılır
/// (cari seçiliyse Tahsilat/Ödeme, değilse Gelen/Giden Havale), reddedilirse hareket oluşmaz.
/// </summary>
public sealed class HavaleIstegiYonetimServisi : TakipServisTemeli, IHavaleIstegiYonetimServisi
{
    private readonly IHavaleIstegiRepository _repo;
    private readonly IBankaYonetimServisi _banka;

    public HavaleIstegiYonetimServisi(
        IHavaleIstegiRepository repo, IBankaYonetimServisi banka, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http)
    {
        _repo = repo;
        _banka = banka;
    }

    public async Task<SayfalamaYanit<HavaleIstegiDto>> ListeleAsync(
        string? yon, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), yon, durum, arama, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public async Task<HavaleIstegiDto> OlusturAsync(HavaleIstegiOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Yon is not (HavaleIstegiSabitleri.Gelen or HavaleIstegiSabitleri.Giden))
            throw new AurixValidationException("Havale yönü Gelen veya Giden olmalıdır.");
        if (dto.BankaHesapId <= 0) throw new AurixValidationException("Banka hesabı seçilmelidir.");
        if (dto.Tutar <= 0) throw new AurixValidationException("Tutar sıfırdan büyük olmalıdır.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");
        if ((dto.GonderenAlici?.Length ?? 0) > 200) throw new AurixValidationException("Gönderen/alıcı en fazla 200 karakter olabilir.");

        SubeYazmaDogrula(ctx.AktifSubeId);
        _ = await _banka.GetirAsync(dto.BankaHesapId, ct) ?? throw new AurixValidationException("Banka hesabı bulunamadı.");

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<HavaleIstegiDto> OnaylaAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var k = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Havale isteği bulunamadı.");
        SubeYazmaDogrula(k.SubeId);
        if (k.Durum != HavaleIstegiSabitleri.Bekliyor) throw new AurixBusinessException("İstek zaten sonuçlandırılmış.");

        var gelen = k.Yon == HavaleIstegiSabitleri.Gelen;
        var cariVar = k.CariId is > 0;
        var tip = gelen
            ? (cariVar ? BankaHareketTipleri.Tahsilat : BankaHareketTipleri.GelenHavale)
            : (cariVar ? BankaHareketTipleri.Odeme : BankaHareketTipleri.GidenHavale);

        var hareket = await _banka.HareketOlusturAsync(
            new BankaHareketOlusturDto
            {
                BankaHesapId = k.BankaHesapId,
                HareketTipi = tip,
                Tutar = k.Tutar,
                HareketTarihi = DateTime.Today,
                CariId = cariVar ? k.CariId : null,
                Aciklama = $"Havale isteği {k.IstekNo}" + (string.IsNullOrWhiteSpace(k.GonderenAlici) ? "" : $" · {k.GonderenAlici}")
            },
            ct);

        var tamam = await _repo.SonuclandirAsync(ctx.FirmaId, id, ctx.KullaniciId, HavaleIstegiSabitleri.Onaylandi, hareket.Id, ct);
        if (!tamam) throw new AurixBusinessException("İstek başka bir kullanıcı tarafından sonuçlandırılmış; banka hareketini kontrol edin.");
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<HavaleIstegiDto> ReddetAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var k = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Havale isteği bulunamadı.");
        SubeYazmaDogrula(k.SubeId);
        if (k.Durum != HavaleIstegiSabitleri.Bekliyor) throw new AurixBusinessException("İstek zaten sonuçlandırılmış.");
        await _repo.SonuclandirAsync(ctx.FirmaId, id, ctx.KullaniciId, HavaleIstegiSabitleri.Reddedildi, null, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
