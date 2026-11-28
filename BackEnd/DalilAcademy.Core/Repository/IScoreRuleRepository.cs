using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IScoreRuleRepository
    {
        Task<List<ScoreRule>> GetScoreRulesAsync();
        Task<ScoreRule?> GetByIdAsync(int id);
        Task UpdateAsync(ScoreRule score);
    }
}
