
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;


namespace SafeDrive.Infra.Service
{
    public class UserService(
        IUserRepository userRepository) : IUserService
    {
        public async Task<UserProfile.UserProfileResponseDto?> GetProfileAsync(int userId)
        {
            var user = await userRepository.GetByIdAsync(userId);

            return user == null ? null : ToProfileDto(user);
        }

        public async Task<UserProfile.UserProfileResponseDto?> UpdateProfileAsync(
            int userId,
            UserProfile.UpdateUserProfileDto request)
        {
            var user = await userRepository.GetByIdAsync(userId);

            if (user == null)
                return null;

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.LicenceNumber = request.LicenceNumber;

            await userRepository.UpdateAsync(user);

            return ToProfileDto(user);
        }

        public async Task<UserProfile.UserProfileResponseDto?> UpdateProfilePhotoAsync(
            int userId,
            Stream photoStream,
            string fileName,
            string contentType,
            long fileLength)
        {
            const long maxFileSize = 2 * 1024 * 1024;

            if (fileLength <= 0 || fileLength > maxFileSize)
                throw new ArgumentException("Image must be between 1 byte and 2 MB.");

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            var allowedTypes = new Dictionary<string, string>
            {
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".png"] = "image/png",
                [".webp"] = "image/webp"
            };

            if (!allowedTypes.TryGetValue(extension, out var expectedType) ||
                !string.Equals(contentType, expectedType, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only JPG, PNG, and WEBP images are allowed.");
            }

            byte[] header = new byte[12];
            int totalRead = 0;

            while (totalRead < header.Length)
            {
                int read = await photoStream.ReadAsync(
                    header.AsMemory(totalRead));

                if (read == 0)
                    break;

                totalRead += read;
            }

            if (totalRead < header.Length)
                throw new ArgumentException("Invalid image file.");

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
                throw new ArgumentException("File content does not match its image type.");

            var user = await userRepository.GetByIdAsync(userId);

            if (user == null)
                return null;

            var uploadFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "uploads", "profiles");

            Directory.CreateDirectory(uploadFolder);

            var generatedFileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadFolder, generatedFileName);
            var photoUrl = $"/uploads/profiles/{generatedFileName}";

            try
            {
                await using (var output = new FileStream(filePath, FileMode.CreateNew))
                {
                    await output.WriteAsync(header);
                    await photoStream.CopyToAsync(output);
                }

                user.PhotoUrl = photoUrl;
                await userRepository.UpdateAsync(user);

                return ToProfileDto(user);
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }
        }

        private static UserProfile.UserProfileResponseDto ToProfileDto(
            SafeDrive.Core.Entities.User user)
        {
            return new UserProfile.UserProfileResponseDto(
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.PhotoUrl,
                user.LicenceNumber,
                user.JoinedAt,
                user.Role.Name
            );
        }
    }
}


