using Aurix.Api.DTOs;

namespace Aurix.Api.Services;

public interface IDashboardYonetimServisi
{
    Task<DashboardDto> GetirAsync();
}
