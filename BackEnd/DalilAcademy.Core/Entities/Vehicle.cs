using SafeDrive.Core.DTOs;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public VehicleType Type { get; set; }
        public int Year { get; set; }
        public string? PhotoUrl { get; set; }

        // Navigation Properties
        public List<Trip> Trips { get; set; } = new List<Trip>();

        public VehicleResponse? ToDto()
        {
            throw new NotImplementedException();
        }
    }
}
