using FluentValidation;
using SafeDrive.Core.DTOs;
using static SafeDrive.Core.DTOs.ScoreRuleDTOs;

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
