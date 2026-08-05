namespace Aurix.Application.DTOs;

/// <summary>Standart başarılı API cevabı.</summary>
public class ApiYanit<T>
{
    public bool Basarili { get; set; } = true;
    public string Mesaj { get; set; } = "İşlem başarılı.";
    public T? Veri { get; set; }
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
    public Guid IstekId { get; set; }
}

/// <summary>Standart hatalı API cevabı.</summary>
public class ApiHataYanit
{
    public bool Basarili { get; set; }
    public string Kod { get; set; } = HataKodlari.System;
    public string Mesaj { get; set; } = string.Empty;
    public List<string> Hatalar { get; set; } = new();
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
    public Guid IstekId { get; set; }
    /// <summary>Kalıcı hata log kaydı kimliği (varsa).</summary>
    public Guid? HataId { get; set; }
}

/// <summary>Liste endpointleri için sayfalama zarfı (ApiYanit.Veri içinde taşınır).</summary>
public class SayfalamaYanit<T>
{
    public int ToplamKayit { get; set; }
    public int Sayfa { get; set; }
    public int SayfaBoyutu { get; set; }
    public int ToplamSayfa { get; set; }
    public List<T> Veriler { get; set; } = new();
}

public static class ApiYanitFabrikasi
{
    public static ApiYanit<T> Basarili<T>(T? veri, Guid istekId, string? mesaj = null) => new()
    {
        Basarili = true,
        Mesaj = string.IsNullOrWhiteSpace(mesaj) ? "İşlem başarılı." : mesaj.Trim(),
        Veri = veri,
        Tarih = DateTime.UtcNow,
        IstekId = istekId
    };

    public static ApiHataYanit Hata(
        Guid istekId,
        string kod,
        string mesaj,
        IEnumerable<string>? hatalar = null,
        Guid? hataId = null) => new()
    {
        Basarili = false,
        Kod = kod,
        Mesaj = mesaj,
        Hatalar = hatalar?.Where(h => !string.IsNullOrWhiteSpace(h)).Select(h => h.Trim()).ToList()
            ?? new List<string>(),
        Tarih = DateTime.UtcNow,
        IstekId = istekId,
        HataId = hataId
    };

    public static SayfalamaYanit<T> Sayfala<T>(
        IReadOnlyList<T> tumKayitlar,
        int sayfa,
        int sayfaBoyutu)
    {
        var (s, b) = Helpers.SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var toplam = tumKayitlar.Count;
        var veriler = tumKayitlar.Skip((s - 1) * b).Take(b).ToList();
        return Helpers.SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }
}
