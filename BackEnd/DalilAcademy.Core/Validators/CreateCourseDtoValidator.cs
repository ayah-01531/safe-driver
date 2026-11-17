using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Courses;

namespace SafeDrive.Core.Validators
{
    public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
    {
        public CreateCourseDtoValidator()
        {
            RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

            RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be zero or more.");

            RuleFor(x => x.InstructorId)
            .GreaterThan(0);
        }
    }
}
