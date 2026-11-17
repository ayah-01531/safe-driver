using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class DrivingEvent
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public EventType Type { get; set; }
        public EventSeverity Severity { get; set; }
        public double SpeedKmh { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
        public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.New;

        // Dispute & Review fields
        public bool IsDisputed { get; set; } = false; 
        public string? DisputeReason { get; set; }
        public DateTime? DisputedAt { get; set; }
        public string? ReviewNote { get; set; }
        public int? ReviewedById { get; set; }
        public DateTime? ReviewedAt { get; set; }

        // Navigation Properties
        public Trip Trip { get; set; } = null!;
        public User? ReviewedBy { get; set; }
        public List<CoachingSession> CoachingSessions { get; set; } = new List<CoachingSession>();
    }
}
