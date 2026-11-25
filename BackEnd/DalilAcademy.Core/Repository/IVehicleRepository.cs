using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IVehicleRepository
    {
        Task<PagedResult<VehicleResponse>> GetAll(VehicleQuery query);
        Task<Vehicle?> GetById(int Id);
        Task<Vehicle> CreateVehicle(Vehicle vehicle);
        Task UpdateVehicle(Vehicle vehicle);
        Task<bool>Delete(int id);

    }
}
