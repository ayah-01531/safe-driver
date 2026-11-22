
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Service
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public async Task<UserProfile.UserProfileResponseDto?> GetProfileAsync(int userId)
        {
            var user = await userRepository.GetByIdAsync(userId);

            if (user == null)
                return null;

            return ToProfileDto(user);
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
    string photoUrl)
{
    var user = await userRepository.GetByIdAsync(userId);

    if (user == null)
        return null;

    user.PhotoUrl = photoUrl;

    await userRepository.UpdateAsync(user);

    return ToProfileDto(user);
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
                user.JoinedAt
            );
        }
    }
}
