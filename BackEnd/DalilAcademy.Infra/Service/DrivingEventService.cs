using SafeDrive.Core.Entities;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository drivingEventRepository,
        ICurrentUser currentUser,
        ITripRepository tripRepository
        ) : IDrivingEventService
    {

        public async Task<DrivingEventResponseDto> DisputeAsync(int eventId, DisputeDrivingEventRequestDto disputeDrivingEventRequestDto) {
            if (currentUser.Id is null || currentUser.Role != "Driver") {
                throw new UnauthorizedException("You are not authorized");
            }
            
            var drivingEvent = await drivingEventRepository.GetDrivingEventByIdAsync(eventId);

            if (drivingEvent is null) {
                throw new NotFoundException("The Event is not found");
            }

            var trip = await tripRepository.getByIdAsync(drivingEvent.Id);
            if(trip is null)
            {
                throw new NotFoundException("the event is not assigned to any trip");
            }
            if (currentUser.Id.Value != trip.DriverId)
            {
                throw new UnauthorizedException("You are not authorized");
            }

            drivingEvent.IsDisputed = true;
            drivingEvent.DisputedAt = DateTime.Now;
            drivingEvent.DisputeReason = disputeDrivingEventRequestDto.DisputeReason;
            drivingEvent.ReviewStatus = Core.Enums.ReviewStatus.Disputed;

            await drivingEventRepository.UpdateAsync(drivingEvent);
         
           return drivingEvent.ToDto();

        }
    }
}
