using FluentValidation;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Core.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class VehicleService(IVehicleRepository VehicleRepository, IValidator<UpdateVehicleRequest> updateValidator ) : IVehicleService
    {
        public Task<VehicleResponse> CreateVehicle(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }

        public Task Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<VehicleResponse>> GetAll(int Page, int PageSize)
        {
            Page = Math.Max(Page, 1);
            PageSize = Math.Clamp(PageSize, 1, 10);
            return VehicleRepository.GetAll(Page, PageSize);

        }

        public async Task<VehicleResponse?> GetById(int id)
        {
            var Vehicle = await VehicleRepository.GetById(id) ?? throw new NotFoundException($"Vehicle {id} was not found.");

            return Vehicle.ToDto();
        }

        public async Task UpdateVehicle(int id , UpdateVehicleRequest dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);                    

            var Vehicle = await VehicleRepository.GetById(id)
                ?? throw new NotFoundException($"Vehicle {id} was not found.");

            Vehicle.UpdateFromDto(dto);

            await VehicleRepository.UpdateVehicle(Vehicle);

        }
    }
}
