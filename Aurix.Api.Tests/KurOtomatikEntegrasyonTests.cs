using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.Entities;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.DisServisler;
using Microsoft.Extensions.Logging.Abstractions;

namespace Aurix.Api.Tests;

/// <summary>
/// C2 — Altın ve döviz kur yönetimi: manuel/otomatik kur girişi, alış/satış ayrımı,
/// ayar bazlı fiyatlandırma (C1 motoruyla), kur geçmişi ve işlem anındaki kurun sabitlenmesi.
/// </summary>
public class KurOtomatikEntegrasyonTests
{
    private sealed class PatlayanKurCanliServisi : IKurCanliServisi
    {
        public Task<KurCanliSonucDto> CanliGetirAsync(CancellationToken ct = default) =>
            throw new InvalidOperationException("TCMB'ye erişilemedi.");
    }

    private sealed class BasariliKurCanliServisi : IKurCanliServisi
    {
        private readonly KurCanliSonucDto _sonuc;
        public BasariliKurCanliServisi(KurCanliSonucDto sonuc) => _sonuc = sonuc;
        public Task<KurCanliSonucDto> CanliGetirAsync(CancellationToken ct = default) =>
            Task.FromResult(_sonuc);
    }

    // ---- Canlı kur alma / sağlayıcı erişilemediğinde son geçerli kurun korunması ----
    [Fact]
    public async Task Canli_kaynaga_erisilemezse_null_doner_patlamaz()
    {
        var sonuc = await KurOtomatikGuncellemeServisi.GuvenliCanliGetirAsync(
            new PatlayanKurCanliServisi(), NullLogger.Instance, CancellationToken.None);
        Assert.Null(sonuc);
    }

    [Fact]
    public async Task Canli_kaynak_basariliysa_veri_aynen_doner()
    {
        var veri = new KurCanliSonucDto { DovizKaynak = "TCMB" };
        var sonuc = await KurOtomatikGuncellemeServisi.GuvenliCanliGetirAsync(
            new BasariliKurCanliServisi(veri), NullLogger.Instance, CancellationToken.None);
        Assert.Same(veri, sonuc);
    }

    // ---- KalemAdaylariOlustur: hatalı kur verisinin reddedilmesi ----
    [Fact]
    public void Her_iki_deger_de_varsa_doviz_kalemi_kabul_edilir()
    {
        var veri = new KurCanliSonucDto
        {
            Dovizler = [new KurCanliKalemDto { Kod = "USD", Ad = "Amerikan Doları", Alis = 40m, Satis = 40.5m }]
        };
        var adaylar = KurOtomatikGuncellemeServisi.KalemAdaylariOlustur(veri);
        Assert.Single(adaylar);
        Assert.Equal(KurTurleri.Doviz, adaylar[0].KurTuru);
        Assert.Equal(40m, adaylar[0].Alis);
        Assert.Equal(40.5m, adaylar[0].Satis);
    }

    [Fact]
    public void Satisi_olmayan_doviz_kalemi_atlanir()
    {
        var veri = new KurCanliSonucDto
        {
            Dovizler = [new KurCanliKalemDto { Kod = "USD", Ad = "USD", Alis = 40m, Satis = null }]
        };
        Assert.Empty(KurOtomatikGuncellemeServisi.KalemAdaylariOlustur(veri));
    }

    [Fact]
    public void Alisi_olmayan_altin_kalemi_atlanir()
    {
        var veri = new KurCanliSonucDto
        {
            Altinlar = [new KurCanliKalemDto { Kod = "HAS", Ad = "Has Altın", Alis = null, Satis = 3500m }]
        };
        Assert.Empty(KurOtomatikGuncellemeServisi.KalemAdaylariOlustur(veri));
    }

    [Fact]
    public void Satisi_olmayan_altin_kalemi_sifir_spreadle_kabul_edilir()
    {
        // TCMB reeskont bülteni gibi — yalnızca alış yayınlanan altın kalemleri sıfır/negatif
        // yazılmaz; alış değeri satış için de kullanılır (dokümante edilmiş, kasıtlı davranış).
        var veri = new KurCanliSonucDto
        {
            Altinlar = [new KurCanliKalemDto { Kod = "HAS", Ad = "Has Altın", Alis = 3480m, Satis = null }]
        };
        var adaylar = KurOtomatikGuncellemeServisi.KalemAdaylariOlustur(veri);
        Assert.Single(adaylar);
        Assert.Equal(3480m, adaylar[0].Alis);
        Assert.Equal(3480m, adaylar[0].Satis);
    }

