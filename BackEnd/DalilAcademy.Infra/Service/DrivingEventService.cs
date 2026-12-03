using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository drivingEventRepository,
        ICurrentUser currentUser,
        ITripRepository tripRepository,
        IScoreRuleRepository scoreRuleRepository,
        IScoreCalculator scoreCalculator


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
            if (drivingEvent.OccurredAt < DateTime.UtcNow.AddDays(-7))
            {
                throw new BadRequestException("You can only dispute an event within 7 days of its occurrence.");
            }

            drivingEvent.IsDisputed = true;
            drivingEvent.DisputedAt = DateTime.UtcNow;
            drivingEvent.DisputeReason = disputeDrivingEventRequestDto.DisputeReason.Trim();
            drivingEvent.ReviewStatus = ReviewStatus.Disputed;

            await drivingEventRepository.UpdateAsync(drivingEvent);
         
           return drivingEvent.ToDto();

        }


        public async Task<DrivingEventResponseDto> ReviewAsync(int eventId, ReviewDrivingEventRequestDto reviewDrivingEventRequestDto)
        {
            if (currentUser.Id is null || currentUser.Role == "Driver")
            {
                throw new UnauthorizedException("You are not authorized");
            }
            if (reviewDrivingEventRequestDto.ReviewStatus != ReviewStatus.Accepted && reviewDrivingEventRequestDto.ReviewStatus != ReviewStatus.Dismissed)
            {
                throw new BadRequestException("Invalid review status.");
            }


            if (reviewDrivingEventRequestDto.ReviewStatus == ReviewStatus.Dismissed &&
                string.IsNullOrWhiteSpace(reviewDrivingEventRequestDto.ReviewNote))
            {
                throw new BadRequestException("You must write the reason for dismiss.");
            }
            var drivingEvent = await drivingEventRepository.GetDrivingEventByIdAsync(eventId);

            if (drivingEvent is null)
            {
                throw new NotFoundException("The Event is not found");
            }

            drivingEvent.ReviewedAt = DateTime.UtcNow;
            drivingEvent.ReviewedById = currentUser.Id.Value;
            drivingEvent.ReviewNote = reviewDrivingEventRequestDto.ReviewNote?.Trim();
            drivingEvent.ReviewStatus = reviewDrivingEventRequestDto.ReviewStatus;

            await drivingEventRepository.UpdateAsync(drivingEvent);

            var trip = await tripRepository.GetByIdWithEventsAsync(drivingEvent.TripId);
            if (trip is not null && trip.Status == TripStatus.Completed)
            {
                var activeRules = await scoreRuleRepository.GetAllActiveAsync();
                trip.Score = scoreCalculator.CalculateTripScore(trip.DrivingEvents, activeRules);
                await tripRepository.EndAsync(trip); // this makes update 
            }
            return drivingEvent.ToDto();

        }

    }
}
