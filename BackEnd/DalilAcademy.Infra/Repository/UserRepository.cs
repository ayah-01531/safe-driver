using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace SafeDrive.Infra.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email)
            => context.Users.AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

        public Task<User?> GetByIdAsync(int userId)
            => context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId);

        public async Task UpdateAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }
    }
}
