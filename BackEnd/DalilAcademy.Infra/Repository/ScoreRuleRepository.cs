using Microsoft.Extensions.Logging;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.ScoreRuleDTOs;
using Microsoft.EntityFrameworkCore;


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
