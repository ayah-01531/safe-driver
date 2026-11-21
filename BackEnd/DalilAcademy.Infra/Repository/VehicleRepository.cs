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
        public async Task<List<VehicleResponse>> GetAll()
        {
            return await dbContext.Vehicles.Select(v => new VehicleResponse(v.Id, v.PlateNumber, v.Model, v.Type, v.Year, v.PhotoUrl)).ToListAsync();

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
                dbContext.Vehicles.Update(vehicle);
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
    }
}