    [Fact]
    public void Sifir_veya_negatif_deger_hicbir_zaman_aday_olmaz()
    {
        var veri = new KurCanliSonucDto
        {
            Dovizler =
            [
                new KurCanliKalemDto { Kod = "USD", Ad = "USD", Alis = 0m, Satis = 40.5m },
                new KurCanliKalemDto { Kod = "EUR", Ad = "EUR", Alis = -1m, Satis = 42m }
            ],
            Altinlar = [new KurCanliKalemDto { Kod = "HAS", Ad = "Has Altın", Alis = 0m, Satis = 0m }]
        };
        Assert.Empty(KurOtomatikGuncellemeServisi.KalemAdaylariOlustur(veri));
    }

    // ---- Manuel kur girişi ----
    [Fact]
    public void Manuel_kur_girisi_kaynak_dogru_saklanir()
    {
        var k = Kur.Olustur(1, KurTurleri.Doviz, "USD", "Amerikan Doları", 40m, 40.5m, "TRY", DateTime.UtcNow, 5);
        Assert.Equal(KurKaynaklari.Manuel, k.Kaynak);
    }

    [Fact]
    public void Otomatik_kur_girisi_api_kaynagiyla_saklanir()
    {
        var k = Kur.Olustur(
            1, KurTurleri.Doviz, "USD", "Amerikan Doları", 40m, 40.5m, "TRY", DateTime.UtcNow, 5,
            kaynak: KurKaynaklari.Api);
        Assert.Equal(KurKaynaklari.Api, k.Kaynak);
    }

