using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class Trip
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public int VehicleId { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EndedAt { get; set; }
        public double DistanceKm { get; set; }
        public double Score { get; set; } = 100.0;
        public TripStatus Status { get; set; } = TripStatus.InProgress;

        // Navigation Properties
        public User Driver { get; set; } = null!;
        public Vehicle Vehicle { get; set; } = null!;
        public List<DrivingEvent> DrivingEvents { get; set; } = new List<DrivingEvent>();
    }
}
