using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;

namespace Aurix.Application.Services;

/// <summary>
/// C7 §6-7 — merkezi, test edilebilir fiyat belirleme servisi. Hangi kaynağın (manuel / müşteri+
/// ürün özel / müşteri fiyat listesi / şube fiyat listesi / firma varsayılanı / C3 standart)
/// kullanılacağına <see cref="FiyatBelirlemeKurallari"/> karar verir; bu servis sadece adayları
/// toplar (DB erişimi) ve gerçek sayısal hesaplamayı her zaman merkezi motora
/// (<see cref="IUrunFiyatlandirmaServisi"/> → <see cref="KuyumculukHesapKurallari"/>) devreder.
/// Yalnızca YENİ kalem girişinde kullanılır; C6 ile kaydedilmiş geçmiş belge kalemleri bu
/// servisten asla geçmez (sunucu tarafında yalnızca bu akış üzerinden çağrılır).
/// </summary>
public interface IFiyatBelirlemeServisi
{
    Task<FiyatSonucDto> FiyatiBelirleAsync(FiyatBelirleIstekDto istek, CancellationToken iptalToken = default);
}

public sealed class FiyatBelirlemeServisi : IFiyatBelirlemeServisi
{
    private readonly IUrunRepository _urunRepository;
    private readonly ICariRepository _cariRepository;
    private readonly IFiyatListesiRepository _fiyatListesiRepository;
    private readonly IUrunFiyatlandirmaServisi _urunFiyatlandirmaServisi;
    private readonly IFirmaCalismaContextAccessor _calismaContext;

    public FiyatBelirlemeServisi(
        IUrunRepository urunRepository,
        ICariRepository cariRepository,
        IFiyatListesiRepository fiyatListesiRepository,
        IUrunFiyatlandirmaServisi urunFiyatlandirmaServisi,
        IFirmaCalismaContextAccessor calismaContext)
    {
        _urunRepository = urunRepository;
        _cariRepository = cariRepository;
        _fiyatListesiRepository = fiyatListesiRepository;
        _urunFiyatlandirmaServisi = urunFiyatlandirmaServisi;
        _calismaContext = calismaContext;
    }

    public async Task<FiyatSonucDto> FiyatiBelirleAsync(
        FiyatBelirleIstekDto istek, CancellationToken iptalToken = default)
    {
        ArgumentNullException.ThrowIfNull(istek);
        var ctx = BaglamAl();

        try
        {
            var urun = await _urunRepository.GetirAsync(ctx.FirmaId, istek.UrunId, iptalToken)
                ?? throw new AurixValidationException("Ürün bulunamadı.");

            var simdi = DateTime.UtcNow;
            var adaylar = new List<FiyatAdayi>
            {
                new(FiyatKaynaklari.Manuel, istek.ManuelFiyat)
            };

            Cari? cari = null;
            if (istek.CariId is > 0)
            {
                cari = await _cariRepository.GetirAsync(ctx.FirmaId, istek.CariId.Value, iptalToken);
            }

            int? kazananFiyatListesiId = null;
            string? kazananFiyatListesiAdi = null;

            // Öncelik sırasına göre kademeli değerlendirme — bir üst kademe geçerli bir fiyat
            // üretirse alt kademeler için pahalı hesaplamalar (her biri ayar/milyem + kur sorgusu
            // gerektirir) hiç çalıştırılmaz (C8 §7 — gereksiz tekrar hesaplama önlenir).
            if (istek.ManuelFiyat is null)
            {
                var bulunduMu = false;

                // 2) Müşteriye + ürüne özel fiyat.
                if (cari?.FiyatListesiId is > 0)
                {
                    var ozel = await _fiyatListesiRepository.UrunOzelGetirAsync(
                        ctx.FirmaId, cari.FiyatListesiId.Value, urun.Id, iptalToken);
                    if (ozel is not null && ozel.AktifMi && ozel.GecerliMi(simdi) && ozel.YontemVeDeger() is { } yd)
                    {
                        var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                            urun.Id, yd.Yontem, yd.Deger, ozel.IscilikTutari, iptalToken);
                        adaylar.Add(new FiyatAdayi(FiyatKaynaklari.MusteriUrunOzel, hesap.SatisFiyati));
                        bulunduMu = true;
                    }
                }

                // 3) Müşteriye atanmış fiyat listesi.
                if (!bulunduMu && cari?.FiyatListesiId is > 0)
                {
                    var fl = await _fiyatListesiRepository.GetirAsync(ctx.FirmaId, cari.FiyatListesiId.Value, iptalToken);
                    if (fl is not null && fl.AktifMi && fl.GecerliMi(simdi) &&
                        FiyatListesiYontemleri.OtomatikHesaplanabilirMi(fl.FiyatlandirmaYontemi))
                    {
                        var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                            urun.Id, fl.FiyatlandirmaYontemi, fl.FiyatlandirmaDegeri, null, iptalToken);
                        adaylar.Add(new FiyatAdayi(FiyatKaynaklari.MusteriFiyatListesi, hesap.SatisFiyati));
                        kazananFiyatListesiId = fl.Id;
                        kazananFiyatListesiAdi = fl.Ad;
                        bulunduMu = true;
                    }
                }

                // 4) Şubeye atanmış fiyat listesi.
                if (!bulunduMu && istek.SubeId is > 0)
                {
                    var subeFlId = await _fiyatListesiRepository.SubeFiyatListesiIdGetirAsync(
                        ctx.FirmaId, istek.SubeId.Value, iptalToken);
                    if (subeFlId is > 0)
                    {
                        var fl = await _fiyatListesiRepository.GetirAsync(ctx.FirmaId, subeFlId.Value, iptalToken);
                        if (fl is not null && fl.AktifMi && fl.GecerliMi(simdi) &&
                            FiyatListesiYontemleri.OtomatikHesaplanabilirMi(fl.FiyatlandirmaYontemi))
                        {
                            var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                                urun.Id, fl.FiyatlandirmaYontemi, fl.FiyatlandirmaDegeri, null, iptalToken);
                            adaylar.Add(new FiyatAdayi(FiyatKaynaklari.SubeFiyatListesi, hesap.SatisFiyati));
                            bulunduMu = true;
                        }
                    }
                }

