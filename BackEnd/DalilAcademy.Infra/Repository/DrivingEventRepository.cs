using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;
namespace SafeDrive.Infra.Repository
{
    public class DrivingEventRepository(AppDbContext dbContext): IDrivingEventRepository
    {
        public async Task<List<DrivingEvent>> GetDriverEventsAsync( int driverId)
        {
            return await dbContext.DrivingEvents
                .Where(e => e.Trip.DriverId == driverId)
                .OrderByDescending(e => e.OccurredAt)
                .ThenByDescending(e => e.Id)
                .ToListAsync();
        }
        public async Task<Core.Entities.DrivingEvent> CreateDriverEventsAsync(DrivingEvent ev)
        {
            dbContext.DrivingEvents.Add(ev);
            await dbContext.SaveChangesAsync();
            return ev;
        }
        public async Task<DrivingEvent?> GetByIdAsync(int id)
        {
            return await dbContext.DrivingEvents.Include(e => e.Trip).FirstOrDefaultAsync(e => e.Id == id);
        }
        public async Task<(List<DrivingEvent> Items, int Total)> GetAllAsync(DrivingEventQuery query, int? driverId)
        {
            var q = dbContext.DrivingEvents
                .AsNoTracking().Include(e => e.Trip).ThenInclude(t => t.Driver)
                .Include(e => e.Trip).ThenInclude(t => t.Vehicle)
                .AsQueryable();

            if (driverId.HasValue)
                q = q.Where(e => e.Trip.DriverId == driverId.Value);

            if (query.LastDays.HasValue)
            {
                var from = DateTime.UtcNow.AddDays(-query.LastDays.Value);
                q = q.Where(e => e.OccurredAt >= from);
            }

            if (query.Type.HasValue)
                q = q.Where(e => e.Type == query.Type.Value);
            if (query.Severity.HasValue) 
                q = q.Where(e => e.Severity == query.Severity.Value);
            if (query.Status.HasValue) 
                q = q.Where(e => e.ReviewStatus == query.Status.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim().ToLower();
                q = q.Where(e =>
                    e.Trip.Driver.FullName.ToLower().Contains(s) ||
                    e.Trip.Vehicle.PlateNumber.ToLower().Contains(s));
            }

            var total = await q.CountAsync();

            var items = await q
                .OrderByDescending(e => e.OccurredAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return (items, total);
        }
        public async Task DeleteAsync(DrivingEvent ev)
        {
            dbContext.DrivingEvents.Remove(ev);
            await dbContext.SaveChangesAsync();
        }


        public async Task UpdateAsync(DrivingEvent drivingEvent) {
            dbContext.DrivingEvents.Update(drivingEvent);
            await dbContext.SaveChangesAsync();
        }

        public async Task<List<TopEventTypeDto>> GetTopEventTypesAsync(int driverId, DateTime fromDate, int topCount = 3)
        {
            return await dbContext.DrivingEvents
                    .AsNoTracking()
                    .Where(e => e.Trip.DriverId == driverId
                             && e.OccurredAt >= fromDate
                             && e.ReviewStatus != ReviewStatus.Dismissed)
                    .GroupBy(e => e.Type)
                    .OrderByDescending(g => g.Count())
                    .Take(topCount)
                    .Select(g => new TopEventTypeDto(g.Key, g.Count()))
                    .ToListAsync();
        }
    }
}
