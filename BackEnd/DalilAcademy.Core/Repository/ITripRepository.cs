using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Core.Repository
{
    public interface ITripRepository
    {
        Task<Trip> AddAsync(Trip trip);

        Task<bool> HasActiveTripForDriverAsync(int driverId);

        Task<bool> HasActiveTripForVehicleAsync(int vehicleId);

        Task<PagedResult<Trip>> GetAllAsync(TripQuery query);
    }
}
