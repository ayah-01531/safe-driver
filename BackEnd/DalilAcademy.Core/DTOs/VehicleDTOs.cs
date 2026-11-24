using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
        public record CreateVehicleRequest(string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
        public record UpdateVehicleRequest( string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
        public record VehicleResponse(int Id, string PlateNumber, string Model, VehicleType Type, int Year, string? PhotoUrl);
        public record VehicleQuery(int page = 1, int PageSize = 10, string? Search = null, VehicleType? Type = null, string SortBy = "plate", bool Desc = false);
  
}
