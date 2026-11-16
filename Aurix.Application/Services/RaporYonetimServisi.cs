using System.Security.Claims;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Helpers;
using Aurix.Application.Interfaces;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IRaporYonetimServisi
{
    Task<RaporOzetDto> OzetGetirAsync(CancellationToken ct = default);
    Task<RaporBelgeSonucDto> SatisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<RaporBelgeSonucDto> AlisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<RaporKasaSonucDto> KasaRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporStokDurumSatirDto>> StokDurumAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporStokHareketSatirDto>> StokHareketAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporCariOzetSatirDto>> CariOzetAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporCariHareketSatirDto>> CariHareketAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<SayfalamaYanit<RaporUrunSatirDto>> UrunRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default);
    Task<(RaporTamirOzetDto Ozet, SayfalamaYanit<RaporTamirSatirDto> Liste)> TamirRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default);

    /// <summary>
    /// Verilen rapor türünü (satis|alis|kasa|stok-durum|stok-hareket|cari|cari-hareket|urun|tamir)
    /// mevcut filtrelerle CSV/XLSX/PDF olarak dışa aktarır. Sayfalama yoksay, filtrelerle eşleşen
    /// TÜM kayıtları (format başına üst sınıra kadar) kapsar.
    /// </summary>
    Task<RaporDisaAktarmaSonucDto> DisaAktarAsync(
        string tur, RaporFiltreDto filtre, string format, string firmaAdi, CancellationToken ct = default);
}

public sealed class RaporYonetimServisi : IRaporYonetimServisi
{
    private readonly IRaporRepository _repo;
    private readonly IFirmaCalismaContextAccessor _calismaContext;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IRaporDisaAktarmaServisi _disaAktarma;

    public RaporYonetimServisi(
        IRaporRepository repo,
        IFirmaCalismaContextAccessor calismaContext,
        IHttpContextAccessor httpContextAccessor,
        IRaporDisaAktarmaServisi disaAktarma)
    {
        _repo = repo;
        _calismaContext = calismaContext;
        _httpContextAccessor = httpContextAccessor;
        _disaAktarma = disaAktarma;
    }

    public async Task<RaporOzetDto> OzetGetirAsync(CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        var bugun = DateTime.UtcNow.Date;
        var (bas, bit) = RaporKurallari.DonemCoz("Bugun", null, null, bugun);
        var seriBas = bugun.AddDays(-6);
        return await _repo.OzetGetirAsync(ctx.FirmaId, yetkili, bas, bit, seriBas, ct);
    }

