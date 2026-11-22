
using System;

namespace SafeDrive.Core.DTOs
{
    public class UserProfile
    {
        public record UserProfileResponseDto(
            int Id,
            string FullName,
            string Email,
            string PhoneNumber,
            string? PhotoUrl,
            string? LicenceNumber,
            DateTime JoinedAt
        );

        public record UpdateUserProfileDto(
            string FullName,
            string PhoneNumber,
            string? LicenceNumber
        );
    }
}
