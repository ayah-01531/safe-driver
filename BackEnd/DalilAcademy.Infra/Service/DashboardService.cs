using SafeDrive.Core.DTOs;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Service
{
    public class DashboardService(IDashboardRepository repository) : IDashboardService
    {
        public async Task<Dashboard.DashboardKpiResponseDto> GetKpisAsync()
        {
            var now = DateTime.UtcNow;
            var activeSince = now.AddDays(-30);
            var weekStart = now.Date.AddDays(-(int)now.DayOfWeek);

            return await repository.GetKpisAsync(
                now,
                activeSince,
                weekStart);
        }

        public async Task<Dashboard.DashboardChartsResponseDto> GetChartsAsync()
        {
            var now = DateTime.UtcNow;

            var currentWeekStart = now.Date.AddDays(-(int)now.DayOfWeek);

            var firstWeekStart = DateOnly.FromDateTime(
                currentWeekStart.AddDays(-49));

            var eventsSince = now.AddDays(-30);

            return await repository.GetChartsAsync(
                now,
                firstWeekStart,
                eventsSince);
        }
    }
}
