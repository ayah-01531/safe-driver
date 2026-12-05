using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;

namespace SafeDrive.Core.Mappings
{
    public static class DrivingEventMappings
    {
        public static DrivingEventResponseDto ToDto(this DrivingEvent drivingEvent) { 
        
            return new DrivingEventResponseDto( 
                    drivingEvent.Id,
                    drivingEvent.TripId,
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

        public static DrivingEventListItemDto ToListItemDto(this DrivingEvent e) => new(
            e.Id,
            e.TripId,
            e.Trip.Driver.FullName,
            e.Trip.Vehicle.PlateNumber,
            e.Type, e.Severity, e.SpeedKmh,
            e.Latitude, e.Longitude, e.OccurredAt,
            e.ReviewStatus, e.IsDisputed);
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
