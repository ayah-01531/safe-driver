
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Mappings;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;


namespace SafeDrive.Infra.Service
{
    public class UserService(
        IUserRepository userRepository, IFileStorageService fileStorage) : IUserService
    {
        public async Task<List<AdminUsers.AdminUserResponseDto>> GetUsersAsync(string? search)
        {
            var users = await userRepository.GetUsersAsync(search);

            return users.Select(ToAdminUserDto).ToList();
        }

        public async Task<AdminUsers.AdminUserResponseDto> ChangeUserRoleAsync(
            int userId,
            AdminUsers.ChangeUserRoleDto request)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            var role = await userRepository.GetRoleByIdAsync(request.RoleId)
                ?? throw new NotFoundException("Role not found.");

            user.RoleId = role.Id;
            user.Role = role;

            await userRepository.UpdateAsync(user);

            return ToAdminUserDto(user);
        }

        public async Task DeactivateUserAsync(int userId)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            user.IsActive = false;

            await userRepository.UpdateAsync(user);
        }

        private static AdminUsers.AdminUserResponseDto ToAdminUserDto(
            SafeDrive.Core.Entities.User user)
        {
            return new AdminUsers.AdminUserResponseDto(
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.RoleId,
                user.Role.Name,
                user.IsActive,
                user.JoinedAt
            );
        }

        public async Task<UserProfile.UserProfileResponseDto> GetProfileAsync(int userId)
        {
            var user = await userRepository.GetByIdAsync(userId);

            return (user ?? throw new NotFoundException("User not found.")).ToProfileDto();
        }

        public async Task<UserProfile.UserProfileResponseDto> UpdateProfileAsync(
            int userId,
            UserProfile.UpdateUserProfileDto request)
        {
            var user = await userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found.");

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.LicenceNumber = request.LicenceNumber;

            await userRepository.UpdateAsync(user);

            return user.ToProfileDto();
        }

        public async Task<UserProfile.UserProfileResponseDto> UpdateProfilePhotoAsync(
            int userId,
            Stream photoStream,
            string fileName,
            string contentType,
            long fileLength)
        {
            var user = await userRepository.GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            var photoUrl = await fileStorage.SaveImageAsync(
                photoStream, fileName, contentType, fileLength, "profiles");

            user.PhotoUrl = photoUrl;

            try
            {
                await userRepository.UpdateAsync(user);
            }
            catch
            {
                fileStorage.DeleteImage(photoUrl);
                throw;
            }

            return user.ToProfileDto();
        }

    }
}
