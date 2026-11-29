using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators

{
    public class UpdateScoreRuleValidator:AbstractValidator<ScorRuleUpdateDTOs>
    {
        public UpdateScoreRuleValidator()
        {
            RuleFor(v => v.PenaltyPoints).InclusiveBetween(0, 100);
        }
    }
}
