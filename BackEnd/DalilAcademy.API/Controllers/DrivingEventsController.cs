using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.DrivingEvent;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrivingEventsController (IDrivingEventService service) : ControllerBase
    {

        [Authorize(Roles = "Driver")]
        [HttpPatch("{id:int}/dispute")]
        public async Task<ActionResult<DrivingEventResponseDto>> Dispute(
            int id,
            [FromBody] DisputeDrivingEventRequestDto request)
        {
            var updatedEvent = await service.DisputeAsync(id, request);
            return Ok(updatedEvent);
        }

        [Authorize(Roles = "Admin,SafetyManager")]
        [HttpPatch("{id:int}/review")]
        public async Task<ActionResult<DrivingEventResponseDto>> Review(
        int id,
        [FromBody] ReviewDrivingEventRequestDto request)
        {
            var updatedEvent = await service.ReviewAsync(id, request);
            return Ok(updatedEvent);
        }
    }
}
