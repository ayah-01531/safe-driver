using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface ICoachingSessionRepository
    {
        Task<CoachingSession> AddAsync(
            CoachingSession session);

        Task<CoachingSession?> GetByIdAsync(int sessionId);

        Task<List<CoachingSession>> GetByManagerIdAsync(int managerId);

        Task UpdateAsync(CoachingSession session);

        Task<List<CoachingSession>> GetUpcomingAsync(
            int driverId,
            DateTime utcNow);
    }
}
