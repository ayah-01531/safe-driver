namespace SafeDrive.Core.DTOs
{
        public record CreateVehicleRequest(string PlateNumber, string Model, string Type, int Year, string? PhotoUrl);
        public record UpdateVehicleRequest( string PlateNumber, string Model, string Type, int Year, string? PhotoUrl);
        public record VehicleResponse(int Id, string PlateNumber, string Model, string Type, int Year, string? PhotoUrl);
  
}
