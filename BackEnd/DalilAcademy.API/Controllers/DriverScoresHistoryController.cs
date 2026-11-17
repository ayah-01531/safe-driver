 using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverScoresHistoryController (IDriverScoreHistoryService service): ControllerBase
    {
    }
}
