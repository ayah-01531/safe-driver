using FluentValidation;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Core.Validators;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class ScoreRuleService(IScoreRuleRepository ScoreRuleRepository, IValidator<ScorRuleUpdateDTOs> updateValidator) : IScoreRuleService
    {
        public async  Task<List<ScoreRuleResponseDtOs>> GetAllAsync()
        {
            var rules = await ScoreRuleRepository.GetScoreRulesAsync();
            return rules.Select(r => r.ToDto()).ToList();
        }

        public  async Task<ScoreRuleResponseDtOs> GetById(int id)
        {
            var rule = await ScoreRuleRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Score rule {id} was not found.");

            return rule.ToDto();
        }

        public async Task Update(int id, ScorRuleUpdateDTOs dto)
        {
            await updateValidator.ValidateAndThrowAsync(dto);

            var rule = await ScoreRuleRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Score rule {id} was not found.");

            rule.UpdateFromDto(dto);

            await ScoreRuleRepository.UpdateAsync(rule);
        }
    }
}
