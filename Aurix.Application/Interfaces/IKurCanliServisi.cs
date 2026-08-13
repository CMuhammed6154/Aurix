using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>Merkez Bankası / canlı kur çekimi (harici; Firma DB yok).</summary>
public interface IKurCanliServisi
{
    Task<KurCanliSonucDto> CanliGetirAsync(CancellationToken ct = default);
}
