using FluentValidation;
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
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository DrivingEventRepository,ICurrentUser currentUser,ITripRepository tripRepository,IValidator<CreateDrivingEventRequestDto>validator) : IDrivingEventService
    {
        public async Task<DrivingEventResponseDto> Create(int tripId, CreateDrivingEventRequestDto dto)
        {
            await validator.ValidateAndThrowAsync(dto);

            var trip = await tripRepository.getByIdAsync(tripId)//404
                ?? throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.DriverId != currentUser.Id)//404
                throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.Status != TripStatus.InProgress)//409
                throw new ConflictException("Events can only be added to a trip that is in progress.");

            var entity = dto.ToEntity(tripId);
            var saved = await DrivingEventRepository.CreateDriverEventsAsync(entity);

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
    }
}