                // 5) Firma varsayılan fiyat listesi.
                if (!bulunduMu)
                {
                    var varsayilan = await _fiyatListesiRepository.VarsayilanGetirAsync(ctx.FirmaId, iptalToken);
                    if (varsayilan is not null && varsayilan.AktifMi && varsayilan.GecerliMi(simdi) &&
                        FiyatListesiYontemleri.OtomatikHesaplanabilirMi(varsayilan.FiyatlandirmaYontemi))
                    {
                        var hesap = await _urunFiyatlandirmaServisi.HesaplaOzelAsync(
                            urun.Id, varsayilan.FiyatlandirmaYontemi, varsayilan.FiyatlandirmaDegeri, null, iptalToken);
                        adaylar.Add(new FiyatAdayi(FiyatKaynaklari.FirmaVarsayilanFiyatListesi, hesap.SatisFiyati));
                        bulunduMu = true;
                    }
                }

                // 6) C3 standart ürün fiyatlandırması — üst kademelerden hiçbiri geçerli değilse
                // güvenli taban olarak her zaman hesaplanır.
                if (!bulunduMu)
                {
                    var standart = await _urunFiyatlandirmaServisi.HesaplaAsync(urun.Id, iptalToken);
                    adaylar.Add(new FiyatAdayi(FiyatKaynaklari.StandartFiyatlandirma, standart.SatisFiyati));
                }
            }

            var secilen = FiyatBelirlemeKurallari.Sec(adaylar);
            var indirimOncesi = secilen.Fiyat!.Value;
            var indirimUygulanabilirMi = FiyatBelirlemeKurallari.IndirimUygulanabilirMi(secilen.Kaynak);
            var nihaiFiyat = FiyatBelirlemeKurallari.IndirimUygula(indirimOncesi, cari?.OzelIndirimOrani, secilen.Kaynak);

            if (secilen.Kaynak != FiyatKaynaklari.MusteriFiyatListesi)
            {
                kazananFiyatListesiId = null;
                kazananFiyatListesiAdi = null;
            }

            return new FiyatSonucDto
            {
                UrunId = urun.Id,
                Fiyat = nihaiFiyat,
                IndirimOncesiFiyat = indirimOncesi,
                Kaynak = secilen.Kaynak,
                KaynakEtiketi = KaynakEtiketiAl(secilen.Kaynak),
                FiyatListesiId = kazananFiyatListesiId,
                FiyatListesiAdi = kazananFiyatListesiAdi,
                UygulananIndirimOrani = indirimUygulanabilirMi ? cari?.OzelIndirimOrani : null
            };
        }
        catch (DomainException ex)
        {
            throw DomainHatayiCevir(ex);
        }
    }

    private static string KaynakEtiketiAl(string kaynak) => kaynak switch
    {
        FiyatKaynaklari.Manuel => "Manuel fiyat",
        FiyatKaynaklari.MusteriUrunOzel => "Müşteriye özel ürün fiyatı",
        FiyatKaynaklari.MusteriFiyatListesi => "Müşteri fiyat listesi",
        FiyatKaynaklari.SubeFiyatListesi => "Şube fiyat listesi",
        FiyatKaynaklari.FirmaVarsayilanFiyatListesi => "Firma varsayılan fiyat listesi",
        FiyatKaynaklari.StandartFiyatlandirma => "Standart ürün fiyatlandırması",
        _ => kaynak
    };

    private FirmaCalismaContext BaglamAl() => _calismaContext.Gerekli();

    private static Exception DomainHatayiCevir(DomainException ex) =>
        ex switch
        {
            DomainDogrulamaException => new AurixValidationException(ex.Message),
            DomainKuralIhlaliException => new AurixBusinessException(ex.Message, HataKodlari.Business),
            _ => new AurixBusinessException(ex.Message)
        };
}
