using System.Security.Claims;
using Aurix.Application.DTOs;

namespace Aurix.Application.Interfaces;

/// <summary>Firma DB kullanıcı arayüz tercihi veri erişimi (Dapper / tenant oturum).</summary>
public interface IKullaniciTercihiRepository
{
    /// <summary>Verilen kullanıcının tercihini getirir; kayıt yoksa varsayılan değerlerle döner.</summary>
    Task<KullaniciTercihiDto> GetirAsync(
        ClaimsPrincipal kullanici,
        int kullaniciId,
        CancellationToken iptalToken = default);

    /// <summary>Verilen kullanıcının tercihini kaydeder (yoksa oluşturur, varsa günceller).</summary>
    Task<KullaniciTercihiDto> KaydetAsync(
        ClaimsPrincipal kullanici,
        int kullaniciId,
        string tema,
        string yogunluk,
        CancellationToken iptalToken = default);
}
