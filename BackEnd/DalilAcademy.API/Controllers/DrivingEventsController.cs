using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrivingEventsController (IDrivingEventService service) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Driver")]

        public async Task<ActionResult<DrivingEventResponseDto>> Create( int tripId, CreateDrivingEventRequestDto request)
        {
            var created = await service.Create(tripId, request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DrivingEventResponseDto>> GetById(int tripId, int id)
        {
            return Ok(await service.GetByIdAsync(id));
        }
        [HttpGet("events")]
        [Authorize(Roles = "Admin,Driver")]
        public async Task<ActionResult<PagedResult<DrivingEventListItemDto>>> GetAll([FromQuery] DrivingEventQuery query)
        {
            return Ok(await service.GetAllAsync(query));
        }
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await service.DeleteAsync(id);
            return NoContent(); 
        }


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
