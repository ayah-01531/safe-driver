using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class DrivingEventDTOs { 
    public record CreateDrivingEventRequestDto(
        int TripId,
        EventType Type,
        EventSeverity Severity,
        double SpeedKmh,
        double Latitude,
        double Longitude
    );
    public record DrivingEventListItemDto(
    int Id,
    int TripId,
    string DriverName,
    string PlateNumber,
    EventType Type,
    EventSeverity Severity,
    double SpeedKmh,
    double Latitude,
    double Longitude,
    DateTime OccurredAt,
    ReviewStatus ReviewStatus,
    bool IsDisputed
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
    public record DrivingEventQuery(string? Search = null, EventType? Type = null, EventSeverity? Severity = null, ReviewStatus? Status = null,
                                     int? DriverId = null, int? LastDays = null, int Page = 1, int PageSize = 10);


    }

    public record TopEventTypeDto(EventType EventType, int Count);
}
