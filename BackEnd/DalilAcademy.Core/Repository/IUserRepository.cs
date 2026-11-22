using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(int userId);

        Task UpdateAsync(User user);
    }
}