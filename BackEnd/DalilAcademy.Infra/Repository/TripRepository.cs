using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using static SafeDrive.Core.DTOs.Trips;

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

        public async Task<PagedResult<Trip>> GetAllAsync(TripQuery query)
        {

            IQueryable<Trip> tripsQuery = dbContext.Trips
                .AsNoTracking()
                .Include(t => t.Driver)
                .Include(t => t.Vehicle);

            if (query.DriverId.HasValue)
                tripsQuery = tripsQuery.Where(t => t.DriverId == query.DriverId.Value);

            if (query.VehicleId.HasValue)
                tripsQuery = tripsQuery.Where(t => t.VehicleId == query.VehicleId.Value);

            if (query.Status.HasValue)
                tripsQuery = tripsQuery.Where(t => t.Status == query.Status.Value);

            if (query.FromDate.HasValue)
                tripsQuery = tripsQuery.Where(t => t.StartedAt >= query.FromDate.Value);

            if (query.ToDate.HasValue)
                tripsQuery = tripsQuery.Where(t => t.StartedAt <= query.ToDate.Value);

            if (query.MinScore.HasValue)
                tripsQuery = tripsQuery.Where(t => t.Score >= query.MinScore.Value);

            if (query.MaxScore.HasValue)
                tripsQuery = tripsQuery.Where(t => t.Score <= query.MaxScore.Value);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                tripsQuery = tripsQuery.Where(t =>
                    EF.Functions.ILike(t.Vehicle.PlateNumber, $"%{search}%") ||
                    EF.Functions.ILike(t.Driver.FullName, $"%{search}%"));
            }

            var totalCount = await tripsQuery.CountAsync();

            tripsQuery = (query.SortBy.ToLowerInvariant(), query.Desc) switch
            {
                ("score", false) => tripsQuery.OrderBy(t => t.Score),
                ("score", true) => tripsQuery.OrderByDescending(t => t.Score),
                ("distancekm", false) => tripsQuery.OrderBy(t => t.DistanceKm),
                ("distancekm", true) => tripsQuery.OrderByDescending(t => t.DistanceKm),
                ("endedat", false) => tripsQuery.OrderBy(t => t.EndedAt),
                ("endedat", true) => tripsQuery.OrderByDescending(t => t.EndedAt),
                ("startedat", false) => tripsQuery.OrderBy(t => t.StartedAt),
                _ => tripsQuery.OrderByDescending(t => t.StartedAt) 
            };

           
            var items = await tripsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Trip>(items, totalCount, query.Page, query.PageSize);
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
