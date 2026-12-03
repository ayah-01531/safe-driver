using FluentValidation;
using SafeDrive.Core.DTOs;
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

namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository DrivingEventRepository,ICurrentUser currentUser,ITripRepository tripRepository,IValidator<CreateDrivingEventRequestDto>validator,IValidator<DrivingEventQuery> queryValidator) : IDrivingEventService
    {
        public async Task<PagedResult<DrivingEventResponseDto>> GetAllAsync(DrivingEventQuery query)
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

            var response = items.Select(e => e.ToDto()).ToList();

            return new PagedResult<DrivingEventResponseDto>(response, total, query.Page, query.PageSize);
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
            var full = await DrivingEventRepository.GetByIdAsync(saved.Id)
                  ?? throw new NotFoundException("The driving event was not found.");


            return full.ToDto();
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

    }
}
