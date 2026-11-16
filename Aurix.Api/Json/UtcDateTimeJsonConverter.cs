using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aurix.Api.Json;

/// <summary>
/// Backend'de tüm DateTime değerleri UTC üretilir (DateTime.UtcNow kuralı), ancak veritabanı
/// "timestamp" (zaman dilimsiz) kolonlarından geri okunan değerler Kind=Unspecified döner. Bu,
/// System.Text.Json'ın "Z" sonekini atlamasına ve istemcinin UTC bir anı yerel saat sanıp yanlış
/// göstermesine yol açar. Bu converter, DateTime.Kind ne olursa olsun değeri UTC olarak
/// damgalayıp (saat değerini KAYDIRMADAN) hem yazarken hem okurken tutarlı "Z" sonekli ISO-8601
/// üretir/ kabul eder — merkezi ve tek nokta.
/// </summary>
public sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var deger = reader.GetDateTime();
        return deger.Kind == DateTimeKind.Utc ? deger : DateTime.SpecifyKind(deger, DateTimeKind.Utc);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        var utc = value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        writer.WriteStringValue(utc);
    }
}
