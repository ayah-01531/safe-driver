using SafeDrive.Core.Repository;
using SafeDrive.Core.Security;
using SafeDrive.Core.Service;
using SafeDrive.Core.Exceptions;
using static SafeDrive.Core.DTOs.Auth;

namespace SafeDrive.Infra.Service
{
    public class AuthService(
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens) : IAuthService
    {
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);
            // Same message for "no such user" and "wrong password" — never reveal which
            if (user is null || !hasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password."); // → 401
            var (token, expiresAt) = tokens.CreateToken(user);
            return new LoginResponseDto(token, expiresAt);
        }
    }
}
