using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;


namespace SafeDrive.Infra.Repository
{
    public class ScoreRuleRepository(AppDbContext dbContext) : IScoreRuleRepository
    {
        public  async Task<ScoreRule?> GetByIdAsync(int id)
        {
            return await dbContext.ScoreRules.FindAsync(id);
        }

        public  async Task<List<ScoreRule>> GetScoreRulesAsync()
        {
            return await dbContext.ScoreRules.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
        }

        public async Task UpdateAsync(ScoreRule score)
        {
            await dbContext.SaveChangesAsync();
        }
    }
}
