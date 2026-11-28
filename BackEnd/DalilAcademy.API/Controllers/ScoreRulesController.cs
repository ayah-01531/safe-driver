using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles="Admin")]
    public class ScoreRulesController (IScoreRuleService service) : ControllerBase
    {
        [HttpGet]
        public async Task <ActionResult<List<ScoreRuleResponseDtOs>>> GetAll()
        {
            return Ok(await service.GetAllAsync());

        }
        [HttpGet("{id:int}")]
        public async Task <ActionResult<ScoreRuleResponseDtOs>>GetById(int id)
        {
            return Ok( await service.GetById(id));

        }
        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult>Update(int id,ScorRuleUpdateDTOs request)
        {
            await service.Update(id, request);
            return NoContent();
        }
    }
}
