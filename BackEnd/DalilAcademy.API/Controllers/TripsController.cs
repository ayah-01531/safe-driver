using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    }
}
