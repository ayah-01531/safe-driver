using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string? LicenceNumber { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public double CurrentScore { get; set; } = 100.0;
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;

        // Navigation Properties
        public Role Role { get; set; } = null!;
        public List<Trip> Trips { get; set; } = new List<Trip>();
        public List<CoachingSession> DriverCoachingSessions { get; set; } = new List<CoachingSession>();
        public List <CoachingSession> ManagerCoachingSessions { get; set; } = new List<CoachingSession>();
        public List<DrivingEvent> ReviewedEvents { get; set; } = new List<DrivingEvent>();
        public List<Notification> Notifications { get; set; } = new List<Notification>();
        public List<DriverScoreHistory> ScoreHistories { get; set; } = new List<DriverScoreHistory>();
    }
}
