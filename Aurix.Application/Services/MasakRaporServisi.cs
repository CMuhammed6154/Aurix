using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IMasakRaporServisi
{
    Task<MasakRaporSonucDto> GetirAsync(DateTime? baslangic, DateTime? bitis, decimal esik, CancellationToken ct = default);
}

/// <summary>
/// MASAK incelemesine hazırlık: eşik tutarı aşan tamamlanmış alış/satışlar ve eksik kimlik uyarısı.
/// Eşik tutar mevzuata göre kullanıcı tarafından belirlenir; yasal tutar kodda sabitlenmez.
/// </summary>
public sealed class MasakRaporServisi : TakipServisTemeli, IMasakRaporServisi
{
    private readonly IMasakRaporRepository _repo;

    public MasakRaporServisi(IMasakRaporRepository repo, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http) => _repo = repo;

    public async Task<MasakRaporSonucDto> GetirAsync(
        DateTime? baslangic, DateTime? bitis, decimal esik, CancellationToken ct = default)
    {
        if (esik < 0) throw new AurixValidationException("Eşik tutar negatif olamaz.");
        var bit = (bitis ?? DateTime.Today).Date;
        var bas = (baslangic ?? bit.AddDays(-29)).Date;
        if (bas > bit) throw new AurixValidationException("Başlangıç tarihi bitişten sonra olamaz.");
        if ((bit - bas).TotalDays > 366) throw new AurixValidationException("Tarih aralığı en fazla 1 yıl olabilir.");

        var satirlar = await _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), bas, bit, esik, ct);
        return new MasakRaporSonucDto
        {
            Esik = esik,
            ToplamIslem = satirlar.Count,
            KimlikEksikSayisi = satirlar.Count(s => s.KimlikEksik),
            ToplamTutar = satirlar.Sum(s => s.Tutar),
            Satirlar = satirlar
        };
    }
}
