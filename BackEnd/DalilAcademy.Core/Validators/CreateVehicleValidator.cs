using FluentValidation;
using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Validators
{
    public class CreateVehicleValidator: AbstractValidator<CreateVehicleRequest>
    {
        public CreateVehicleValidator()
        {
            RuleFor(x => x.PlateNumber)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Model)
                .NotEmpty()
                .MaximumLength(100);
            RuleFor(x => x.Type)
            .IsInEnum();
            RuleFor(x => x.Year)
            .InclusiveBetween(1990, DateTime.UtcNow.Year + 1);
        }

    }
}
