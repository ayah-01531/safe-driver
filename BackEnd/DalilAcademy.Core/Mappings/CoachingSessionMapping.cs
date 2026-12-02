using SafeDrive.Core.Entities;
using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.Core.Mappings
{
    public static class CoachingSessionMapping
    {
        public static CoachingSessionResponseDto ToDto(
            CoachingSession session)
        {
            return new CoachingSessionResponseDto(
                session.Id,
                session.DriverId,
                session.ManagerId,
                session.ScheduledAt,
                session.Topic,
                session.Status,
                session.Notes,
                session.DrivingEvents
                    .OrderByDescending(e => e.OccurredAt)
                    .ThenByDescending(e => e.Id)
                    .Select(ToEventDto)
                    .ToList()
            );
        }

        public static CoachingEventResponseDto ToEventDto(
            DrivingEvent drivingEvent)
        {
            return new CoachingEventResponseDto(
                drivingEvent.Id,
                drivingEvent.TripId,
                drivingEvent.Type,
                drivingEvent.Severity,
                drivingEvent.OccurredAt
            );
        }
    }
}
