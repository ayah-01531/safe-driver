using SafeDrive.Core.Entities;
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
            if (user is null || !user.IsActive || !hasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password.");

            var (token, expiresAt) = tokens.CreateToken(user);
            //return new LoginResponseDto(token, expiresAt, user.MustChangePassword);
            return new LoginResponseDto(token, expiresAt);

        }

        public async Task<CreatedUserResponseDto> CreateUserByAdminAsync(AdminCreateUserDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLower();

            if (await users.ExistsByEmailAsync(normalizedEmail))
                throw new ConflictException("Email is already in use.");

            var newUser = new User
            {
                FullName = dto.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = dto.PhoneNumber.Trim(),
                RoleId = dto.RoleId,
                PasswordHash = hasher.Hash(dto.TemporaryPassword),
                MustChangePassword = true,
                IsActive = true,
                JoinedAt = DateTime.UtcNow
            };

            await users.AddAsync(newUser);

            return new CreatedUserResponseDto(
                newUser.Id,
                newUser.FullName,
                newUser.Email,
                newUser.PhoneNumber,
                newUser.RoleId,
                newUser.MustChangePassword
            );
        }

        public async Task<bool> ChangePasswordAsync(int currentUserId, ChangePasswordDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);
            if (user is null || !hasher.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or current password.");

            if (user.Id != currentUserId)
                throw new UnauthorizedException("You are not authorized to change another user's password.");

            var trackedUser = await users.GetByIdAsync(user.Id)
                ?? throw new NotFoundException("User not found.");

            trackedUser.PasswordHash = hasher.Hash(dto.NewPassword);
            trackedUser.MustChangePassword = false;

            await users.UpdateAsync(trackedUser);
            return true;
        }
    }
}
