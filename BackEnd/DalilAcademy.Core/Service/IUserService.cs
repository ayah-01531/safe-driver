using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IUserService
    {
        Task<PagedResult<AdminUsers.AdminUserResponseDto>> GetUsersAsync(string? search, int page, int pageSize);

        Task<AdminUsers.AdminUserResponseDto> ChangeUserRoleAsync(
            int userId,
            AdminUsers.ChangeUserRoleDto request
        );

        Task DeactivateUserAsync(int userId);

        Task<UserProfile.UserProfileResponseDto> GetProfileAsync(int userId);

        Task<UserProfile.UserProfileResponseDto> UpdateProfileAsync(
            int userId,
            UserProfile.UpdateUserProfileDto request
        );

        Task<UserProfile.UserProfileResponseDto> UpdateProfilePhotoAsync(
            int userId,
            Stream photoStream,
            string fileName,
            string contentType,
            long fileLength
        );
    }
}
