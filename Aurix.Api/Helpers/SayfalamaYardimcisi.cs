using Aurix.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Api.Helpers;

/// <summary>Liste endpointleri için standart sayfalama (varsayılan 20, max 100).</summary>
public static class SayfalamaYardimcisi
{
    public const int VarsayilanSayfa = 1;
    public const int VarsayilanSayfaBoyutu = 20;
    public const int MaksimumSayfaBoyutu = 100;

    public static (int Sayfa, int SayfaBoyutu) NormalizeEt(int? sayfa, int? sayfaBoyutu)
    {
        var s = sayfa is null or < 1 ? VarsayilanSayfa : sayfa.Value;
        var b = sayfaBoyutu is null or < 1
            ? VarsayilanSayfaBoyutu
            : Math.Min(sayfaBoyutu.Value, MaksimumSayfaBoyutu);
        return (s, b);
    }

    public static SayfalamaYanit<T> Olustur<T>(
        IReadOnlyList<T> veriler,
        int toplamKayit,
        int sayfa,
        int sayfaBoyutu)
    {
        var (s, b) = NormalizeEt(sayfa, sayfaBoyutu);
        var toplamSayfa = toplamKayit == 0 ? 0 : (int)Math.Ceiling(toplamKayit / (double)b);
        return new SayfalamaYanit<T>
        {
            ToplamKayit = toplamKayit,
            Sayfa = s,
            SayfaBoyutu = b,
            ToplamSayfa = toplamSayfa,
            Veriler = veriler.ToList()
        };
    }

    public static async Task<SayfalamaYanit<T>> SorgulaAsync<T>(
        IQueryable<T> sorgu,
        int? sayfa,
        int? sayfaBoyutu,
        CancellationToken iptal = default)
    {
        var (s, b) = NormalizeEt(sayfa, sayfaBoyutu);
        var toplam = await sorgu.CountAsync(iptal);
        var veriler = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .ToListAsync(iptal);
        return Olustur(veriler, toplam, s, b);
    }
}
