using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public class ScoreRuleDTOs
    {
        public record ScoreRuleResponseDtOs(int Id, EventType Event, int PenaltyPoints, bool IsActive);
        public record ScorRuleUpdateDTOs( int PenaltyPoints, bool IsActive);
    }
}
