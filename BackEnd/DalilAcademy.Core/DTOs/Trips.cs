using SafeDrive.Core.Enums;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;
//using static SafeDrive.Core.DTOs.;

namespace SafeDrive.Core.DTOs
{
    public class Trips
    {
        public record StartTripRequestDto(int VehicleId);

        public record TripResponseDto(
            int Id,
            int DriverId,
            int VehicleId,
            DateTime StartedAt,
            DateTime? EndedAt,
            double DistanceKm,
            double Score,
            TripStatus Status
        );

        public record TripDetailsDto(
            int Id,
            int DriverId,
            string DriverName,
            int VehicleId,
            string PlateNumber,
            DateTime StartedAt,
            DateTime? EndedAt,
            double DistanceKm,
            double Score,
            TripStatus Status,
            List<DrivingEventResponseDto> DrivingEvents
        );


        //public record EndTripResponseDto(
        //    int Id,
        //    DateTime StartedAt,
        //    DateTime EndedAt,
        //    double DistanceKm,
        //    double Score,
        //    TripStatus Status
        //);


        public record EndTripRequestDto(int tripId, double DistanceKm);

        public record UpdateTripDto(int DriverId, int VehicleId, DateTime StartedAt, DateTime? EndedAt, double DistanceKm, double Score, TripStatus Status);

        public record TripQuery(
         int Page = 1,
         int PageSize = 10,
         int? DriverId = null,
         int? VehicleId = null,
         DateTime? FromDate = null,
         DateTime? ToDate = null,
         double? MinScore = null,
         double? MaxScore = null,
         TripStatus? Status = null,
         string? Search = null,
         string SortBy = "StartedAt",
         bool Desc = true);
    }


    public record TripListItemDto(
        int Id,
        int DriverId,
        string? DriverName,
        int VehicleId,
        string? VehiclePlateNumber,
        DateTime StartedAt,
        DateTime? EndedAt,
        double DistanceKm,
        double Score,
        TripStatus Status
    );
}
