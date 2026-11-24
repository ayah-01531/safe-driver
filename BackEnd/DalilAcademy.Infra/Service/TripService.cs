using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Infra.Service
{
    public class TripService(ITripRepository tripRepository, ICurrentUser currentUser, IUserService userService) : ITripService
    {

        public async Task<TripResponseDto> StartAsync(StartTripRequestDto startTripRequest) {

            
            if (currentUser.Id is null)
            {
                throw new UnauthorizedException("User is not authenticated.");
            }
            // TODO: Replace with await vehicleRepository.GetByIdAsync(startTripRequest.VehicleId);
            var vehicle = new Vehicle
            {
                Id = 1,
                PlateNumber = "ABC-123",
                Model = "Toyota Corolla",
                Type = "Sedan",
                Year = 2022,
                PhotoUrl = "https://example.com/toyota-corolla.jpg",
                Trips = new List<Trip>()
            };

            if (vehicle is null)
            {
                throw new NotFoundException("The vehicle was not found.");
            }

            if (vehicle.Trips.Any(t => t.Status == TripStatus.InProgress))
            {
                throw new ConflictException("The vehicle is currently in use.");
            }

            if (await tripRepository.HasActiveTripForDriverAsync(currentUser.Id.Value)) {
                throw new ConflictException("The driver is currently in trip.");
            }

            var trip = new Trip
            {
                DriverId = currentUser.Id.Value,
                VehicleId = vehicle.Id
            };

            var createdTrip = await tripRepository.AddAsync(trip);

            return TripMapping.ToDto(createdTrip);
        }
    }
}
 