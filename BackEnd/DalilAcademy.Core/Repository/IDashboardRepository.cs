using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Repository
{
    public interface IDashboardRepository
    {
        Task<Dashboard.DashboardKpiResponseDto> GetKpisAsync(
            DateTime now,
            DateTime activeSince,
            DateTime weekStart);

        Task<Dashboard.DashboardChartsResponseDto> GetChartsAsync(
            DateTime now,
            DateOnly firstWeekStart,
            DateTime eventsSince);
    }
}
