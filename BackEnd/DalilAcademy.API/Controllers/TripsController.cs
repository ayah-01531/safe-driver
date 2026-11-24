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
        [Authorize]
        public IActionResult start(StartTripRequestDto startTripRequest) {



            return Ok();
        }
    }
}
