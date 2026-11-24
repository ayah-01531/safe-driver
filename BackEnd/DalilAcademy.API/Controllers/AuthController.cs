using System.Security.Claims;
using SafeDrive.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static SafeDrive.Core.DTOs.Auth;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto)
            => Ok(await auth.LoginAsync(dto));

        [HttpPost("admin/create-user")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CreatedUserResponseDto>> CreateUserByAdmin(AdminCreateUserDto dto)
        {
            var created = await auth.CreateUserByAdminAsync(dto);
            return CreatedAtAction(nameof(CreateUserByAdmin), new { id = created.Id }, created);
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                              ?? User.FindFirstValue("sub")
                              ?? User.FindFirstValue("userId");

            if (!int.TryParse(userIdValue, out var currentUserId))
                return Unauthorized();

            await auth.ChangePasswordAsync(currentUserId, dto);
            return Ok(new { message = "Password updated successfully." });
        }
    }
}