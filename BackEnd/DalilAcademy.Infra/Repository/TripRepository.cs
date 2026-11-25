using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Enums;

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


    }
}
