using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.Core.Service
{
    public interface ICoachingSessionService
    {
        Task<CoachingSessionResponseDto> ScheduleAsync(
            ScheduleCoachingSessionRequestDto request);

        Task<List<CoachingSessionResponseDto>> GetMyUpcomingAsync();

        Task<List<CoachingEventResponseDto>> GetDriverEventsAsync(
            int driverId);
    }
}
