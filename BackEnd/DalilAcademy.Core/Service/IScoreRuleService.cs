using SafeDrive.Core.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using  SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IScoreRuleService
    {
        Task<List<ScoreRuleResponseDtOs>> GetAllAsync();
        Task<ScoreRuleResponseDtOs> GetById(int id);
        Task Update(int id, ScorRuleUpdateDTOs dto);
    }
}
