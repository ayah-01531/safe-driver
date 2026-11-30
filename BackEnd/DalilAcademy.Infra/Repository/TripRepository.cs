using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class TripRepository(AppDbContext dbContext) : ITripRepository
    {
        public async Task<Trip> AddAsync(Trip trip)
        {
            await dbContext.Trips.AddAsync(trip);
            await dbContext.SaveChangesAsync();
            return trip;
        }

        public async Task<bool> HasActiveTripForDriverAsync(int driverId)
        {
            return await dbContext.Trips
                .AnyAsync(t => t.DriverId == driverId && t.Status == TripStatus.InProgress);
        }

        public async Task<bool> HasActiveTripForVehicleAsync(int vehicleId)
        {
            return await dbContext.Trips
                .AnyAsync(t => t.VehicleId == vehicleId && t.Status == TripStatus.InProgress);
        }

        public async Task<Trip?> getByIdAsync(int id) {

            return await dbContext.Trips.FirstOrDefaultAsync(t => t.Id == id);

        }

        public async Task<Trip?> GetByIdWithEventsAsync(int id)
        {
            return await dbContext.Trips
                .Include(t => t.DrivingEvents)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task EndAsync(Trip trip)
        {
            dbContext.Trips.Update(trip);
            await dbContext.SaveChangesAsync();
        }
        public async Task<Trip?> GetDetailsByIdAsync(int id)
        {
            return await dbContext.Trips
                .AsNoTracking()
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .Include(t => t.DrivingEvents.OrderBy(e => e.OccurredAt))
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
