using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.CoachingSessions;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachingSessionsController(
        ICoachingSessionService service) : ControllerBase
    {
        [Authorize(Roles = "SafetyManager")]
        [HttpPost]
        public async Task<IActionResult> Schedule(
            [FromBody] ScheduleCoachingSessionRequestDto request)
        {
            var session = await service.ScheduleAsync(request);

            return StatusCode(
                StatusCodes.Status201Created, session);
        }

        [Authorize(Roles = "SafetyManager")]
        [HttpGet("my-sessions")]
        public async Task<IActionResult> GetMySessions()
        {
            var sessions = await service.GetMySessionsAsync();

            return Ok(sessions);
        }

        [Authorize(Roles = "SafetyManager")]
        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(
            int id,
            [FromBody] CompleteCoachingSessionRequestDto request)
        {
            var session = await service.CompleteAsync(id, request);

            return Ok(session);
        }

        [Authorize(Roles = "SafetyManager")]
        [HttpPatch("{id:int}/missed")]
        public async Task<IActionResult> MarkMissed(int id)
        {
            var session = await service.MarkMissedAsync(id);

            return Ok(session);
        }

        [Authorize(Roles = "Driver")]
        [HttpGet("my-upcoming")]
        public async Task<IActionResult> GetMyUpcoming()
        {
            var sessions = await service.GetMyUpcomingAsync();

            return Ok(sessions);
        }

        [Authorize(Roles = "SafetyManager")]
        [HttpGet("drivers/{driverId:int}/events")]
        public async Task<IActionResult> GetDriverEvents(int driverId)
        {
            var events = await service.GetDriverEventsAsync(driverId);

            return Ok(events);
        }
    }
}
