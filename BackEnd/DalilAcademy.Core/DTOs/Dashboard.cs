using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public static class Dashboard
    {
        public record DashboardKpiResponseDto(
            int ActiveDrivers,
            double FleetAverageScore,
            int HighRiskDrivers,
            int EventsThisWeek);

        public record WeeklyFleetScoreDto(
            DateOnly WeekStart,
            double? AverageScore);

        public record EventTypeCountDto(
            EventType Type,
            int Count);

        public record DashboardChartsResponseDto(
            List<WeeklyFleetScoreDto> WeeklyFleetScores,
            List<EventTypeCountDto> EventsByType);
    }
}
