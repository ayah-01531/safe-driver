using FluentValidation;
using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;

namespace SafeDrive.Core.Validators
{
   public  class DrivingEventQueryValidator : AbstractValidator<DrivingEventQuery>
    {
        public DrivingEventQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.LastDays).InclusiveBetween(1, 365).When(x => x.LastDays.HasValue);
            RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);
            RuleFor(x => x.Severity).IsInEnum().When(x => x.Severity.HasValue);
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
        }


    }
}
