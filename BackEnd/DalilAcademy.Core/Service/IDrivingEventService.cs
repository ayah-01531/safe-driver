using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.Core.Service
{
    public interface IDrivingEventService
    {
        Task<DrivingEventResponseDto> Create(int tripId, CreateDrivingEventRequestDto dto);
        Task<DrivingEventResponseDto> GetByIdAsync(int id);
        Task<PagedResult<DrivingEventResponseDto>> GetAllAsync(DrivingEventQuery query);
        Task DeleteAsync(int id);

        Task<DrivingEventResponseDto> DisputeAsync(int eventId, DisputeDrivingEventRequestDto disputeDrivingEventRequestDto);

        Task<DrivingEventResponseDto> ReviewAsync(int eventId, ReviewDrivingEventRequestDto disputeDrivingEventRequestDto);
    }
}
