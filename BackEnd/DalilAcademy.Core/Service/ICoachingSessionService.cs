using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.Core.Service
{
    public interface ICoachingSessionService
    {
        Task<CoachingSessionResponseDto> ScheduleAsync(
            ScheduleCoachingSessionRequestDto request);

        Task<CoachingSessionResponseDto> CompleteAsync(
            int sessionId,
            CompleteCoachingSessionRequestDto request);

        Task<CoachingSessionResponseDto> MarkMissedAsync(
            int sessionId);

        Task<List<CoachingSessionResponseDto>> GetMySessionsAsync();

        Task<List<CoachingSessionResponseDto>> GetMyUpcomingAsync();

        Task<List<CoachingEventResponseDto>> GetDriverEventsAsync(
            int driverId);
    }
}
