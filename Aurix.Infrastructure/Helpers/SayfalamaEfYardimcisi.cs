using Aurix.Application.DTOs;
using Aurix.Application.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Aurix.Infrastructure.Helpers;

/// <summary>EF IQueryable sayfalama — Application.Helpers.SayfalamaYardimcisi üzerine.</summary>
public static class SayfalamaEfYardimcisi
{
    public static async Task<SayfalamaYanit<T>> SorgulaAsync<T>(
        IQueryable<T> sorgu,
        int? sayfa,
        int? sayfaBoyutu,
        CancellationToken iptal = default)
    {
        var (s, b) = SayfalamaYardimcisi.NormalizeEt(sayfa, sayfaBoyutu);
        var toplam = await sorgu.CountAsync(iptal);
        var veriler = await sorgu
            .Skip((s - 1) * b)
            .Take(b)
            .ToListAsync(iptal);
        return SayfalamaYardimcisi.Olustur(veriler, toplam, s, b);
    }
}
