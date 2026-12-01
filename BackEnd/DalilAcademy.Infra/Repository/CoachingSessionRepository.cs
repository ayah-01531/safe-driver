using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Exceptions;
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

        public async Task<CoachingSession?> GetByIdAsync(int sessionId)
        {
            return await dbContext.CoachingSessions
                .Include(s => s.DrivingEvents)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
        }

        public async Task<List<CoachingSession>> GetByManagerIdAsync(int managerId)
        {
            return await dbContext.CoachingSessions
                .AsNoTracking()
                .Include(s => s.DrivingEvents)
                .Where(s => s.ManagerId == managerId)
                .OrderByDescending(s => s.ScheduledAt)
                .ToListAsync();
        }

        public async Task UpdateAsync(CoachingSession session)
        {
            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException(
                    "The coaching session was updated by another request.");
            }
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
