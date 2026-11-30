using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Core.Service
{
    public interface ITripService
    {
    
        Task<TripResponseDto> StartAsync(StartTripRequestDto startTripRequest);

        Task<TripResponseDto> EndAsync(EndTripRequestDto endTripRequest);

        Task<TripDetailsDto> GetDetailsByIdAsync(int id);
    }
}
