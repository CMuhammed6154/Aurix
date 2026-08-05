using Aurix.Application.DTOs;

namespace Aurix.Application.Services;

public interface IDashboardYonetimServisi
{
    Task<DashboardDto> GetirAsync();
}
