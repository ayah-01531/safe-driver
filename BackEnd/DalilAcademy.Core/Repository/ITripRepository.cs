using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Repository
{
    public interface ITripRepository
    {
        Task<Trip> AddAsync(Trip trip);

        Task<bool> HasActiveTripForDriverAsync(int driverId);

        Task<bool> HasActiveTripForVehicleAsync(int vehicleId);
    }
}
