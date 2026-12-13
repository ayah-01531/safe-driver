using FluentValidation;
using SafeDrive.Core.DTOs;
﻿using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;


namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository DrivingEventRepository,
        ICurrentUser currentUser,
        ITripRepository tripRepository,
        IValidator<CreateDrivingEventRequestDto>validator,
        IValidator<DrivingEventQuery> queryValidator,
        IScoreRuleRepository scoreRuleRepository,
        IScoreCalculator scoreCalculator,
        INotificationService notificationService
                                    ) : IDrivingEventService
    {
        public async Task<PagedResult<DrivingEventListItemDto>> GetAllAsync(DrivingEventQuery query)
        {
            if (currentUser.Id is null)
            {
                throw new UnauthorizedException("User is not authenticated.");
            }

            await queryValidator.ValidateAndThrowAsync(query);

            int? driverId = query.DriverId;

            if (currentUser.Role == "Driver")
            {
                driverId = currentUser.Id.Value;
            }

            var (items, total) = await DrivingEventRepository.GetAllAsync(query, driverId);

            var response = items.Select(e => e.ToListItemDto()).ToList();

            return new PagedResult<DrivingEventListItemDto>(response, total, query.Page, query.PageSize);
        }
        public async Task<DrivingEventResponseDto> Create(int tripId, CreateDrivingEventRequestDto dto)
        {
            await validator.ValidateAndThrowAsync(dto);

            var trip = await tripRepository.getByIdAsync(tripId)
                ?? throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.DriverId != currentUser.Id)
                throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.Status != TripStatus.InProgress)//409
                throw new ConflictException("Events can only be added to a trip that is in progress.");

            var entity = dto.ToEntity(tripId);
            var saved = await DrivingEventRepository.CreateDriverEventsAsync(entity);

            if (dto.Severity == EventSeverity.High)
            {
                await notificationService.NotifySafetyManagersAsync(new NotificationRequestDto(
                    Title: "High-Severity Driving Event",
                    Message: $"Driver Id {currentUser.Id} recorded a high-severity {dto.Type} event on trip #{dto.TripId}.",
                    Link: $"/events/{saved.Id}"
                ));
            }

            return saved.ToDto();
        }
        public async Task<DrivingEventResponseDto> GetByIdAsync(int id)
        {
            var drivingEvent = await DrivingEventRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Driving event {id} was not found.");

            if (drivingEvent.Trip.DriverId != currentUser.Id)
                throw new NotFoundException($"Driving event {id} was not found.");

            return drivingEvent.ToDto();
        }
        public async Task DeleteAsync(int id)
        {
            var drivingEvent = await DrivingEventRepository.GetByIdAsync(id);

            if (drivingEvent is null)
            {
                throw new NotFoundException("The driving event was not found.");
            }

            await DrivingEventRepository.DeleteAsync(drivingEvent);
        }
        public async Task<DrivingEventResponseDto> DisputeAsync(int eventId, DisputeDrivingEventRequestDto disputeDrivingEventRequestDto) {
            if (currentUser.Id is null || currentUser.Role != "Driver") {
                throw new UnauthorizedException("You are not authorized");
            }
            
            var drivingEvent = await DrivingEventRepository.GetByIdAsync(eventId);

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

            await DrivingEventRepository.UpdateAsync(drivingEvent);

            await notificationService.NotifySafetyManagersAsync(new NotificationRequestDto(
                Title: "New Event Dispute Submitted",
                Message: $"Driver Id {currentUser.Id} submitted a dispute for {drivingEvent.Type} event (#{drivingEvent.Id}).",
                Link: $"/disputes/{drivingEvent.Id}"
            ));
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
            var drivingEvent = await DrivingEventRepository.GetByIdAsync(eventId);

            if (drivingEvent is null)
            {
                throw new NotFoundException("The Event is not found");
            }

            drivingEvent.ReviewedAt = DateTime.UtcNow;
            drivingEvent.ReviewedById = currentUser.Id.Value;
            drivingEvent.ReviewNote = reviewDrivingEventRequestDto.ReviewNote?.Trim();
            drivingEvent.ReviewStatus = reviewDrivingEventRequestDto.ReviewStatus;

            await DrivingEventRepository.UpdateAsync(drivingEvent);

            var trip = await tripRepository.GetByIdWithEventsAsync(drivingEvent.TripId);
            if (trip is not null && trip.Status == TripStatus.Completed)
            {
                var activeRules = await scoreRuleRepository.GetAllActiveAsync();
                trip.Score = scoreCalculator.CalculateTripScore(trip.DrivingEvents, activeRules);
                await tripRepository.EndAsync(trip); // this makes update 
            }

            var decisionText = drivingEvent.ReviewStatus == ReviewStatus.Accepted ? "approved" : "rejected";

            await notificationService.NotifyUserAsync(currentUser.Id.Value, new NotificationRequestDto(
                Title: $"Dispute {decisionText} ",
                Message: $"Your dispute for {drivingEvent.Type} event (#{drivingEvent.Id}) has been {decisionText}.",
                Link: $"/my-events/{drivingEvent.Id}"
            ));
            return drivingEvent.ToDto();

        }

    }
}
