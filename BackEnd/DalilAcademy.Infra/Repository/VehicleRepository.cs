using Microsoft.EntityFrameworkCore;
using Npgsql;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class VehicleRepository(AppDbContext dbContext) : IVehicleRepository
    {
        public async Task<PagedResult<VehicleResponse>> GetAll(VehicleQuery query)
        {
            var vehicles = dbContext.Vehicles.AsNoTracking();
            if (!String.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                vehicles = vehicles.Where(v =>
                    v.PlateNumber.ToLower().Contains(term) ||
                    v.Model.ToLower().Contains(term));
            }
            if(query.Type is not null)
            {
                vehicles = vehicles.Where(v => v.Type == query.Type);

            }
            var totalCount = await vehicles.CountAsync();
            vehicles = ApplySort(vehicles, query.SortBy, query.Desc);


            var item = await dbContext.Vehicles
               .OrderBy(c => c.Id)
               .Skip((query.page - 1) * query.PageSize)
               .Take(query.PageSize)
              .Select(v => new VehicleResponse(v.Id, v.PlateNumber, v.Model, v.Type, v.Year, v.PhotoUrl)).ToListAsync();
            return new PagedResult<VehicleResponse>(item, query.page, query.PageSize, totalCount);

        }
        public async Task<Vehicle?> GetById(int Id)
        {
            return await dbContext.Vehicles.FindAsync(Id);
        }
        public async  Task<Vehicle> CreateVehicle(Vehicle vehicle)
        {
            try
            {
              dbContext.Vehicles.Add(vehicle);
              await dbContext.SaveChangesAsync();
              return vehicle;

            }
            catch(DbUpdateException ex)
             when (ex.InnerException is PostgresException
             {
                 SqlState: PostgresErrorCodes.UniqueViolation
             })
            {
                throw new ConflictException($"A Vehicle with this PlateNumber({vehicle.PlateNumber})already exists.");
            }
            
            
        }

        public async Task<bool> Delete(int id)
        {
            var vehicle = await dbContext.Vehicles.FindAsync(id);
            if (vehicle is null)
                return false;

            dbContext.Vehicles.Remove(vehicle);
            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
               when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
            {
                throw new ConflictException("This vehicle is in use and cannot be deleted.");
            }
        }
       
        public async Task UpdateVehicle(Vehicle vehicle)
        {
            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
             when (ex.InnerException is PostgresException
             {
                 SqlState: PostgresErrorCodes.UniqueViolation
             })
            {
                throw new ConflictException($"A Vehicle with this PlateNumber({vehicle.PlateNumber})already exists.");
            }
        }
        private static IQueryable<Vehicle> ApplySort(IQueryable<Vehicle> q, string? sortBy, bool desc)
        {
            return (sortBy?.ToLowerInvariant(), desc) switch
            {
                ("model", false) => q.OrderBy(v => v.Model).ThenBy(v => v.Id),
                ("model", true) => q.OrderByDescending(v => v.Model).ThenBy(v => v.Id),
                ("year", false) => q.OrderBy(v => v.Year).ThenBy(v => v.Id),
                ("year", true) => q.OrderByDescending(v => v.Year).ThenBy(v => v.Id),
                ("plate", true) => q.OrderByDescending(v => v.PlateNumber).ThenBy(v => v.Id),
                _ => q.OrderBy(v => v.PlateNumber).ThenBy(v => v.Id),
            };
        }
    }
}
