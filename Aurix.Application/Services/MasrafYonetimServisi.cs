using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IMasrafYonetimServisi
{
    Task<IReadOnlyList<MasrafKategorisiDto>> KategorileriListeleAsync(bool? aktifMi, CancellationToken ct = default);
    Task<MasrafKategorisiDto> KategoriOlusturAsync(MasrafKategorisiKaydetDto dto, CancellationToken ct = default);
    Task<MasrafKategorisiDto> KategoriGuncelleAsync(int id, MasrafKategorisiKaydetDto dto, CancellationToken ct = default);
    Task<SayfalamaYanit<MasrafDto>> ListeleAsync(
        string? durum, int? kategoriId, string? arama, DateTime? baslangic, DateTime? bitis,
        int sayfa, int sayfaBoyutu, CancellationToken ct = default);
    Task<IReadOnlyList<MasrafOzetDto>> OzetAsync(DateTime? baslangic, DateTime? bitis, CancellationToken ct = default);
    Task<MasrafDto> OlusturAsync(MasrafOlusturDto dto, CancellationToken ct = default);
    Task<MasrafDto> IptalEtAsync(int id, CancellationToken ct = default);
}

/// <summary>Masraf/gider kaydı. Kasa seçilirse tutar kasadan ödeme olarak yazılır; iptalde ters hareket atılır.</summary>
public sealed class MasrafYonetimServisi : TakipServisTemeli, IMasrafYonetimServisi
{
    private readonly IMasrafRepository _repo;
    private readonly IKasaYonetimServisi _kasa;

    public MasrafYonetimServisi(
        IMasrafRepository repo, IKasaYonetimServisi kasa, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http)
    {
        _repo = repo;
        _kasa = kasa;
    }

    public Task<IReadOnlyList<MasrafKategorisiDto>> KategorileriListeleAsync(bool? aktifMi, CancellationToken ct = default) =>
        _repo.KategorileriListeleAsync(Baglam.FirmaId, aktifMi, ct);

    private static void KategoriDogrula(MasrafKategorisiKaydetDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.Ad)) throw new AurixValidationException("Kategori adı zorunludur.");
        if (string.IsNullOrWhiteSpace(dto.Kod)) throw new AurixValidationException("Kategori kodu zorunludur.");
        if (dto.Ad.Trim().Length > 150) throw new AurixValidationException("Kategori adı en fazla 150 karakter olabilir.");
        if (dto.Kod.Trim().Length > 50) throw new AurixValidationException("Kategori kodu en fazla 50 karakter olabilir.");
    }

    public async Task<MasrafKategorisiDto> KategoriOlusturAsync(MasrafKategorisiKaydetDto dto, CancellationToken ct = default)
    {
        KategoriDogrula(dto);
        var firmaId = Baglam.FirmaId;
        if (await _repo.KategoriKodVarMiAsync(firmaId, dto.Kod.Trim(), null, ct))
            throw new AurixBusinessException("Bu kodla bir masraf kategorisi zaten var.");
        var id = await _repo.KategoriOlusturAsync(firmaId, dto, ct);
        return (await _repo.KategoriGetirAsync(firmaId, id, ct))!;
    }

    public async Task<MasrafKategorisiDto> KategoriGuncelleAsync(int id, MasrafKategorisiKaydetDto dto, CancellationToken ct = default)
    {
        KategoriDogrula(dto);
        var firmaId = Baglam.FirmaId;
        _ = await _repo.KategoriGetirAsync(firmaId, id, ct) ?? throw new AurixNotFoundException("Kategori bulunamadı.");
        if (await _repo.KategoriKodVarMiAsync(firmaId, dto.Kod.Trim(), id, ct))
            throw new AurixBusinessException("Bu kodla bir masraf kategorisi zaten var.");
        await _repo.KategoriGuncelleAsync(firmaId, id, dto, ct);
        return (await _repo.KategoriGetirAsync(firmaId, id, ct))!;
    }

    public async Task<SayfalamaYanit<MasrafDto>> ListeleAsync(
        string? durum, int? kategoriId, string? arama, DateTime? baslangic, DateTime? bitis,
        int sayfa, int sayfaBoyutu, CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), durum, kategoriId, arama, baslangic, bitis, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<IReadOnlyList<MasrafOzetDto>> OzetAsync(DateTime? baslangic, DateTime? bitis, CancellationToken ct = default) =>
        _repo.OzetAsync(Baglam.FirmaId, YetkiliSubeler(), baslangic, bitis, ct);

    public async Task<MasrafDto> OlusturAsync(MasrafOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Tutar <= 0) throw new AurixValidationException("Tutar sıfırdan büyük olmalıdır.");
        if ((dto.Aciklama?.Length ?? 0) > 500) throw new AurixValidationException("Açıklama en fazla 500 karakter olabilir.");
        var kategori = await _repo.KategoriGetirAsync(ctx.FirmaId, dto.MasrafKategorisiId, ct)
            ?? throw new AurixValidationException("Masraf kategorisi bulunamadı.");
        if (!kategori.AktifMi) throw new AurixBusinessException("Pasif kategori ile masraf girilemez.");

        var pb = ParaBirimiNormalize(dto.ParaBirimi);
        SubeYazmaDogrula(ctx.AktifSubeId);

        if (dto.KasaId is > 0)
        {
            var kasa = await _kasa.GetirAsync(dto.KasaId.Value, ct) ?? throw new AurixValidationException("Kasa bulunamadı.");
            if (!string.Equals(kasa.ParaBirimi, pb, StringComparison.OrdinalIgnoreCase))
                throw new AurixBusinessException("Kasa para birimi masraf para birimiyle aynı olmalıdır.");
        }

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, pb, ct);
        var kayit = (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;

        if (dto.KasaId is > 0)
        {
            try
            {
                await _kasa.HareketOlusturAsync(
                    new KasaHareketOlusturDto
                    {
                        KasaId = dto.KasaId.Value,
                        HareketTipi = "KasaCikisi",
                        Tutar = dto.Tutar,
                        HareketTarihi = kayit.Tarih,
                        Aciklama = $"Masraf {kayit.MasrafNo} · {kategori.Ad}"
                    },
                    ct);
            }
            catch
            {
                await _repo.IptalEtAsync(ctx.FirmaId, id, ct); // kasa yazılamadıysa masraf kaydı geçersiz kalmasın
                throw;
            }
        }

        return kayit;
    }

    public async Task<MasrafDto> IptalEtAsync(int id, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, ct) ?? throw new AurixNotFoundException("Masraf bulunamadı.");
        SubeYazmaDogrula(kayit.SubeId);
        if (kayit.Durum != MasrafSabitleri.Aktif) throw new AurixBusinessException("Masraf zaten iptal edilmiş.");

        if (kayit.KasaId is > 0)
        {
            await _kasa.HareketOlusturAsync(
                new KasaHareketOlusturDto
                {
                    KasaId = kayit.KasaId.Value,
                    HareketTipi = "KasaGirisi",
                    Tutar = kayit.Tutar,
                    HareketTarihi = DateTime.Today,
                    Aciklama = $"Masraf {kayit.MasrafNo} iptali"
                },
                ct);
        }

        await _repo.IptalEtAsync(ctx.FirmaId, id, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
