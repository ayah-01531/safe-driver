using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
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
        ICurrentUser currentUser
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

            if (currentUser.Id.Value != drivingEvent.Trip.DriverId)
            {
                throw new UnauthorizedException("You are not authorized");
            }

            if (drivingEvent.IsDisputed || drivingEvent.ReviewStatus == ReviewStatus.Dismissed)
            {
                throw new ConflictException("This event has already been disputed or dismissed.");
            }


            drivingEvent.IsDisputed = true;
            drivingEvent.DisputedAt = DateTime.UtcNow;
            drivingEvent.DisputeReason = disputeDrivingEventRequestDto.DisputeReason.Trim();
            drivingEvent.ReviewStatus = ReviewStatus.Disputed;

            await drivingEventRepository.UpdateAsync(drivingEvent);
         
           return drivingEvent.ToDto();

        }
    }
}
