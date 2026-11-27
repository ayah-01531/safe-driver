using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.ScoreRuleDTOs;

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
