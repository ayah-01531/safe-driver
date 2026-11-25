using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;


namespace SafeDrive.Core.Mappings
{
    public static class VehicleMappings
    {

        public static VehicleResponse ToDto(
      this Vehicle vehicle) => new(
          vehicle.Id,
          vehicle.PlateNumber,
           vehicle.Model,
           vehicle.Type,
           vehicle.Year,
           vehicle.PhotoUrl);



        public static Vehicle ToEntity(this CreateVehicleRequest dto) => new()
        {
            PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant(),
            Model = dto.Model.Trim(),
            Type = dto.Type,
            Year = dto.Year
        };
        public static void UpdateFromDto(this Vehicle vehicle, UpdateVehicleRequest dto)
        {
            vehicle.PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant();
            vehicle.Model = dto.Model.Trim();
            vehicle.Type = dto.Type;
            vehicle.Year = dto.Year;
        }
    }
}
