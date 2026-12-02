using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
﻿using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Infra.Service
{
    public class TripService(ITripRepository tripRepository,
        ICurrentUser currentUser,
        IVehicleRepository vehicleRepository,
         IScoreRuleRepository scoreRuleRepository,
         IScoreCalculator scoreCalculator
        ) : ITripService

    {

        public async Task<TripResponseDto> StartAsync(StartTripRequestDto startTripRequest) {


            if (currentUser.Id is null)
            {
                throw new UnauthorizedException("User is not authenticated.");
            }

            var vehicle = await vehicleRepository.GetById(startTripRequest.VehicleId);

            if (vehicle is null)
            {
                throw new NotFoundException("The vehicle was not found.");
            }

            if (await tripRepository.HasActiveTripForVehicleAsync(vehicle.Id))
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

        public async Task<PagedResult<TripListItemDto>> GetAllAsync(TripQuery query)
        {
            query = query with
            {
                Page = Math.Max(1, query.Page),
                PageSize = Math.Clamp(query.PageSize, 1, 100)
            };

            if (currentUser.Id is null)
            {
                throw new UnauthorizedException("User is not authenticated.");
            }


            if (currentUser.Role == "Driver")
            {
                query = query with { DriverId = currentUser.Id.Value };
            }

            var pagedTrips = await tripRepository.GetAllAsync(query);

            var dtoItems = pagedTrips.Items
            .Select(t => t.ToListItemDto())
            .ToList();

            return new PagedResult<TripListItemDto>(
                dtoItems,
                pagedTrips.TotalCount,
                pagedTrips.Page,
                pagedTrips.PageSize);
        
        }
        public async Task<TripResponseDto> EndAsync(EndTripRequestDto endTripRequest)
        {

            if (currentUser.Id is null) 
            {
                throw new UnauthorizedException("You are not authorized");
            }

            var trip = await tripRepository.GetByIdWithEventsAsync(endTripRequest.tripId);

            if (trip is null)
            {
                throw new NotFoundException("The trip was not found.");
            }

            if (trip.DriverId != currentUser.Id.Value)
            {
                throw new UnauthorizedException("You are not allowed to end another driver's trip.");
            }

            if (trip.Status != TripStatus.InProgress)
            {
                throw new ConflictException("This trip is already completed.");
            }

            var scoreRules = await scoreRuleRepository.GetAllActiveAsync();
            double score = scoreCalculator.CalculateTripScore(trip.DrivingEvents, scoreRules);

            trip.DistanceKm = endTripRequest.DistanceKm;
            trip.Score = score;
            trip.Status = TripStatus.Completed;
            trip.EndedAt = DateTime.UtcNow;

            await tripRepository.EndAsync(trip);

            return TripMapping.ToDto(trip);
        }

        public async Task<TripDetailsDto> GetDetailsByIdAsync(int id)
        {
            if (currentUser.Id is null)
            {
                throw new UnauthorizedException("User is not authenticated.");
            }

            var trip = await tripRepository.GetDetailsByIdAsync(id);

            if (trip is null)
            {
                throw new NotFoundException("The trip was not found.");
            }

            bool canViewAll = string.Equals(currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                           || string.Equals(currentUser.Role, "SafetyManager", StringComparison.OrdinalIgnoreCase);

            if (!canViewAll && trip.DriverId != currentUser.Id.Value)
            {
                throw new UnauthorizedException("You are not allowed to view this trip.");
            }

            return trip.ToDetailsDto();
        }
    }
}
 