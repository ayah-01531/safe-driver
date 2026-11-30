using FluentValidation;
using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.Core.Validators
{
    public class ScheduleCoachingSessionValidator
        : AbstractValidator<ScheduleCoachingSessionRequestDto>
    {
        public ScheduleCoachingSessionValidator()
        {
            RuleFor(x => x.DriverId)
                .GreaterThan(0)
                .WithMessage("A valid driver ID is required.");

            RuleFor(x => x.ScheduledAt)
                .Must(date => date > DateTimeOffset.UtcNow)
                .WithMessage("The session must be scheduled in the future.");

            RuleFor(x => x.Topic)
                .NotEmpty()
                .WithMessage("The session topic is required.");

            RuleFor(x => x.DrivingEventIds)
                .NotEmpty()
                .WithMessage("At least one driving event is required.");

            RuleForEach(x => x.DrivingEventIds)
                .GreaterThan(0)
                .WithMessage("Driving event IDs must be positive.");

            RuleFor(x => x.DrivingEventIds)
                .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate driving events are not allowed.");
        }
    }
}
