using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface IVehicleService
    {
        Task<PagedResult<VehicleResponse>> GetAll(int Page, int PageSize);
        Task<VehicleResponse?> GetById(int Id);
        Task<VehicleResponse> CreateVehicle(Vehicle vehicle);
        Task UpdateVehicle(int id ,VehicleResponse vehicle);
        Task Delete(int id);
    }
}
