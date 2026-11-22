
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service
{
    public interface IUserService
    {
        Task<UserProfile.UserProfileResponseDto?> GetProfileAsync(int userId);

        Task<UserProfile.UserProfileResponseDto?> UpdateProfileAsync(
            int userId,
            UserProfile.UpdateUserProfileDto request
        );

        Task<UserProfile.UserProfileResponseDto?> UpdateProfilePhotoAsync(
            int userId,
            string photoUrl
        );
    }
}
