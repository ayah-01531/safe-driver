using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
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


        //public static TripUpdateRequestDto(Trip trip) { }
    }
}
