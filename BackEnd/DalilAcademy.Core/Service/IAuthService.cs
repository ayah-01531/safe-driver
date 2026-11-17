using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.Auth;

namespace SafeDrive.Core.Service
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }
}
