using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class DrivingEventRepository(AppDbContext dbContext)
        : IDrivingEventRepository
    {
        public async Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId)
        {
            return await dbContext.DrivingEvents
                .Where(e => e.Trip.DriverId == driverId)
                .OrderByDescending(e => e.OccurredAt)
                .ThenByDescending(e => e.Id)
                .ToListAsync();
        }
        public async Task<DrivingEvent> CreateDriverEventsAsync(DrivingEvent ev)
        {
            dbContext.DrivingEvents.Add(ev);
            await dbContext.SaveChangesAsync();
            return ev;
        }
        public async Task<DrivingEvent?> GetByIdAsync(int id)
        {
            return await dbContext.DrivingEvents.Include(e => e.Trip).FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
