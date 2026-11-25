using SafeDrive.Core.Entities;
﻿using SafeDrive.Core.DTOs;


namespace SafeDrive.Core.Mappings
{
    public static class Mappings
    {
        public static UserProfile.UserProfileResponseDto ToProfileDto(this User user)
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
