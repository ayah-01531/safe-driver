using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Mappings
{
   public static class ScoreRuleMappings
    {
        public static ScoreRuleResponseDtOs ToDto(this ScoreRule rule) => new(
            rule.Id,
            rule.EventType,
            rule.PenaltyPoints,
            rule.IsActive);

        public static void UpdateFromDto(this ScoreRule rule, ScorRuleUpdateDTOs dto)
        {
            rule.PenaltyPoints = dto.PenaltyPoints;
            rule.IsActive = dto.IsActive;
        }
    }
}
