using FluentValidation;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Validators

{
    public class UpdateScoreRuleValidator:AbstractValidator<ScorRuleUpdateDTOs>
    {
        public UpdateScoreRuleValidator()
        {
            RuleFor(v => v.PenaltyPoints).GreaterThanOrEqualTo(0);
            RuleFor(v => v.Event).IsInEnum();

        }
    }
}
