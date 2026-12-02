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
        [HttpPost]
        public async Task<ActionResult<DrivingEventResponseDto>> Create(
           int tripId, CreateDrivingEventRequestDto request)
        {
            var created = await service.Create(tripId, request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<DrivingEventResponseDto>> GetById(int tripId, int id)
           => Ok(await service.GetByIdAsync(id));
    }
}
