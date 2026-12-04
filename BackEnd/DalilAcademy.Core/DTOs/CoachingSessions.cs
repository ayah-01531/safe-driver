using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public class CoachingSessions
    {
        public record ScheduleCoachingSessionRequestDto(
            int DriverId,
            DateTimeOffset ScheduledAt,
            string Topic,
            List<int> DrivingEventIds
        );

        public record CompleteCoachingSessionRequestDto(string Notes);

        public record CoachingSessionResponseDto(
            int Id,
            int DriverId,
            int ManagerId,
            DateTime ScheduledAt,
            string Topic,
            CoachingSessionStatus Status,
            string? Notes,
            List<CoachingEventResponseDto> DrivingEvents
        );

        public record CoachingEventResponseDto(
            int Id,
            int TripId,
            EventType Type,
            EventSeverity Severity,
            DateTime OccurredAt
        );
    }
}
