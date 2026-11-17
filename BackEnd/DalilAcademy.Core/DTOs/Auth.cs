using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class Auth
    {
        public record LoginRequestDto(string Email, string Password);
        public record LoginResponseDto(string Token, DateTime ExpiresA);
    }
}
