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
        public async Task<bool> DriverExistsAsync(int driverId)
        {
            return await dbContext.Users
                .AnyAsync(u => u.Id == driverId &&
                               u.Role.Name == "Driver");
        }

        public async Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId,
            List<int> eventIds)
        {
            return await dbContext.DrivingEvents
                .Where(e => e.Trip.DriverId == driverId &&
                            eventIds.Contains(e.Id))
                .ToListAsync();
        }

        public async Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId)
        {
            return await dbContext.DrivingEvents
                .AsNoTracking()
                .Where(e => e.Trip.DriverId == driverId)
                .OrderByDescending(e => e.OccurredAt)
                .ThenByDescending(e => e.Id)
                .ToListAsync();
        }

        public async Task<CoachingSession> AddAsync(
            CoachingSession session,
            Notification notification)
        {
            await dbContext.CoachingSessions.AddAsync(session);
            await dbContext.Notifications.AddAsync(notification);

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
