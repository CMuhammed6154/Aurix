using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface ICekSenetYonetimServisi
{
    Task<SayfalamaYanit<CekSenetDto>> ListeleAsync(
        string? durum, string? yon, string? arama, DateTime? vadeBitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default);
    Task<CekSenetDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<CekSenetDto> OlusturAsync(CekSenetOlusturDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<CekSenetDto>> TaksitPlaniOlusturAsync(CekSenetTaksitPlaniDto dto, CancellationToken ct = default);
    Task<CekSenetDto> DurumDegistirAsync(int id, CekSenetDurumDto dto, CancellationToken ct = default);
}

public interface ISiparisEmanetYonetimServisi
{
    Task<SayfalamaYanit<SiparisEmanetDto>> ListeleAsync(
        string? tur, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default);
    Task<SiparisEmanetDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<SiparisEmanetDto> OlusturAsync(SiparisEmanetOlusturDto dto, CancellationToken ct = default);
    Task<SiparisEmanetDto> DurumDegistirAsync(int id, SiparisEmanetDurumDto dto, CancellationToken ct = default);
}

public interface IStokSayimYonetimServisi
{
    Task<IReadOnlyList<StokSayimListeDto>> ListeleAsync(CancellationToken ct = default);
    Task<StokSayimDetayDto?> GetirAsync(int id, CancellationToken ct = default);
    Task<StokSayimDetayDto> OlusturAsync(StokSayimOlusturDto dto, CancellationToken ct = default);
    Task<StokSayimDetayDto> KalemleriKaydetAsync(int id, StokSayimKalemGuncelleDto dto, CancellationToken ct = default);
    Task<StokSayimDetayDto> DurumDegistirAsync(int id, string durum, CancellationToken ct = default);
}

/// <summary>Çek/Senet, Sipariş/Emanet ve Stok Sayımı servislerinin ortak bağlam yardımcıları.</summary>
public abstract class TakipServisTemeli
{
    private readonly IFirmaCalismaContextAccessor _ctx;
    private readonly IHttpContextAccessor _http;

    protected TakipServisTemeli(IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
    {
        _ctx = ctx;
        _http = http;
    }

    protected FirmaCalismaContext Baglam => _ctx.Gerekli();
    protected ClaimsPrincipal? Kullanici => _http.HttpContext?.User;

    protected IReadOnlyList<int> YetkiliSubeler()
    {
        var s = KimlikYardimcisi.SubeIdleriAl(Kullanici);
        return s.Count > 0 ? s : Array.Empty<int>();
    }

    protected void SubeYazmaDogrula(int subeId) =>
        AktifSubeYazmaKurallari.YazmaSubesiniDogrula(Baglam, Kullanici, subeId);

    protected static string ParaBirimiNormalize(string? pb) =>
        string.IsNullOrWhiteSpace(pb) ? "TRY" : pb.Trim().ToUpperInvariant();
}

public sealed class CekSenetYonetimServisi : TakipServisTemeli, ICekSenetYonetimServisi
{
    private readonly ICekSenetRepository _repo;
    private readonly ICariRepository _cariRepo;
    private readonly IKasaYonetimServisi _kasa;

    public CekSenetYonetimServisi(
        ICekSenetRepository repo,
        ICariRepository cariRepo,
        IKasaYonetimServisi kasa,
        IFirmaCalismaContextAccessor ctx,
        IHttpContextAccessor http) : base(ctx, http)
    {
        _repo = repo;
        _cariRepo = cariRepo;
        _kasa = kasa;
    }

    public async Task<SayfalamaYanit<CekSenetDto>> ListeleAsync(
        string? durum, string? yon, string? arama, DateTime? vadeBitis, int sayfa, int sayfaBoyutu,
        CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), durum, yon, arama, vadeBitis, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<CekSenetDto?> GetirAsync(int id, CancellationToken ct = default) =>
        _repo.GetirAsync(Baglam.FirmaId, id, ct);

    public async Task<CekSenetDto> OlusturAsync(CekSenetOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Tur is not (CekSenetSabitleri.Cek or CekSenetSabitleri.Senet))
            throw new AurixValidationException("Tür Çek veya Senet olmalıdır.");
        if (dto.Yon is not (CekSenetSabitleri.Alinan or CekSenetSabitleri.Verilen))
            throw new AurixValidationException("Yön Alınan veya Verilen olmalıdır.");
        if (dto.Tutar <= 0)
            throw new AurixValidationException("Tutar sıfırdan büyük olmalıdır.");
        if (dto.VadeTarihi == default)
            throw new AurixValidationException("Vade tarihi zorunludur.");
        if (dto.CariId is > 0 && await _cariRepo.GetirAsync(ctx.FirmaId, dto.CariId.Value, ct) is null)
            throw new AurixValidationException("Cari bulunamadı.");

        SubeYazmaDogrula(ctx.AktifSubeId);
        var id = await _repo.OlusturAsync(
            ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, ParaBirimiNormalize(dto.ParaBirimi), ct);
        return await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixBusinessException("Kayıt oluşturuldu ancak okunamadı.");
    }

    public async Task<IReadOnlyList<CekSenetDto>> TaksitPlaniOlusturAsync(
        CekSenetTaksitPlaniDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.TaksitSayisi is < 2 or > 60)
            throw new AurixValidationException("Taksit sayısı 2 ile 60 arasında olmalıdır.");
        if (dto.AralikAy is < 1 or > 12)
            throw new AurixValidationException("Taksit aralığı 1 ile 12 ay arasında olmalıdır.");
        if (dto.ToplamTutar <= 0)
            throw new AurixValidationException("Toplam tutar sıfırdan büyük olmalıdır.");
        if (dto.IlkVadeTarihi == default)
            throw new AurixValidationException("İlk vade tarihi zorunludur.");

        var taksitTutari = Math.Round(dto.ToplamTutar / dto.TaksitSayisi, 2, MidpointRounding.ToZero);
        if (taksitTutari <= 0)
            throw new AurixValidationException("Taksit tutarı çok küçük; taksit sayısını azaltın.");
        var sonTaksit = dto.ToplamTutar - taksitTutari * (dto.TaksitSayisi - 1);

        var onEk = dto.BelgeNoOnEki?.Trim();
        var plan = new List<CekSenetOlusturDto>(dto.TaksitSayisi);
        for (var i = 1; i <= dto.TaksitSayisi; i++)
        {
            var not = $"Taksit {i}/{dto.TaksitSayisi}";
            plan.Add(new CekSenetOlusturDto
            {
                Tur = dto.Tur,
                Yon = dto.Yon,
                BelgeNo = string.IsNullOrEmpty(onEk) ? null : $"{onEk}-{i:00}",
                CariId = dto.CariId,
                Tutar = i == dto.TaksitSayisi ? sonTaksit : taksitTutari,
                ParaBirimi = dto.ParaBirimi,
                DuzenlemeTarihi = dto.DuzenlemeTarihi,
                VadeTarihi = dto.IlkVadeTarihi.AddMonths((i - 1) * dto.AralikAy),
                BankaAdi = dto.BankaAdi,
                Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? not : $"{dto.Aciklama.Trim()} · {not}"
            });
        }

        var sonuc = new List<CekSenetDto>(plan.Count);
        foreach (var kalem in plan)
            sonuc.Add(await OlusturAsync(kalem, ct));
        return sonuc;
    }

    public async Task<CekSenetDto> DurumDegistirAsync(int id, CekSenetDurumDto dto, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixValidationException("Çek/senet bulunamadı.");
        SubeYazmaDogrula(kayit.SubeId);

        if (kayit.Durum != CekSenetSabitleri.Beklemede)
            throw new AurixBusinessException("Yalnızca bekleyen çek/senet durumu değiştirilebilir.");
        if (dto.Durum is not (CekSenetSabitleri.Tamamlandi or CekSenetSabitleri.Karsiliksiz or CekSenetSabitleri.Iptal))
            throw new AurixValidationException("Geçersiz durum.");

        if (dto.Durum == CekSenetSabitleri.Tamamlandi && dto.KasaId is > 0)
        {
            var kasa = await _kasa.GetirAsync(dto.KasaId.Value, ct)
                ?? throw new AurixValidationException("Kasa bulunamadı.");
            if (!string.Equals(kasa.ParaBirimi, kayit.ParaBirimi, StringComparison.OrdinalIgnoreCase))
                throw new AurixBusinessException("Kasa para birimi çek/senet para birimiyle aynı olmalıdır.");

            var alinan = kayit.Yon == CekSenetSabitleri.Alinan;
            var cariVar = kayit.CariId is > 0;
            var tip = alinan
                ? (cariVar ? "Tahsilat" : "KasaGirisi")
                : (cariVar ? "Odeme" : "KasaCikisi");
            await _kasa.HareketOlusturAsync(
                new KasaHareketOlusturDto
                {
                    KasaId = dto.KasaId.Value,
                    HareketTipi = tip,
                    Tutar = kayit.Tutar,
                    HareketTarihi = DateTime.Today,
                    CariId = cariVar ? kayit.CariId : null,
                    Aciklama = $"{kayit.Tur} {kayit.BelgeNo}".Trim()
                },
                ct);
        }

        await _repo.DurumGuncelleAsync(ctx.FirmaId, id, dto.Durum, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}

public sealed class SiparisEmanetYonetimServisi : TakipServisTemeli, ISiparisEmanetYonetimServisi
{
    private readonly ISiparisEmanetRepository _repo;
    private readonly ICariRepository _cariRepo;
    private readonly IKasaYonetimServisi _kasa;

    public SiparisEmanetYonetimServisi(
        ISiparisEmanetRepository repo,
        ICariRepository cariRepo,
        IKasaYonetimServisi kasa,
        IFirmaCalismaContextAccessor ctx,
        IHttpContextAccessor http) : base(ctx, http)
    {
        _repo = repo;
        _cariRepo = cariRepo;
        _kasa = kasa;
    }

    public async Task<SayfalamaYanit<SiparisEmanetDto>> ListeleAsync(
        string? tur, string? durum, string? arama, int sayfa, int sayfaBoyutu, CancellationToken ct = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var (liste, toplam) = await _repo.ListeleAsync(
            Baglam.FirmaId, YetkiliSubeler(), tur, durum, arama, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste, toplam, s, b);
    }

    public Task<SiparisEmanetDto?> GetirAsync(int id, CancellationToken ct = default) =>
        _repo.GetirAsync(Baglam.FirmaId, id, ct);

    public async Task<SiparisEmanetDto> OlusturAsync(SiparisEmanetOlusturDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var ctx = Baglam;
        if (dto.Tur is not (SiparisEmanetSabitleri.Siparis or SiparisEmanetSabitleri.Emanet))
            throw new AurixValidationException("Tür Sipariş veya Emanet olmalıdır.");
        if (dto.ToplamTutar < 0 || dto.Kapora < 0)
            throw new AurixValidationException("Tutarlar negatif olamaz.");
        if (dto.Kapora > dto.ToplamTutar)
            throw new AurixValidationException("Kapora toplam tutardan büyük olamaz.");
        if (string.IsNullOrWhiteSpace(dto.UrunAciklama))
            throw new AurixValidationException("Ürün / açıklama zorunludur.");
        if (await _cariRepo.GetirAsync(ctx.FirmaId, dto.CariId, ct) is null)
            throw new AurixValidationException("Cari bulunamadı.");

        SubeYazmaDogrula(ctx.AktifSubeId);
        var pb = ParaBirimiNormalize(dto.ParaBirimi);

        if (dto.Kapora > 0 && dto.KasaId is > 0)
        {
            var kasa = await _kasa.GetirAsync(dto.KasaId.Value, ct)
                ?? throw new AurixValidationException("Kasa bulunamadı.");
            if (!string.Equals(kasa.ParaBirimi, pb, StringComparison.OrdinalIgnoreCase))
                throw new AurixBusinessException("Kasa para birimi sipariş para birimiyle aynı olmalıdır.");
            await _kasa.HareketOlusturAsync(
                new KasaHareketOlusturDto
                {
                    KasaId = dto.KasaId.Value,
                    HareketTipi = "Tahsilat",
                    Tutar = dto.Kapora,
                    HareketTarihi = DateTime.Today,
                    CariId = dto.CariId,
                    Aciklama = $"{dto.Tur} kaporası: {dto.UrunAciklama}".Trim()
                },
                ct);
        }

        var id = await _repo.OlusturAsync(ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId, dto, pb, ct);
        return await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixBusinessException("Kayıt oluşturuldu ancak okunamadı.");
    }

    public async Task<SiparisEmanetDto> DurumDegistirAsync(
        int id, SiparisEmanetDurumDto dto, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var kayit = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixValidationException("Kayıt bulunamadı.");
        SubeYazmaDogrula(kayit.SubeId);
        if (kayit.Durum != SiparisEmanetSabitleri.Acik)
            throw new AurixBusinessException("Yalnızca açık kayıtların durumu değiştirilebilir.");
        if (dto.Durum is not (SiparisEmanetSabitleri.Teslim or SiparisEmanetSabitleri.Iptal))
            throw new AurixValidationException("Geçersiz durum.");

        await _repo.DurumGuncelleAsync(ctx.FirmaId, id, dto.Durum, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}

public sealed class StokSayimYonetimServisi : TakipServisTemeli, IStokSayimYonetimServisi
{
    private readonly IStokSayimRepository _repo;
    private readonly IStokYonetimServisi _stok;

    public StokSayimYonetimServisi(
        IStokSayimRepository repo,
        IStokYonetimServisi stok,
        IFirmaCalismaContextAccessor ctx,
        IHttpContextAccessor http) : base(ctx, http)
    {
        _repo = repo;
        _stok = stok;
    }

    public Task<IReadOnlyList<StokSayimListeDto>> ListeleAsync(CancellationToken ct = default) =>
        _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), ct);

    public Task<StokSayimDetayDto?> GetirAsync(int id, CancellationToken ct = default) =>
        _repo.GetirAsync(Baglam.FirmaId, id, ct);

    public async Task<StokSayimDetayDto> OlusturAsync(StokSayimOlusturDto dto, CancellationToken ct = default)
    {
        var ctx = Baglam;
        SubeYazmaDogrula(ctx.AktifSubeId);
        var id = await _repo.OlusturAsync(
            ctx.FirmaId, ctx.AktifSubeId, ctx.KullaniciId,
            dto.SayimTarihi ?? DateTime.Today, dto.Aciklama?.Trim() ?? string.Empty, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<StokSayimDetayDto> KalemleriKaydetAsync(
        int id, StokSayimKalemGuncelleDto dto, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var sayim = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixValidationException("Sayım bulunamadı.");
        SubeYazmaDogrula(sayim.Sayim.SubeId);
        if (sayim.Sayim.Durum != StokSayimSabitleri.Acik)
            throw new AurixBusinessException("Yalnızca açık sayım düzenlenebilir.");
        if (dto.Kalemler.Any(k => k.SayilanMiktar is < 0))
            throw new AurixValidationException("Sayılan miktar negatif olamaz.");

        await _repo.KalemleriGuncelleAsync(ctx.FirmaId, id, dto.Kalemler, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }

    public async Task<StokSayimDetayDto> DurumDegistirAsync(int id, string durum, CancellationToken ct = default)
    {
        var ctx = Baglam;
        var sayim = await _repo.GetirAsync(ctx.FirmaId, id, ct)
            ?? throw new AurixValidationException("Sayım bulunamadı.");
        SubeYazmaDogrula(sayim.Sayim.SubeId);
        if (sayim.Sayim.Durum != StokSayimSabitleri.Acik)
            throw new AurixBusinessException("Yalnızca açık sayımın durumu değiştirilebilir.");
        if (durum is not (StokSayimSabitleri.Tamamlandi or StokSayimSabitleri.Iptal))
            throw new AurixValidationException("Geçersiz durum.");

        if (durum == StokSayimSabitleri.Tamamlandi)
        {
            // Sayım farklarını stoğa yansıt: fazla → ManuelGiris, eksik → ManuelCikis.
            foreach (var k in sayim.Kalemler.Where(k => k.SayilanMiktar is not null && k.SayilanMiktar != k.SistemMiktari))
            {
                var fark = k.SayilanMiktar!.Value - k.SistemMiktari;
                await _stok.KaynakliHareketUygulaAsync(
                    sayim.Sayim.SubeId,
                    k.UrunId,
                    fark > 0 ? "ManuelGiris" : "ManuelCikis",
                    "StokSayim",
                    id,
                    Math.Abs(fark),
                    DateTime.Now,
                    aciklama: $"Stok sayımı #{id} farkı",
                    iptalToken: ct);
            }
        }

        await _repo.DurumGuncelleAsync(ctx.FirmaId, id, durum, ct);
        return (await _repo.GetirAsync(ctx.FirmaId, id, ct))!;
    }
}
