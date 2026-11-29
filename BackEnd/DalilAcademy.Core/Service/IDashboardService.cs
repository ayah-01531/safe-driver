using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IDashboardService
    {
        Task<Dashboard.DashboardKpiResponseDto> GetKpisAsync();

        Task<Dashboard.DashboardChartsResponseDto> GetChartsAsync();
    }
}
