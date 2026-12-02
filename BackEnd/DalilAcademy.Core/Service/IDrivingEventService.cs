using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface IDrivingEventService
    {
        Task<DrivingEventResponseDto> Create(int tripId, CreateDrivingEventRequestDto dto);
        Task<DrivingEventResponseDto> GetByIdAsync(int id);
        Task<PagedResult<DrivingEventResponseDto>> GetAllAsync(DrivingEventQuery query);
        Task DeleteAsync(int id);


    }
}
