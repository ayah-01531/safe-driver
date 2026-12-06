
using FluentValidation;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;

namespace SafeDrive.Core.Validators
{
    public class CreateDrivingEventRequestValidator
        : AbstractValidator<CreateDrivingEventRequestDto>
    {
        public CreateDrivingEventRequestValidator()
        {
            RuleFor(x => x.TripId)
                .GreaterThan(0)
                .WithMessage("Trip ID must be greater than zero.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Invalid driving event type.");

            RuleFor(x => x.Severity)
                .IsInEnum()
                .WithMessage("Invalid event severity.");

            RuleFor(x => x.SpeedKmh)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Speed cannot be negative.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Invalid latitude.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Invalid longitude.");
        }
    }
}
