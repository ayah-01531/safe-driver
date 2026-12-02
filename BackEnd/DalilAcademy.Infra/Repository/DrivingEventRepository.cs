using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
namespace SafeDrive.Infra.Repository
{
    public class DrivingEventRepository(AppDbContext dbContext): IDrivingEventRepository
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

        public async Task<DrivingEvent?> GetDrivingEventByIdAsync(int id) {
           return await dbContext.DrivingEvents
                .Include(e => e.Trip)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(DrivingEvent drivingEvent) {
            dbContext.DrivingEvents.Update(drivingEvent);
            await dbContext.SaveChangesAsync();
        }

    }
}
