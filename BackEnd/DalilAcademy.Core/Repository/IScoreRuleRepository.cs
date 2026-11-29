using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Repository
{
    public interface IScoreRuleRepository
    {
        Task<List<ScoreRule>> GetAllActiveAsync();
        Task<ScoreRule> UpdateAsync(ScoreRule scoreRule);
        Task<bool> DeleteAsync(int ScoreRuleId);
        Task<bool> SetActiveStatusAsync(int scoreRuleId, bool isActive);
        Task<List<ScoreRule>> GetScoreRulesAsync();
        Task<ScoreRule?> GetByIdAsync(int id);
    }
}
