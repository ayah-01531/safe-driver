using SafeDrive.Core.Entities;
using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task<PagedResult<User>> GetUsersAsync(string? search, int page, int pageSize);
        Task<Role?> GetRoleByIdAsync(int roleId);
        Task<List<User>> GetUsersByRoleAsync(string roleName);
    }
}
