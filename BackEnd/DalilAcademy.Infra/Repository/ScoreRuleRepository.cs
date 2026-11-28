using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Repository
{
    public class ScoreRuleRepository(AppDbContext dbContext) : IScoreRuleRepository
    {

        public async Task<List<ScoreRule>> GetAllAsync() {
            return await dbContext.ScoreRules.ToListAsync();
        }
        public async Task<List<ScoreRule>> GetAllActiveAsync()
        {
            return await dbContext.ScoreRules.Where(s=>s.IsActive==true).ToListAsync();
        }

        public async Task<ScoreRule?> GetByIdAsync(int id) {
            return await dbContext.ScoreRules.FirstOrDefaultAsync(sc => sc.Id == id);
        }
        public async Task<ScoreRule?> UpdateAsync(ScoreRule scoreRule)
        {
            var existingScoreRule = await dbContext.ScoreRules
                .FindAsync(scoreRule.Id);

            if (existingScoreRule == null)
                return null;

            dbContext.Entry(existingScoreRule).CurrentValues.SetValues(scoreRule);

            await dbContext.SaveChangesAsync();

            return existingScoreRule;
        }
        public async Task<bool> DeleteAsync(int ScoreRuleId) {
            var score = await dbContext.ScoreRules.FindAsync(ScoreRuleId);

            if (score == null)
                return false;

            dbContext.ScoreRules.Remove(score);

            await dbContext.SaveChangesAsync();

            return true;

        }
        public async Task<bool> SetActiveStatusAsync(int scoreRuleId, bool isActive)
        {
            var scoreRule = await dbContext.ScoreRules.FindAsync(scoreRuleId);

            if (scoreRule == null)
                return false;

            if (scoreRule.IsActive == isActive)
                return true;

            scoreRule.IsActive = isActive;

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
