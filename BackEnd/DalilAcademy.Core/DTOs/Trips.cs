using SafeDrive.Core.Enums;
using static SafeDrive.Core.DTOs.DrivingEvent;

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


    }
}
