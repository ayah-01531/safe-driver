using System;
using System.Collections.Generic;
using System.Text;
using SafeDrive.Core.Enums;
namespace SafeDrive.Core.Entities
{
    public class CoachingSession
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public int ManagerId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string Topic { get; set; } = string.Empty;
        public CoachingSessionStatus Status { get; set; } = CoachingSessionStatus.Scheduled;
        public string? Notes { get; set; }

        // Navigation Properties
        public User Driver { get; set; } = null!;
        public User Manager { get; set; } = null!;
        public List<DrivingEvent> DrivingEvents { get; set; } = new List<DrivingEvent>();
    }
}
