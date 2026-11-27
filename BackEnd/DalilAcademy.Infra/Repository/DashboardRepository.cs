using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class DashboardRepository(AppDbContext dbContext) : IDashboardRepository
    {
        public async Task<Dashboard.DashboardKpiResponseDto> GetKpisAsync(
            DateTime now,
            DateTime activeSince,
            DateTime weekStart)
        {
            var drivers = dbContext.Users
                .AsNoTracking()
                .Where(u => u.Role.Name == "Driver");

            var activeDrivers = drivers.Where(u =>
                u.Trips.Any(t =>
                    t.StartedAt >= activeSince &&
                    t.StartedAt <= now));

            var activeDriversCount = await activeDrivers.CountAsync();

            var fleetAverageScore = await activeDrivers
                .AverageAsync(u => (double?)u.CurrentScore) ?? 0.0;

            var highRiskDrivers = await drivers
                .CountAsync(u => u.RiskLevel == RiskLevel.High);

            var eventsThisWeek = await dbContext.DrivingEvents
                .CountAsync(e =>
                    e.OccurredAt >= weekStart &&
                    e.OccurredAt <= now &&
                    e.ReviewStatus != ReviewStatus.Dismissed);

            return new Dashboard.DashboardKpiResponseDto(
                activeDriversCount,
                fleetAverageScore,
                highRiskDrivers,
                eventsThisWeek);
        }
    }
}
