using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverController(IDriverService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<DriverResponse>>>GetAll([FromQuery]DriverQuery query)
        {
            return Ok(await service.GetDriverAsync(query));
        }
    }
}
