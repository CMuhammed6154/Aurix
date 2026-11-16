using System.Globalization;
using System.Text;
using Aurix.Application.DTOs;
using Aurix.Application.Interfaces;
using Aurix.Domain.Rules;
using Aurix.Domain.ValueObjects;
using MiniExcelLibs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Aurix.Infrastructure.Export;

/// <summary>
/// Format bağımsız <see cref="RaporTablosuDto"/> modelinden CSV/XLSX/PDF üretir.
/// Türkçe ondalık/tarih biçimlendirmesi sunucu kültüründen bağımsız olarak sabit "tr-TR" ile yapılır.
/// </summary>
public sealed class RaporDisaAktarmaServisi : IRaporDisaAktarmaServisi
{
    private static readonly CultureInfo TrKultur = CultureInfo.GetCultureInfo("tr-TR");

    static RaporDisaAktarmaServisi()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public string IcerikTipiAl(string format) => RaporDisaAktarmaKurallari.FormatDogrula(format) switch
    {
        DisaAktarmaFormatlari.Xlsx => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        DisaAktarmaFormatlari.Pdf => "application/pdf",
        _ => "text/csv; charset=utf-8"
    };

    public byte[] Olustur(RaporTablosuDto tablo, string format)
    {
        var f = RaporDisaAktarmaKurallari.FormatDogrula(format);
        return f switch
        {
            DisaAktarmaFormatlari.Xlsx => XlsxOlustur(tablo),
            DisaAktarmaFormatlari.Pdf => PdfOlustur(tablo),
            _ => CsvOlustur(tablo)
        };
    }

    // ---- CSV (frontend RaporService.ts csvIndir ile aynı kaçış/ayraç kuralı — geriye uyumluluk) ----

    private static byte[] CsvOlustur(RaporTablosuDto tablo)
    {
        using var ms = new MemoryStream();
        // BOM: Türkçe karakterlerin Excel'de doğru görüntülenmesi için (frontend ile aynı).
        ms.Write(Encoding.UTF8.GetPreamble());
        using var yazici = new StreamWriter(ms, new UTF8Encoding(false), leaveOpen: true);

        yazici.Write(string.Join(';', tablo.Kolonlar.Select(k => CsvKacis(k.Baslik))));
        yazici.Write('\n');

        foreach (var satir in tablo.Satirlar)
        {
            var hucreler = tablo.Kolonlar.Select(k =>
                CsvKacis(DegerMetne(satir.GetValueOrDefault(k.Anahtar), k.Tipi)));
            yazici.Write(string.Join(';', hucreler));
            yazici.Write('\n');
        }

        yazici.Flush();
        return ms.ToArray();
    }

