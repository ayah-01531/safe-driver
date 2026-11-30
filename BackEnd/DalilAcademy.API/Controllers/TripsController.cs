using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController (ITripService service) : ControllerBase
    {
        [Authorize(Roles = "Driver")]
        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartTripRequestDto startTripRequest)
        {
            var trip = await service.StartAsync(startTripRequest);
            return StatusCode(StatusCodes.Status201Created, trip);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<PagedResult<TripListItemDto>>> GetAll([FromQuery] TripQuery query)
        {
            var result = await service.GetAllAsync(query);
            return Ok(result);
        }

        [Authorize(Roles = "Driver")]
        [HttpPatch("end")]
        public async Task<IActionResult> End([FromBody] EndTripRequestDto endTripRequest)
        {
            var trip = await service.EndAsync(endTripRequest);
            return Ok(trip);
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TripDetailsDto>> GetDetails(int id)
        {
            var trip = await service.GetDetailsByIdAsync(id);
            return Ok(trip);
        }
    }
}
