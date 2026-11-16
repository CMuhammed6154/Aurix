using System.Text;
using Aurix.Application.DTOs;
using Aurix.Domain.Exceptions;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using Aurix.Infrastructure.Export;

namespace Aurix.Api.Tests;

/// <summary>C-17: Rapor dışa aktarma (CSV/XLSX/PDF) domain kuralları ve üretim testleri.</summary>
public class RaporDisaAktarmaKurallariTests
{
    [Theory]
    [InlineData("csv")]
    [InlineData("CSV")]
    [InlineData("xlsx")]
    [InlineData("pdf")]
    [InlineData(null)]
    [InlineData("")]
    public void FormatDogrula_gecerli_veya_varsayilan_kabul_edilir(string? format)
    {
        var sonuc = RaporDisaAktarmaKurallari.FormatDogrula(format);
        Assert.Contains(sonuc, DisaAktarmaFormatlari.Tum);
    }

    [Theory]
    [InlineData("word")]
    [InlineData("exe")]
    [InlineData("xls")]
    public void FormatDogrula_gecersiz_reddedilir(string format)
    {
        Assert.Throws<DomainDogrulamaException>(() => RaporDisaAktarmaKurallari.FormatDogrula(format));
    }

    [Fact]
    public void SatirSayisiDogrula_sinir_altinda_hata_vermez()
    {
        RaporDisaAktarmaKurallari.SatirSayisiDogrula(100, DisaAktarmaFormatlari.Csv);
    }

    [Fact]
    public void SatirSayisiDogrula_sinir_ustunde_reddeder()
    {
        Assert.Throws<DomainKuralIhlaliException>(() =>
            RaporDisaAktarmaKurallari.SatirSayisiDogrula(20_001, DisaAktarmaFormatlari.Csv));
    }

    [Fact]
    public void Pdf_siniri_csv_sinirindan_daha_kucuktur()
    {
        Assert.True(
            DisaAktarmaFormatlari.MaxSatirSayisi(DisaAktarmaFormatlari.Pdf) <
            DisaAktarmaFormatlari.MaxSatirSayisi(DisaAktarmaFormatlari.Csv));
    }
}

public class RaporDisaAktarmaServisiTests
{
    private static RaporTablosuDto OrnekTablo() => new()
    {
        Baslik = "Satış Raporu",
        FirmaAdi = "Örnek Kuyumculuk A.Ş.",
        OlusturmaTarihi = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc),
        FiltreOzetleri = ["Tarih Aralığı: 01.01.2026 - 31.01.2026", "Şube: Merkez Şube"],
        Kolonlar =
        [
            new RaporTablosuKolonu { Anahtar = "Ad", Baslik = "Ürün Adı" },
            new RaporTablosuKolonu { Anahtar = "Tutar", Baslik = "Tutar", Tipi = RaporKolonTipi.ParaBirimi },
            new RaporTablosuKolonu { Anahtar = "Tarih", Baslik = "Tarih", Tipi = RaporKolonTipi.Tarih },
        ],
        Satirlar =
        [
            new Dictionary<string, object?>
            {
                ["Ad"] = "Alyans; 14 Ayar \"Özel\"",
                ["Tutar"] = 1234.5m,
                ["Tarih"] = new DateTime(2026, 1, 10, 9, 0, 0)
            },
            new Dictionary<string, object?>
            {
                ["Ad"] = "Çeyrek Altın",
                ["Tutar"] = 9999.99m,
                ["Tarih"] = new DateTime(2026, 1, 12, 14, 30, 0)
            }
        ]
    };

    [Fact]
    public void Csv_bom_ve_noktalivirgul_ile_uretilir()
    {
        var servis = new RaporDisaAktarmaServisi();
        var veri = servis.Olustur(OrnekTablo(), DisaAktarmaFormatlari.Csv);

        Assert.Equal(0xEF, veri[0]);
        Assert.Equal(0xBB, veri[1]);
        Assert.Equal(0xBF, veri[2]);

        var metin = Encoding.UTF8.GetString(veri);
        Assert.Contains("Ürün Adı;Tutar;Tarih", metin);
        // Noktalı virgül/çift tırnak içeren hücre tırnaklanıp kaçırılmalı (frontend ile aynı kural).
        Assert.Contains("\"Alyans; 14 Ayar \"\"Özel\"\"\"", metin);
        Assert.Contains("1.234,50", metin);
        Assert.Contains("10.01.2026", metin);
    }

    [Fact]
    public void Csv_bos_tablo_sadece_baslik_satiri_uretir()
    {
        var servis = new RaporDisaAktarmaServisi();
        var tablo = OrnekTablo();
        var bosTablo = new RaporTablosuDto
        {
            Baslik = tablo.Baslik,
            FirmaAdi = tablo.FirmaAdi,
            Kolonlar = tablo.Kolonlar,
            Satirlar = []
        };
        var veri = servis.Olustur(bosTablo, DisaAktarmaFormatlari.Csv);
        var metin = Encoding.UTF8.GetString(veri).TrimStart('﻿');
        Assert.Equal("Ürün Adı;Tutar;Tarih\n", metin);
    }

    [Fact]
    public void Xlsx_gecerli_zip_imzasiyla_uretilir()
    {
        var servis = new RaporDisaAktarmaServisi();
        var veri = servis.Olustur(OrnekTablo(), DisaAktarmaFormatlari.Xlsx);

        // XLSX bir ZIP paketidir: "PK" imzası ile başlar.
        Assert.Equal((byte)'P', veri[0]);
        Assert.Equal((byte)'K', veri[1]);
        Assert.True(veri.Length > 0);
    }

    [Fact]
    public void Pdf_gecerli_imzayla_uretilir()
    {
        var servis = new RaporDisaAktarmaServisi();
        var veri = servis.Olustur(OrnekTablo(), DisaAktarmaFormatlari.Pdf);

        var baslangic = Encoding.ASCII.GetString(veri, 0, 5);
        Assert.Equal("%PDF-", baslangic);
    }

    [Fact]
    public void IcerikTipiAl_format_bazinda_dogru_doner()
    {
        var servis = new RaporDisaAktarmaServisi();
        Assert.StartsWith("text/csv", servis.IcerikTipiAl(DisaAktarmaFormatlari.Csv));
        Assert.Contains("spreadsheetml", servis.IcerikTipiAl(DisaAktarmaFormatlari.Xlsx));
        Assert.Equal("application/pdf", servis.IcerikTipiAl(DisaAktarmaFormatlari.Pdf));
    }
}
