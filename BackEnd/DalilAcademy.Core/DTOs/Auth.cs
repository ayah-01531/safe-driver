using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class Auth
    {
        public record LoginRequestDto(string Email, string Password);
        public record LoginResponseDto(string Token, DateTime ExpiresA, bool MustChangePassword = false);

        public record AdminCreateUserDto(
            string FullName,
            string Email,
            string PhoneNumber,
            int RoleId,
            string TemporaryPassword
        );

        public record CreatedUserResponseDto(
            int Id,
            string FullName,
            string Email,
            string PhoneNumber,
            int RoleId,
            bool MustChangePassword
        );

        public record ChangePasswordDto(
            string Email,
            string CurrentPassword,
            string NewPassword
        );
    }
}