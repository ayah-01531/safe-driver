using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Repository
{
    public interface IScoreRuleRepository
    {
        Task<List<ScoreRule>> GetAllAsync();
        Task<List<ScoreRule>> GetAllActiveAsync();
        Task<ScoreRule?> GetByIdAsync(int id);
        Task<ScoreRule> UpdateAsync(ScoreRule scoreRule);
        Task<bool> DeleteAsync(int ScoreRuleId);
        Task<bool> SetActiveStatusAsync(int scoreRuleId, bool isActive);

    }
}
