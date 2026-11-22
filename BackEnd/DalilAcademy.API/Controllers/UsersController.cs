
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

    public class UsersController(
    IUserService service,
    IWebHostEnvironment environment) : ControllerBase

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

    const long maxFileSize = 2 * 1024 * 1024;

    if (file.Length > maxFileSize)
        return BadRequest("Image must be 2 MB or smaller.");

    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

    var allowedTypes = new Dictionary<string, string>
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp"
    };

    if (!allowedTypes.TryGetValue(extension, out var expectedContentType) ||
        !string.Equals(file.ContentType, expectedContentType,
            StringComparison.OrdinalIgnoreCase))
    {
        return BadRequest("Only JPG, PNG, and WEBP images are allowed.");
    }


byte[] header = new byte[12];


await using (var stream = file.OpenReadStream())
{
    int totalRead = 0;

    while (totalRead < header.Length)
    {
        int read = await stream.ReadAsync(
            header.AsMemory(totalRead));

        if (read == 0)
            break;

        totalRead += read;
    }

    if (totalRead < header.Length)
        return BadRequest("Invalid image file.");
}


bool isJpeg =
    header[0] == 0xFF &&
    header[1] == 0xD8 &&
    header[2] == 0xFF;

bool isPng =
    header[0] == 0x89 &&
    header[1] == 0x50 &&
    header[2] == 0x4E &&
    header[3] == 0x47 &&
    header[4] == 0x0D &&
    header[5] == 0x0A &&
    header[6] == 0x1A &&
    header[7] == 0x0A;

bool isWebp =
    header[0] == 0x52 &&
    header[1] == 0x49 &&
    header[2] == 0x46 &&
    header[3] == 0x46 &&
    header[8] == 0x57 &&
    header[9] == 0x45 &&
    header[10] == 0x42 &&
    header[11] == 0x50;

bool validSignature = extension switch
{
    ".jpg" or ".jpeg" => isJpeg,
    ".png" => isPng,
    ".webp" => isWebp,
    _ => false
};

if (!validSignature)
    return BadRequest("File content does not match its image type.");


    var currentProfile = await service.GetProfileAsync(userId);

    if (currentProfile == null)
        return NotFound("User not found.");

    var webRoot = environment.WebRootPath
        ?? Path.Combine(environment.ContentRootPath, "wwwroot");

    var uploadFolder = Path.Combine(webRoot, "uploads", "profiles");
    Directory.CreateDirectory(uploadFolder);

    var fileName = $"{Guid.NewGuid():N}{extension}";
    var filePath = Path.Combine(uploadFolder, fileName);

    await using (var stream = new FileStream(filePath, FileMode.CreateNew))
    {
        await file.CopyToAsync(stream);
    }

    var photoUrl = $"/uploads/profiles/{fileName}";

    try
    {
        var updatedProfile = await service.UpdateProfilePhotoAsync(
            userId, photoUrl);

        if (updatedProfile == null)
        {
            System.IO.File.Delete(filePath);
            return NotFound("User not found.");
        }

        return Ok(updatedProfile);
    }
    catch
    {
        System.IO.File.Delete(filePath);
        throw;
    }
}

    }
}
