using System.Globalization;
using Aurix.Application.CalismaContext;
using Aurix.Application.DTOs;
using Aurix.Application.Exceptions;
using Aurix.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aurix.Application.Services;

public interface IPersonelHedefYonetimServisi
{
    Task<IReadOnlyList<PersonelHedefDto>> ListeleAsync(string? donem, CancellationToken ct = default);
    Task<IReadOnlyList<PersonelHedefDto>> KaydetAsync(PersonelHedefKaydetDto dto, CancellationToken ct = default);
}

/// <summary>Personel satış hedefi ve prim hesabı; gerçekleşen tutar tamamlanmış TRY satışlardan hesaplanır.</summary>
public sealed class PersonelHedefYonetimServisi : TakipServisTemeli, IPersonelHedefYonetimServisi
{
    private readonly IPersonelHedefRepository _repo;

    public PersonelHedefYonetimServisi(IPersonelHedefRepository repo, IFirmaCalismaContextAccessor ctx, IHttpContextAccessor http)
        : base(ctx, http) => _repo = repo;

    private static (string Donem, DateTime Baslangic) DonemOku(string? donem)
    {
        var d = string.IsNullOrWhiteSpace(donem) ? DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture) : donem.Trim();
        if (!DateTime.TryParseExact(d + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var bas))
            throw new AurixValidationException("Dönem YYYY-AA biçiminde olmalıdır.");
        return (d, bas);
    }

    public Task<IReadOnlyList<PersonelHedefDto>> ListeleAsync(string? donem, CancellationToken ct = default)
    {
        var (d, bas) = DonemOku(donem);
        return _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), bas, d, ct);
    }

    public async Task<IReadOnlyList<PersonelHedefDto>> KaydetAsync(PersonelHedefKaydetDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var (d, bas) = DonemOku(dto.Donem);
        if (dto.HedefTutar < 0) throw new AurixValidationException("Hedef tutar negatif olamaz.");
        if (dto.PrimOrani is < 0 or > 100) throw new AurixValidationException("Prim oranı 0 ile 100 arasında olmalıdır.");
        if (!await _repo.KullaniciAktifMiAsync(dto.KullaniciId, ct)) throw new AurixValidationException("Kullanıcı bulunamadı veya pasif.");
        await _repo.KaydetAsync(Baglam.FirmaId, d, dto, ct);
        return await _repo.ListeleAsync(Baglam.FirmaId, YetkiliSubeler(), bas, d, ct);
    }
}
