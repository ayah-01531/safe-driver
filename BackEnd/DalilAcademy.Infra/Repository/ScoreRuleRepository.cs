using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;


namespace SafeDrive.Infra.Repository
{
    public class ScoreRuleRepository(AppDbContext dbContext) : IScoreRuleRepository
    {

       
        public async Task<List<ScoreRule>> GetAllActiveAsync()
        {
            return await dbContext.ScoreRules.Where(s=>s.IsActive==true).ToListAsync();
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
        public  async Task<ScoreRule?> GetByIdAsync(int id)
        {
            return await dbContext.ScoreRules.FindAsync(id);
        }

        public  async Task<List<ScoreRule>> GetScoreRulesAsync()
        {
            return await dbContext.ScoreRules.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
        }

       
        
    }
}