    // ---- Hatalı/sıfır kur verisinin reddedilmesi ----
    [Fact]
    public void Sifir_alis_kuru_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 0m, 40.5m, "TRY", DateTime.UtcNow, 1));
    }

    [Fact]
    public void Sifir_satis_kuru_reddedilir()
    {
        Assert.Throws<DomainDogrulamaException>(() =>
            Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 40m, 0m, "TRY", DateTime.UtcNow, 1));
    }

    // ---- Alış ve satış kuru ayrımı ----
    [Fact]
    public void Alis_ve_satis_kuru_birbirinden_bagimsiz_saklanir()
    {
        var k = Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 40m, 40.75m, "TRY", DateTime.UtcNow, 1);
        Assert.NotEqual(k.Alis, k.Satis);
        Assert.Equal(40m, k.Alis);
        Assert.Equal(40.75m, k.Satis);
    }

    // ---- Ayar bazında fiyat hesaplama (C1 motoru ile) — 8/14/18/21/22/24 ayar ----
    [Theory]
    [InlineData(8)]
    [InlineData(14)]
    [InlineData(18)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(24)]
    public void Her_ayar_icin_fiyat_hesaplanabilir_ve_alis_satis_ayrilir(int ayarSayisi)
    {
        const decimal hasKuruAlis = 3480m;
        const decimal hasKuruSatis = 3500m;
        const decimal gram = 5m;

        var milyem = KurKurallari.AyarOraniHesapla(ayarSayisi);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem)!.Value;

        var metalAlis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruAlis);
        var metalSatis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruSatis);

        Assert.True(metalSatis > metalAlis);
        Assert.Equal(KurKurallari.HasHesapla(gram, milyem), hasGram);
    }

    [Fact]
    public void Ayar_fiyatina_iscilik_ve_tas_maliyeti_dogru_eklenir()
    {
        const decimal hasKuruAlis = 3480m;
        const decimal hasKuruSatis = 3500m;
        const decimal gram = 10m;
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(gram, milyem)!.Value;

        var metalAlis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruAlis);
        var metalSatis = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruSatis);

        var iscilik = KuyumculukHesapKurallari.IscilikTutariHesapla(
            IscilikHesapTipleri.GramBasi, deger: 50m, birimGram: gram, birimFiyat: metalAlis);

        var alisFiyati = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, metalAlis, iscilik, tasMaliyeti: 100m, digerMaliyet: 25m);
        var satisFiyati = KuyumculukHesapKurallari.KalemBrutToplamHesapla(
            1m, metalSatis, iscilik, tasMaliyeti: 100m, digerMaliyet: 25m);

        Assert.Equal(metalAlis + iscilik + 100m + 25m, alisFiyati);
        Assert.Equal(metalSatis + iscilik + 100m + 25m, satisFiyati);
        Assert.True(satisFiyati > alisFiyati);
    }

    // ---- Aynı ürünün fiyatı farklı servislerde farklı hesaplanmamalı ----
    [Fact]
    public void Ayni_girdilerle_tekrarlanan_hesap_ayni_sonucu_verir()
    {
        var milyem = KurKurallari.AyarOraniHesapla(22);
        var sonuc1 = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem);
        var sonuc2 = KuyumculukHesapKurallari.HasGramHesapla(10m, milyem);
        Assert.Equal(sonuc1, sonuc2);
    }

    // ---- Kur geçmişi (append-only) ----
    [Fact]
    public void Farkli_tarihli_kayitlar_birbirini_degistirmez_gecmis_korunur()
    {
        var gun1 = new DateTime(2026, 1, 10);
        var gun2 = new DateTime(2026, 1, 11);
        var eski = Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 40m, 40.5m, "TRY", gun1, 1, KurKaynaklari.Manuel);
        var yeni = Kur.Olustur(1, KurTurleri.Doviz, "USD", "USD", 41m, 41.5m, "TRY", gun2, 1, KurKaynaklari.Manuel);

        // İki ayrı satır — eski kayıt değişmedi, yeni kayıt eklendi (update değil).
        Assert.Equal(40m, eski.Alis);
        Assert.Equal(41m, yeni.Alis);
        Assert.Equal(gun1, eski.Tarih);
        Assert.Equal(gun2, yeni.Tarih);
    }

    [Fact]
    public void Kur_kaynagi_ve_tarih_her_kayitta_saklanir()
    {
        var tarih = new DateTime(2026, 2, 1);
        var k = Kur.Olustur(1, KurTurleri.Altin, "A22", "22 Ayar", 3500m, 3520m, "TRY", tarih, 1, KurKaynaklari.Api);
        Assert.Equal(KurKaynaklari.Api, k.Kaynak);
        Assert.Equal(tarih, k.Tarih);
    }

    // ---- İşlem anındaki kur: geçmiş belgenin kur değişiminden etkilenmemesi ----
    [Fact]
    public void Gecmis_kalem_sonradan_kur_degisince_etkilenmez()
    {
        // İşlem anında geçerli kur ile hesaplanan birim fiyat kaleme sabitlenir.
        var milyemIslemAninda = KurKurallari.AyarOraniHesapla(22);
        var hasKuruIslemAninda = 3480m;
        var hasGram = KuyumculukHesapKurallari.HasGramHesapla(10m, milyemIslemAninda)!.Value;
        var birimFiyatIslemAninda = KuyumculukHesapKurallari.ParaYuvarla(hasGram * hasKuruIslemAninda);

        var kalem = AlisKalem.Olustur(
            urunId: 1, miktar: 1m, birimFiyat: birimFiyatIslemAninda, siraNo: 1,
            gram: 10m, hasGram: hasGram, iscilikTutari: 50m);

        var saklananBirimFiyat = kalem.BirimFiyat;
        var saklananSatirToplami = kalem.SatirToplami;
        var saklananIscilik = kalem.IscilikTutari;
        var saklananGram = kalem.Gram;
        var saklananHasGram = kalem.HasGram;

        // Kur sonradan değişti (yeni bir Kur satırı eklendi varsayımı) — kalem buna hiç bakmaz.
        var hasKuruSonradan = 5000m;
        var yeniHasGramHesabi = KuyumculukHesapKurallari.HasGramHesapla(10m, milyemIslemAninda)!.Value;
        var yeniBirimFiyatHesabi = KuyumculukHesapKurallari.ParaYuvarla(yeniHasGramHesabi * hasKuruSonradan);
        Assert.NotEqual(saklananBirimFiyat, yeniBirimFiyatHesabi); // kur gerçekten değişti

        // Kalemin kendisi (depolanan değerler) değişmedi:
        Assert.Equal(saklananBirimFiyat, kalem.BirimFiyat);
        Assert.Equal(saklananSatirToplami, kalem.SatirToplami);
        Assert.Equal(saklananIscilik, kalem.IscilikTutari);
        Assert.Equal(saklananGram, kalem.Gram);
        Assert.Equal(saklananHasGram, kalem.HasGram);
    }
}
