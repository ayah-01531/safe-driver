using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class DrivingEvent
    {
        public record CreateDrivingEventRequestDto(
            int TripId,
            EventType Type,
            EventSeverity Severity,
            double SpeedKmh,
            double Latitude,
            double Longitude
        );

        public record DrivingEventResponseDto(
            int Id,
            int TripId,
            EventType Type,
            EventSeverity Severity,
            double SpeedKmh,
            double Latitude,
            double Longitude,
            DateTime OccurredAt,
            ReviewStatus ReviewStatus,
            bool IsDisputed
        );

        public record DrivingEventDetailsDto(
            int Id,
            int TripId,
            EventType Type,
            EventSeverity Severity,
            double SpeedKmh,
            double Latitude,
            double Longitude,
            DateTime OccurredAt,
            ReviewStatus ReviewStatus,
            bool IsDisputed,
            string? DisputeReason,
            DateTime? DisputedAt,
            string? ReviewNote,
            int? ReviewedById,
            string? ReviewedByName,
            DateTime? ReviewedAt
        );

        public record DisputeDrivingEventRequestDto(
            string DisputeReason
        );


        public record ReviewDrivingEventRequestDto(
            ReviewStatus ReviewStatus,
            string? ReviewNote
        );
    }
}
