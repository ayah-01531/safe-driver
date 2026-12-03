using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.Core.Service
{
    public interface IDrivingEventService
    {
        Task<DrivingEventResponseDto> DisputeAsync(int eventId, DisputeDrivingEventRequestDto disputeDrivingEventRequestDto);

        Task<DrivingEventResponseDto> ReviewAsync(int eventId, ReviewDrivingEventRequestDto disputeDrivingEventRequestDto);
    }
}
