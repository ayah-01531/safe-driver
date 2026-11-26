namespace SafeDrive.Core.DTOs
{
    public static class Dashboard
    {
        public record DashboardKpiResponseDto(
            int ActiveDrivers,
            double FleetAverageScore,
            int HighRiskDrivers,
            int EventsThisWeek);
    }
}
