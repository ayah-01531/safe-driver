namespace SafeDrive.Core.DTOs
{
    public class AdminUsers
    {
        public record AdminUserResponseDto(
            int Id,
            string FullName,
            string Email,
            string PhoneNumber,
            int RoleId,
            string Role,
            bool IsActive,
            DateTime JoinedAt
        );

        public record ChangeUserRoleDto(
            int RoleId
        );
    }
}
