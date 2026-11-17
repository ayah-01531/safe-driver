using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class DriverScoreHistory
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public DateOnly Date { get; set; } 
        public double Score { get; set; }

        // Navigation Property
        public User Driver { get; set; } = null!;
    }
}
