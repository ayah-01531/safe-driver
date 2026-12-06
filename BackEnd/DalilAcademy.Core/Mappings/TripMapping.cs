using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Core.Mappings
{
    public static class TripMapping
    {
        public static TripResponseDto ToDto(Trip trip) {
            return new TripResponseDto(trip.Id,
                trip.DriverId,
                trip.VehicleId,
                trip.StartedAt,
                trip.EndedAt,
                trip.DistanceKm,
                trip.Score,
                trip.Status);   
        }

        public static TripListItemDto ToListItemDto(this Trip trip) => new(
            trip.Id,
            trip.DriverId,
            trip.Driver?.FullName,
            trip.VehicleId,
            trip.Vehicle?.PlateNumber,
            trip.StartedAt,
            trip.EndedAt,
            trip.DistanceKm,
            trip.Score,
            trip.Status
        );

        public static TripDetailsDto ToDetailsDto(this Trip trip) => new(
            trip.Id,
            trip.DriverId,
            trip.Driver?.FullName ?? string.Empty,
            trip.VehicleId,
            trip.Vehicle?.PlateNumber ?? string.Empty,
            trip.StartedAt,
            trip.EndedAt,
            trip.DistanceKm,
            trip.Score,
            trip.Status,
            trip.DrivingEvents
                .Select(e => e.ToDto()) 
                .ToList()
        );


    }
}
