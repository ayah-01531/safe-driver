using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task<List<User>> GetUsersAsync(string? search);
        Task<Role?> GetRoleByIdAsync(int roleId);
    }
}
