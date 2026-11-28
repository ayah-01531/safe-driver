using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,SafetyManager")]
    public class DashboardController(IDashboardService service) : ControllerBase
    {
        [HttpGet("kpis")]
        public async Task<IActionResult> GetKpis()
        {
            var kpis = await service.GetKpisAsync();
            return Ok(kpis);
        }

        [HttpGet("charts")]
        public async Task<IActionResult> GetCharts()
        {
            var charts = await service.GetChartsAsync();
            return Ok(charts);
        }
    }
}
