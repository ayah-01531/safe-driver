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

        public async Task<List<User>> GetUsersAsync(string? search)
        {
            var query = context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();

                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term));
            }

            return await query
                .OrderBy(u => u.FullName)
                .ThenBy(u => u.Id)
                .ToListAsync();
        }

        public Task<Role?> GetRoleByIdAsync(int roleId)
        {
            return context.Set<Role>()
                .FirstOrDefaultAsync(r => r.Id == roleId);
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
