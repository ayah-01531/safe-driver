using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachingSessionsController(ICoachingSessionService service ) : ControllerBase
    {
    }
}