    private static string CsvKacis(string deger)
    {
        if (deger.Contains(';') || deger.Contains('"') || deger.Contains('\n'))
        {
            return $"\"{deger.Replace("\"", "\"\"")}\"";
        }

        return deger;
    }

    // ---- XLSX (MiniExcel — düşük bellekli akış tabanlı yazım) ----

    private static byte[] XlsxOlustur(RaporTablosuDto tablo)
    {
        using var ms = new MemoryStream();

        var bilgiSatirlari = new List<Dictionary<string, object?>>
        {
            new() { ["Alan"] = "Rapor", ["Değer"] = tablo.Baslik },
            new() { ["Alan"] = "Firma", ["Değer"] = tablo.FirmaAdi },
            new() { ["Alan"] = "Oluşturma Tarihi", ["Değer"] = tablo.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm", TrKultur) },
        };
        foreach (var ozet in tablo.FiltreOzetleri)
        {
            bilgiSatirlari.Add(new Dictionary<string, object?> { ["Alan"] = "Filtre", ["Değer"] = ozet });
        }

        var veriSatirlari = tablo.Satirlar.Select(satir =>
        {
            var d = new Dictionary<string, object?>();
            foreach (var kolon in tablo.Kolonlar)
            {
                var deger = satir.GetValueOrDefault(kolon.Anahtar);
                d[kolon.Baslik] = kolon.Tipi switch
                {
                    RaporKolonTipi.ParaBirimi => DegerMetne(deger, kolon.Tipi),
                    _ => deger
                };
            }
            return d;
        }).ToList();

        var sayfalar = new Dictionary<string, object>
        {
            ["Bilgi"] = bilgiSatirlari,
            [SayfaAdiGuvenliYap(tablo.Baslik)] = veriSatirlari
        };

        MiniExcel.SaveAs(ms, sayfalar);
        return ms.ToArray();
    }

    private static string SayfaAdiGuvenliYap(string baslik)
    {
        var temiz = new string(baslik.Where(c => !"[]*/\\?:".Contains(c)).ToArray()).Trim();
        if (temiz.Length == 0) temiz = "Rapor";
        return temiz.Length > 31 ? temiz[..31] : temiz;
    }

    // ---- PDF (QuestPDF) ----

    private static byte[] PdfOlustur(RaporTablosuDto tablo)
    {
        var belge = Document.Create(container =>
        {
            container.Page(sayfa =>
            {
                sayfa.Size(PageSizes.A4.Landscape());
                sayfa.Margin(25);
                sayfa.DefaultTextStyle(x => x.FontSize(9));

                sayfa.Header().Column(baslikAlani =>
                {
                    baslikAlani.Item().Text(tablo.Baslik).FontSize(16).Bold();
                    baslikAlani.Item().Text(tablo.FirmaAdi).FontSize(10);
                    baslikAlani.Item().Text(
                        $"Oluşturma Tarihi: {tablo.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm", TrKultur)}")
                        .FontSize(8);
                    if (tablo.FiltreOzetleri.Count > 0)
                    {
                        baslikAlani.Item().Text($"Filtreler: {string.Join(" | ", tablo.FiltreOzetleri)}")
                            .FontSize(8);
                    }
                    baslikAlani.Item().PaddingTop(5).LineHorizontal(0.5f);
                });

                sayfa.Content().Table(tablolayici =>
                {
                    tablolayici.ColumnsDefinition(kolonTanimi =>
                    {
                        foreach (var _ in tablo.Kolonlar)
                        {
                            kolonTanimi.RelativeColumn();
                        }
                    });

                    tablolayici.Header(baslikSatiri =>
                    {
                        foreach (var kolon in tablo.Kolonlar)
                        {
                            baslikSatiri.Cell().Background("#ECECEC").Padding(3).Text(kolon.Baslik).Bold();
                        }
                    });

                    foreach (var satir in tablo.Satirlar)
                    {
                        foreach (var kolon in tablo.Kolonlar)
                        {
                            var metin = DegerMetne(satir.GetValueOrDefault(kolon.Anahtar), kolon.Tipi);
                            tablolayici.Cell().Padding(3).Text(metin);
                        }
                    }
                });

                sayfa.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        });

        return belge.GeneratePdf();
    }

    // ---- Ortak değer biçimleyici (CSV + PDF; XLSX tipik olarak ham değer kullanır) ----

    private static string DegerMetne(object? deger, RaporKolonTipi tip)
    {
        if (deger is null)
        {
            return string.Empty;
        }

        return tip switch
        {
            RaporKolonTipi.Tarih => deger is DateTime dt
                ? dt.ToString("dd.MM.yyyy HH:mm", TrKultur)
                : Convert.ToString(deger, TrKultur) ?? string.Empty,
            RaporKolonTipi.Tamsayi => Convert.ToInt64(deger, TrKultur).ToString("#,0", TrKultur),
            RaporKolonTipi.Ondalik => Convert.ToDecimal(deger, TrKultur).ToString("#,0.00", TrKultur),
            RaporKolonTipi.ParaBirimi => Convert.ToDecimal(deger, TrKultur).ToString("#,0.00", TrKultur),
            _ => Convert.ToString(deger, TrKultur) ?? string.Empty
        };
    }
}
