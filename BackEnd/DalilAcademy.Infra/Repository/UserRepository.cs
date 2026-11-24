using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace SafeDrive.Infra.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public Task<User?> GetByIdAsync(int id) =>
            context.Users
                   .Include(u => u.Role)
                   .FirstOrDefaultAsync(u => u.Id == id);

        public Task<User?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLower();
            return context.Users
                          .AsNoTracking()
                          .Include(u => u.Role)
                          .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLower();
            return context.Users
                          .AnyAsync(u => u.Email.ToLower() == normalizedEmail);
        }

        public async Task AddAsync(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }
    }
}