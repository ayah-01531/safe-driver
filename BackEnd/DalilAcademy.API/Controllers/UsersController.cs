
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService service) : ControllerBase
    {
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized();

            var profile = await service.GetProfileAsync(userId);

            if (profile == null)
                return NotFound("User not found.");

            return Ok(profile);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(
            [FromBody] UserProfile.UpdateUserProfileDto request)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return BadRequest("Full name and phone number are required.");
            }

            var profile = await service.UpdateProfileAsync(userId, request);

            if (profile == null)
                return NotFound("User not found.");

            return Ok(profile);
        }

        [HttpPost("me/photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMyPhoto(IFormFile file)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
                return Unauthorized();

            if (file == null || file.Length == 0)
                return BadRequest("Please select an image.");

            try
            {
                await using var stream = file.OpenReadStream();

                var profile = await service.UpdateProfilePhotoAsync(
                    userId,
                    stream,
                    file.FileName,
                    file.ContentType,
                    file.Length);

                if (profile == null)
                    return NotFound("User not found.");

                return Ok(profile);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
