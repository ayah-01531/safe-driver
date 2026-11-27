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

        public async Task<Dashboard.DashboardChartsResponseDto> GetChartsAsync(
            DateTime now,
            DateOnly firstWeekStart,
            DateTime eventsSince)
        {
            var today = DateOnly.FromDateTime(now);

            var weeklyFleetScores = new List<Dashboard.WeeklyFleetScoreDto>();

            for (int i = 0; i < 8; i++)
            {
                var weekStart = firstWeekStart.AddDays(i * 7);
                var weekEnd = weekStart.AddDays(7);

                var averageScore = await dbContext.DriverScoreHistories
                    .AsNoTracking()
                    .Where(h =>
                        h.Date >= weekStart &&
                        h.Date < weekEnd &&
                        h.Date <= today)
                    .AverageAsync(h => (double?)h.Score);

                weeklyFleetScores.Add(
                    new Dashboard.WeeklyFleetScoreDto(
                        weekStart,
                        averageScore));
            }

            var eventCounts = await dbContext.DrivingEvents
                .AsNoTracking()
                .Where(e =>
                    e.OccurredAt >= eventsSince &&
                    e.OccurredAt <= now)
                .GroupBy(e => e.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(e => e.Type, e => e.Count);

            var eventsByType = Enum.GetValues<EventType>()
                .Select(type => new Dashboard.EventTypeCountDto(
                    type,
                    eventCounts.GetValueOrDefault(type)))
                .ToList();

            return new Dashboard.DashboardChartsResponseDto(
                weeklyFleetScores,
                eventsByType);
        }
    }
}
