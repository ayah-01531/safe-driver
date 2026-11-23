using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class VehicleMappings
    {
       

        public static void UpdateFromDto(this Vehicle vehicle, UpdateVehicleRequest dto)
        {
            vehicle.PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant();
            vehicle.Model = dto.Model.Trim();
            vehicle.Type = dto.Type;
            vehicle.Year = dto.Year;
        }
    }
}
