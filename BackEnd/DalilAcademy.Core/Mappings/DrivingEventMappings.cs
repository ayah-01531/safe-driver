using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class DrivingEventMappings
    {
        public static DrivingEventResponseDto ToDto(this DrivingEvent drivingEvent) { 
        
            return new DrivingEventResponseDto( 
                    drivingEvent.Id,
                    drivingEvent.TripId,
                    drivingEvent.Trip.Driver.FullName,
                    drivingEvent.Trip.Vehicle.PlateNumber,
                    drivingEvent.Type,
                    drivingEvent.Severity,
                    drivingEvent.SpeedKmh,
                    drivingEvent.Latitude,
                    drivingEvent.Longitude,
                    drivingEvent.OccurredAt.ToUniversalTime(),
                    drivingEvent.ReviewStatus,
                    drivingEvent.IsDisputed
                );
        }
        public static DrivingEvent ToEntity(this CreateDrivingEventRequestDto dto, int tripId) => new()
        {
            TripId = tripId,
            Type = dto.Type,
            Severity = dto.Severity,
            SpeedKmh = dto.SpeedKmh,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            OccurredAt = DateTime.UtcNow,
            ReviewStatus = ReviewStatus.New
        };

    }
}
