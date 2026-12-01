using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class CoachingSessionRepository(AppDbContext dbContext)
        : ICoachingSessionRepository
    {
        public async Task<CoachingSession> AddAsync(
            CoachingSession session)
        {
            await dbContext.CoachingSessions.AddAsync(session);
            await dbContext.SaveChangesAsync();

            return session;
        }

        public async Task<List<CoachingSession>> GetUpcomingAsync(
            int driverId,
            DateTime utcNow)
        {
            return await dbContext.CoachingSessions
                .AsNoTracking()
                .Include(s => s.DrivingEvents)
                .Where(s => s.DriverId == driverId &&
                            s.Status == CoachingSessionStatus.Scheduled &&
                            s.ScheduledAt > utcNow)
                .OrderBy(s => s.ScheduledAt)
                .ThenBy(s => s.Id)
                .ToListAsync();
        }
    }
}
