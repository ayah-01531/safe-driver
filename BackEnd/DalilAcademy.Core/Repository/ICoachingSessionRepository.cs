using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface ICoachingSessionRepository
    {
        Task<bool> DriverExistsAsync(int driverId);

        Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId,
            List<int> eventIds);

        Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId);

        Task<CoachingSession> AddAsync(
            CoachingSession session,
            Notification notification);

        Task<List<CoachingSession>> GetUpcomingAsync(
            int driverId,
            DateTime utcNow);
    }
}