    public async Task<RaporBelgeSonucDto> SatisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, seri) = await _repo.SatisRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                filtre.Durum, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporBelgeSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukSeri = seri
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<RaporBelgeSonucDto> AlisRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, seri) = await _repo.AlisRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                filtre.Durum, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporBelgeSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukSeri = seri
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<RaporKasaSonucDto> KasaRaporuAsync(RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam, giris, cikis) = await _repo.KasaRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.KasaId, filtre.HareketTipi,
                filtre.CariId, filtre.ParaBirimi, b, (s - 1) * b, ct);
            return new RaporKasaSonucDto
            {
                Ozet = ozet,
                Liste = SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b),
                GunlukGiris = giris,
                GunlukCikis = cikis
            };
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporStokDurumSatirDto>> StokDurumAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var (liste, toplam) = await _repo.StokDurumAsync(
            ctx.FirmaId, yetkili, subeId, filtre.UrunId, b, (s - 1) * b, ct);
        return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
    }

    public async Task<SayfalamaYanit<RaporStokHareketSatirDto>> StokHareketAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.StokHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, filtre.HareketTipi,
                b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporCariOzetSatirDto>> CariOzetAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariOzetAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporCariHareketSatirDto>> CariHareketAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<SayfalamaYanit<RaporUrunSatirDto>> UrunRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (liste, toplam) = await _repo.UrunSatisAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, b, (s - 1) * b, ct);
            return SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    public async Task<(RaporTamirOzetDto Ozet, SayfalamaYanit<RaporTamirSatirDto> Liste)> TamirRaporuAsync(
        RaporFiltreDto filtre, CancellationToken ct = default)
    {
        var (ctx, yetkili, bas, bit, s, b, subeId) = Hazirla(filtre);
        try
        {
            var (ozet, liste, toplam) = await _repo.TamirRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.Durum,
                b, (s - 1) * b, ct);
            return (ozet, SayfalamaYardimcisi.Olustur(liste.ToList(), toplam, s, b));
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private (FirmaCalismaContext Ctx, IReadOnlyList<int> Yetkili, DateTime Bas, DateTime Bit, int Sayfa, int Boyut, int? SubeId)
        Hazirla(RaporFiltreDto filtre)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        try
        {
            var ctx = BaglamAl();
            var yetkili = YetkiliSubeleriAl();
            var (bas, bit) = RaporKurallari.DonemCoz(filtre.Donem, filtre.BaslangicTarihi, filtre.BitisTarihi);
            var (s, b) = SayfalamaYardimcisi.NormalizeEt(filtre.Sayfa, filtre.SayfaBoyutu);
            var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
            return (ctx, yetkili, bas, bit, s, b, subeId);
        }
        catch (DomainException ex)
        {
            // DonemCoz doğrulaması try dışında kalırsa API katmanına DomainException sızmasın.
            throw DomainHatayiCevir(ex);
        }
    }

    public async Task<RaporDisaAktarmaSonucDto> DisaAktarAsync(
        string tur, RaporFiltreDto filtre, string format, string firmaAdi, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        string f;
        try
        {
            f = RaporDisaAktarmaKurallari.FormatDogrula(format);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }

        var turNormalize = (tur ?? string.Empty).Trim().ToLowerInvariant();
        var ad = string.IsNullOrWhiteSpace(firmaAdi) ? "Firma" : firmaAdi;

        var tablo = turNormalize switch
        {
            "satis" => await BelgeTablosuOlusturAsync("Satış Raporu", satisMi: true, filtre, ad, f, ct),
            "alis" => await BelgeTablosuOlusturAsync("Alış Raporu", satisMi: false, filtre, ad, f, ct),
            "kasa" => await KasaTablosuOlusturAsync(filtre, ad, f, ct),
            "stok-durum" => await StokDurumTablosuOlusturAsync(filtre, ad, f, ct),
            "stok-hareket" => await StokHareketTablosuOlusturAsync(filtre, ad, f, ct),
            "cari" => await CariOzetTablosuOlusturAsync(filtre, ad, f, ct),
            "cari-hareket" => await CariHareketTablosuOlusturAsync(filtre, ad, f, ct),
            "urun" => await UrunTablosuOlusturAsync(filtre, ad, f, ct),
            "tamir" => await TamirTablosuOlusturAsync(filtre, ad, f, ct),
            _ => throw new AurixValidationException("Geçersiz rapor türü.")
        };

        var veri = _disaAktarma.Olustur(tablo, f);
        return new RaporDisaAktarmaSonucDto
        {
            Veri = veri,
            IcerikTipi = _disaAktarma.IcerikTipiAl(f),
            DosyaAdi = DosyaAdiOlustur(tablo.Baslik, f)
        };
    }

    private async Task<RaporTablosuDto> BelgeTablosuOlusturAsync(
        string baslik, bool satisMi, RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (_, liste, toplam, _) = satisMi
                ? await _repo.SatisRaporuAsync(
                    ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                    filtre.Durum, filtre.ParaBirimi, cap, 0, ct)
                : await _repo.AlisRaporuAsync(
                    ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.KullaniciId,
                    filtre.Durum, filtre.ParaBirimi, cap, 0, ct);

            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            var subeAdi = liste.FirstOrDefault(x => x.SubeAdi is not null)?.SubeAdi;
            var cariAdi = filtre.CariId is > 0 ? liste.FirstOrDefault(x => x.CariId == filtre.CariId)?.CariAdi : null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "BelgeNo", Baslik = "Belge No" },
                new() { Anahtar = "Tarih", Baslik = "Tarih", Tipi = RaporKolonTipi.Tarih },
                new() { Anahtar = "SubeAdi", Baslik = "Şube" },
                new() { Anahtar = "CariAdi", Baslik = "Cari" },
                new() { Anahtar = "KullaniciAdi", Baslik = "Kullanıcı" },
                new() { Anahtar = "GenelToplam", Baslik = "Genel Toplam", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "IndirimTutari", Baslik = "İndirim", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "ParaBirimi", Baslik = "Para Birimi" },
                new() { Anahtar = "Durum", Baslik = "Durum" }
            };
            var satirlar = liste.Select(x => Satir(
                ("BelgeNo", x.BelgeNo), ("Tarih", x.Tarih), ("SubeAdi", x.SubeAdi ?? "-"),
                ("CariAdi", x.CariAdi ?? "-"), ("KullaniciAdi", x.KullaniciAdi ?? "-"),
                ("GenelToplam", x.GenelToplam), ("IndirimTutari", x.IndirimTutari),
                ("ParaBirimi", x.ParaBirimi), ("Durum", x.Durum))).ToList();

            return TabloOlustur(baslik, firmaAdi, bas, bit, filtre, subeAdi, cariAdi, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> KasaTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (_, liste, toplam, _, _) = await _repo.KasaRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.KasaId, filtre.HareketTipi,
                filtre.CariId, filtre.ParaBirimi, cap, 0, ct);

            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            // RaporKasaHareketSatirDto şube adı taşımaz; filtre özetinde şube kimliği gösterilir.
            string? subeAdi = null;
            var cariAdi = filtre.CariId is > 0 ? liste.FirstOrDefault(x => x.CariId == filtre.CariId)?.CariAdi : null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "HareketTarihi", Baslik = "Tarih", Tipi = RaporKolonTipi.Tarih },
                new() { Anahtar = "KasaAdi", Baslik = "Kasa" },
                new() { Anahtar = "HareketTipi", Baslik = "Hareket Türü" },
                new() { Anahtar = "CariAdi", Baslik = "Cari" },
                new() { Anahtar = "Tutar", Baslik = "Tutar", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "OncekiBakiye", Baslik = "Önceki Bakiye", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "SonrakiBakiye", Baslik = "Sonraki Bakiye", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "KaynakTipi", Baslik = "Kaynak" },
                new() { Anahtar = "KullaniciAdi", Baslik = "Kullanıcı" },
                new() { Anahtar = "ParaBirimi", Baslik = "Para Birimi" }
            };
            var satirlar = liste.Select(x => Satir(
                ("HareketTarihi", x.HareketTarihi), ("KasaAdi", x.KasaAdi ?? "-"), ("HareketTipi", x.HareketTipi),
                ("CariAdi", x.CariAdi ?? "-"), ("Tutar", x.Tutar), ("OncekiBakiye", x.OncekiBakiye ?? 0m),
                ("SonrakiBakiye", x.SonrakiBakiye ?? 0m), ("KaynakTipi", x.KaynakTipi ?? "-"),
                ("KullaniciAdi", x.KullaniciAdi ?? "-"), ("ParaBirimi", x.ParaBirimi))).ToList();

            return TabloOlustur("Kasa Raporu", firmaAdi, bas, bit, filtre, subeAdi, cariAdi, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> StokDurumTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var ctx = BaglamAl();
        var yetkili = YetkiliSubeleriAl();
        var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (liste, toplam) = await _repo.StokDurumAsync(ctx.FirmaId, yetkili, subeId, filtre.UrunId, cap, 0, ct);
        RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

        var subeAdi = liste.FirstOrDefault()?.SubeAdi;
        var kolonlar = new List<RaporTablosuKolonu>
        {
            new() { Anahtar = "UrunNo", Baslik = "Ürün No" },
            new() { Anahtar = "UrunAdi", Baslik = "Ürün Adı" },
            new() { Anahtar = "SubeAdi", Baslik = "Şube" },
            new() { Anahtar = "Miktar", Baslik = "Miktar", Tipi = RaporKolonTipi.Ondalik },
            new() { Anahtar = "Gram", Baslik = "Gram", Tipi = RaporKolonTipi.Ondalik },
            new() { Anahtar = "HasGram", Baslik = "Has Gram", Tipi = RaporKolonTipi.Ondalik },
            new() { Anahtar = "AyarAd", Baslik = "Ayar" },
            new() { Anahtar = "BirimMaliyet", Baslik = "Birim Maliyet", Tipi = RaporKolonTipi.ParaBirimi },
            new() { Anahtar = "StokDegeri", Baslik = "Stok Değeri", Tipi = RaporKolonTipi.ParaBirimi }
        };
        var satirlar = liste.Select(x => Satir(
            ("UrunNo", x.UrunNo ?? "-"), ("UrunAdi", x.UrunAdi ?? "-"), ("SubeAdi", x.SubeAdi ?? "-"),
            ("Miktar", x.Miktar), ("Gram", x.Gram ?? 0m), ("HasGram", x.HasGram ?? 0m),
            ("AyarAd", x.AyarAd ?? "-"), ("BirimMaliyet", x.BirimMaliyet), ("StokDegeri", x.StokDegeri))).ToList();

        return TabloOlustur(
            "Stok Durum Raporu", firmaAdi, DateTime.UtcNow, DateTime.UtcNow, filtre, subeAdi, null, kolonlar, satirlar,
            tarihAraligiGoster: false);
    }

    private async Task<RaporTablosuDto> StokHareketTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (liste, toplam) = await _repo.StokHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, filtre.HareketTipi, cap, 0, ct);
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            var subeAdi = liste.FirstOrDefault()?.SubeAdi;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "HareketTarihi", Baslik = "Tarih", Tipi = RaporKolonTipi.Tarih },
                new() { Anahtar = "UrunNo", Baslik = "Ürün No" },
                new() { Anahtar = "UrunAdi", Baslik = "Ürün Adı" },
                new() { Anahtar = "SubeAdi", Baslik = "Şube" },
                new() { Anahtar = "HareketTipi", Baslik = "Hareket Türü" },
                new() { Anahtar = "Yon", Baslik = "Yön" },
                new() { Anahtar = "Miktar", Baslik = "Miktar", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Gram", Baslik = "Gram", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "KaynakTipi", Baslik = "Kaynak" }
            };
            var satirlar = liste.Select(x => Satir(
                ("HareketTarihi", x.HareketTarihi), ("UrunNo", x.UrunNo ?? "-"), ("UrunAdi", x.UrunAdi ?? "-"),
                ("SubeAdi", x.SubeAdi ?? "-"), ("HareketTipi", x.HareketTipi),
                ("Yon", x.GirisMi ? "Giriş" : "Çıkış"), ("Miktar", x.Miktar), ("Gram", x.Gram ?? 0m),
                ("KaynakTipi", x.KaynakTipi ?? "-"))).ToList();

            return TabloOlustur("Stok Hareket Raporu", firmaAdi, bas, bit, filtre, subeAdi, null, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> CariOzetTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariOzetAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, cap, 0, ct);
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            string? subeAdi = null;
            var cariAdi = filtre.CariId is > 0 ? liste.FirstOrDefault(x => x.CariId == filtre.CariId)?.CariAdi : null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "CariNo", Baslik = "Cari No" },
                new() { Anahtar = "CariAdi", Baslik = "Cari Adı" },
                new() { Anahtar = "Borc", Baslik = "Borç", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Alacak", Baslik = "Alacak", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Bakiye", Baslik = "Bakiye", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Tahsilat", Baslik = "Tahsilat", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Odeme", Baslik = "Ödeme", Tipi = RaporKolonTipi.Ondalik }
            };
            var satirlar = liste.Select(x => Satir(
                ("CariNo", x.CariNo ?? "-"), ("CariAdi", x.CariAdi ?? "-"), ("Borc", x.Borc),
                ("Alacak", x.Alacak), ("Bakiye", x.Bakiye), ("Tahsilat", x.Tahsilat),
                ("Odeme", x.Odeme))).ToList();

            return TabloOlustur("Cari Özet Raporu", firmaAdi, bas, bit, filtre, subeAdi, cariAdi, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> CariHareketTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (liste, toplam) = await _repo.CariHareketAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, cap, 0, ct);
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            var subeAdi = liste.FirstOrDefault()?.SubeAdi;
            var cariAdi = filtre.CariId is > 0 ? liste.FirstOrDefault(x => x.CariId == filtre.CariId)?.CariAdi : null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "HareketTarihi", Baslik = "Tarih", Tipi = RaporKolonTipi.Tarih },
                new() { Anahtar = "CariAdi", Baslik = "Cari" },
                new() { Anahtar = "HareketTipi", Baslik = "Hareket Türü" },
                new() { Anahtar = "Borc", Baslik = "Borç", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Alacak", Baslik = "Alacak", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "Bakiye", Baslik = "Bakiye", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "SubeAdi", Baslik = "Şube" }
            };
            var satirlar = liste.Select(x => Satir(
                ("HareketTarihi", x.HareketTarihi), ("CariAdi", x.CariAdi ?? "-"), ("HareketTipi", x.HareketTipi),
                ("Borc", x.Borc), ("Alacak", x.Alacak), ("Bakiye", x.Bakiye),
                ("SubeAdi", x.SubeAdi ?? "-"))).ToList();

            return TabloOlustur("Cari Hareket Raporu", firmaAdi, bas, bit, filtre, subeAdi, cariAdi, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> UrunTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (liste, toplam) = await _repo.UrunSatisAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.UrunId, cap, 0, ct);
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            string? subeAdi = null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "UrunNo", Baslik = "Ürün No" },
                new() { Anahtar = "UrunAdi", Baslik = "Ürün Adı" },
                new() { Anahtar = "SatisMiktari", Baslik = "Satış Miktarı", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "SatisToplami", Baslik = "Satış Toplamı", Tipi = RaporKolonTipi.Ondalik },
                new() { Anahtar = "SatisSayisi", Baslik = "Satış Sayısı", Tipi = RaporKolonTipi.Tamsayi },
                new() { Anahtar = "ToplamMaliyet", Baslik = "Maliyet", Tipi = RaporKolonTipi.ParaBirimi },
                new() { Anahtar = "BrutKar", Baslik = "Brüt Kâr", Tipi = RaporKolonTipi.ParaBirimi }
            };
            var satirlar = liste.Select(x => Satir(
                ("UrunNo", x.UrunNo ?? "-"), ("UrunAdi", x.UrunAdi ?? "-"), ("SatisMiktari", x.SatisMiktari),
                ("SatisToplami", x.SatisToplami), ("SatisSayisi", x.SatisSayisi),
                ("ToplamMaliyet", x.ToplamMaliyet), ("BrutKar", x.BrutKar))).ToList();

            return TabloOlustur("Ürün Satış Raporu", firmaAdi, bas, bit, filtre, subeAdi, null, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private async Task<RaporTablosuDto> TamirTablosuOlusturAsync(
        RaporFiltreDto filtre, string firmaAdi, string format, CancellationToken ct)
    {
        var cap = DisaAktarmaFormatlari.MaxSatirSayisi(format);
        var (ctx, yetkili, bas, bit, subeId) = HazirlaDisaAktarma(filtre);
        try
        {
            var (_, liste, toplam) = await _repo.TamirRaporuAsync(
                ctx.FirmaId, yetkili, bas, bit, subeId, filtre.CariId, filtre.Durum, cap, 0, ct);
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(toplam, format);

            var subeAdi = liste.FirstOrDefault()?.SubeAdi;
            var cariAdi = filtre.CariId is > 0 ? liste.FirstOrDefault(x => x.CariId == filtre.CariId)?.CariAdi : null;
            var kolonlar = new List<RaporTablosuKolonu>
            {
                new() { Anahtar = "TamirNo", Baslik = "Tamir No" },
                new() { Anahtar = "KabulTarihi", Baslik = "Kabul Tarihi", Tipi = RaporKolonTipi.Tarih },
                new() { Anahtar = "SubeAdi", Baslik = "Şube" },
                new() { Anahtar = "CariAdi", Baslik = "Cari" },
                new() { Anahtar = "Durum", Baslik = "Durum" },
                new() { Anahtar = "MusteriFiyati", Baslik = "Müşteri Fiyatı", Tipi = RaporKolonTipi.ParaBirimi }
            };
            var satirlar = liste.Select(x => Satir(
                ("TamirNo", x.TamirNo), ("KabulTarihi", x.KabulTarihi), ("SubeAdi", x.SubeAdi ?? "-"),
                ("CariAdi", x.CariAdi ?? "-"), ("Durum", x.Durum), ("MusteriFiyati", x.MusteriFiyati ?? 0m))).ToList();

            return TabloOlustur("Tamir Raporu", firmaAdi, bas, bit, filtre, subeAdi, cariAdi, kolonlar, satirlar);
        }
        catch (DomainException ex) { throw DomainHatayiCevir(ex); }
    }

    private static Dictionary<string, object?> Satir(params (string Anahtar, object? Deger)[] degerler)
    {
        var d = new Dictionary<string, object?>();
        foreach (var (anahtar, deger) in degerler) d[anahtar] = deger;
        return d;
    }

    private static RaporTablosuDto TabloOlustur(
        string baslik, string firmaAdi, DateTime bas, DateTime bit, RaporFiltreDto filtre,
        string? subeAdi, string? cariAdi, List<RaporTablosuKolonu> kolonlar,
        List<Dictionary<string, object?>> satirlar, bool tarihAraligiGoster = true)
    {
        var filtreOzetleri = new List<string>();
        if (tarihAraligiGoster)
        {
            filtreOzetleri.Add($"Tarih Aralığı: {bas:dd.MM.yyyy} - {bit:dd.MM.yyyy}");
        }
        if (filtre.SubeId is > 0) filtreOzetleri.Add($"Şube: {subeAdi ?? $"#{filtre.SubeId}"}");
        if (filtre.CariId is > 0) filtreOzetleri.Add($"Cari: {cariAdi ?? $"#{filtre.CariId}"}");
        if (filtre.UrunId is > 0) filtreOzetleri.Add($"Ürün: #{filtre.UrunId}");
        if (filtre.KasaId is > 0) filtreOzetleri.Add($"Kasa: #{filtre.KasaId}");
        if (!string.IsNullOrWhiteSpace(filtre.Durum)) filtreOzetleri.Add($"Durum: {filtre.Durum}");
        if (!string.IsNullOrWhiteSpace(filtre.ParaBirimi)) filtreOzetleri.Add($"Para Birimi: {filtre.ParaBirimi}");
        if (!string.IsNullOrWhiteSpace(filtre.HareketTipi)) filtreOzetleri.Add($"Hareket Tipi: {filtre.HareketTipi}");

        return new RaporTablosuDto
        {
            Baslik = baslik,
            FirmaAdi = firmaAdi,
            OlusturmaTarihi = DateTime.UtcNow,
            FiltreOzetleri = filtreOzetleri,
            Kolonlar = kolonlar,
            Satirlar = satirlar.Cast<IReadOnlyDictionary<string, object?>>().ToList()
        };
    }

    private static string DosyaAdiOlustur(string baslik, string format)
    {
        var temel = new string(baslik
            .ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : ' ')
            .ToArray())
            .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i").Replace("ö", "o")
            .Replace("ş", "s").Replace("ü", "u");
        var parcalar = temel.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kebap = string.Join('-', parcalar);
        if (string.IsNullOrWhiteSpace(kebap)) kebap = "rapor";
        return $"{kebap}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.{format}";
    }

    private (FirmaCalismaContext Ctx, IReadOnlyList<int> Yetkili, DateTime Bas, DateTime Bit, int? SubeId)
        HazirlaDisaAktarma(RaporFiltreDto filtre)
    {
        try
        {
            var ctx = BaglamAl();
            var yetkili = YetkiliSubeleriAl();
            var (bas, bit) = RaporKurallari.DonemCoz(filtre.Donem, filtre.BaslangicTarihi, filtre.BitisTarihi);
            var subeId = SubeFiltresiCoz(yetkili, filtre.SubeId);
            return (ctx, yetkili, bas, bit, subeId);
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();
    private ClaimsPrincipal? KullaniciAl() => _httpContextAccessor.HttpContext?.User;

    private IReadOnlyList<int> YetkiliSubeleriAl()
    {
        var yetkili = KimlikYardimcisi.SubeIdleriAl(KullaniciAl());
        return yetkili.Count > 0 ? yetkili : Array.Empty<int>();
    }

    private static int? SubeFiltresiCoz(IReadOnlyList<int> yetkili, int? subeId)
    {
        if (subeId is null or <= 0) return null;
        if (!yetkili.Contains(subeId.Value))
        {
            throw new AurixSubeException(HataKodlari.SubeYetki, "Seçilen şube için yetkiniz yok.", 403);
        }

        return subeId.Value;
    }

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };
}
