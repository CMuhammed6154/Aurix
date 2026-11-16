using System.Text.Json;
using Aurix.Api.Json;

namespace Aurix.Api.Tests;

public class UtcDateTimeJsonConverterTests
{
    private static JsonSerializerOptions Olustur()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new UtcDateTimeJsonConverter());
        return options;
    }

    private sealed class Ornek
    {
        public DateTime Tarih { get; set; }
        public DateTime? Nullable { get; set; }
    }

    [Fact]
    public void Utc_kind_yazilirken_Z_sonekini_korur()
    {
        var options = Olustur();
        var veri = new Ornek { Tarih = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc) };

        var json = JsonSerializer.Serialize(veri, options);

        Assert.Contains("2026-08-04T21:30:00Z", json);
    }

    [Fact]
    public void Unspecified_kind_yazilirken_de_Z_sonekli_uretir_saat_kaydirmaz()
    {
        // DB'den Kind=Unspecified okunan (ama gerçekte UTC olan) bir değer.
        var options = Olustur();
        var veri = new Ornek { Tarih = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Unspecified) };

        var json = JsonSerializer.Serialize(veri, options);

        Assert.Contains("2026-08-04T21:30:00Z", json);
    }

    [Fact]
    public void Z_sonekli_metin_okunurken_Utc_kind_atanir()
    {
        var options = Olustur();
        var json = """{"Tarih":"2026-08-04T21:30:00Z","Nullable":null}""";

        var sonuc = JsonSerializer.Deserialize<Ornek>(json, options);

        Assert.NotNull(sonuc);
        Assert.Equal(DateTimeKind.Utc, sonuc!.Tarih.Kind);
        Assert.Equal(new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Utc), sonuc.Tarih);
    }

    [Fact]
    public void Soneksiz_metin_okunurken_saat_degeri_kaydirilmadan_utc_damgalanir()
    {
        var options = Olustur();
        var json = """{"Tarih":"2026-08-04T21:30:00","Nullable":null}""";

        var sonuc = JsonSerializer.Deserialize<Ornek>(json, options);

        Assert.NotNull(sonuc);
        Assert.Equal(DateTimeKind.Utc, sonuc!.Tarih.Kind);
        // Saat değeri aynı kalmalı (21:30) — yeniden dönüştürülüp kaydırılmamalı.
        Assert.Equal(new DateTime(2026, 8, 4, 21, 30, 0), sonuc.Tarih, TimeSpan.Zero);
        Assert.Equal(21, sonuc.Tarih.Hour);
        Assert.Equal(30, sonuc.Tarih.Minute);
    }

    [Fact]
    public void Nullable_DateTime_null_degeri_dogru_islenir()
    {
        var options = Olustur();
        var veri = new Ornek { Tarih = DateTime.UtcNow, Nullable = null };

        var json = JsonSerializer.Serialize(veri, options);
        var sonuc = JsonSerializer.Deserialize<Ornek>(json, options);

        Assert.Null(sonuc!.Nullable);
    }

    [Fact]
    public void Nullable_DateTime_deger_varsa_utc_damgalanir()
    {
        var options = Olustur();
        var veri = new Ornek
        {
            Tarih = DateTime.UtcNow,
            Nullable = new DateTime(2026, 8, 4, 21, 30, 0, DateTimeKind.Unspecified)
        };

        var json = JsonSerializer.Serialize(veri, options);
        var sonuc = JsonSerializer.Deserialize<Ornek>(json, options);

        Assert.NotNull(sonuc!.Nullable);
        Assert.Equal(DateTimeKind.Utc, sonuc.Nullable!.Value.Kind);
        Assert.Equal(21, sonuc.Nullable.Value.Hour);
    }
}
