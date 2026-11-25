using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController(IUserService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return Ok(await service.GetUsersAsync(search, page, pageSize));
        }

        [HttpPut("{id:int}/role")]
        public async Task<IActionResult> ChangeRole(
            int id,
            [FromBody] AdminUsers.ChangeUserRoleDto request)
        {
            return Ok(await service.ChangeUserRoleAsync(id, request));
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            await service.DeactivateUserAsync(id);

            return NoContent();
        }
    }
}
