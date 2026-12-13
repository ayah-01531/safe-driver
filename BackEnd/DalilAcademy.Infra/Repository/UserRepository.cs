using SafeDrive.Core.Entities;
using SafeDrive.Core.DTOs;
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

        public async Task<PagedResult<User>> GetUsersAsync(string? search, int page, int pageSize)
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

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(u => u.FullName)
                .ThenBy(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>(
                items, page, pageSize, totalCount);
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

        public async Task<List<User>> GetUsersByRoleAsync(string roleName)
        {
            var normalizedRole = roleName.Trim().ToLower();

            return await context.Users
                .AsNoTracking()
                .Where(u => u.IsActive && u.Role.Name.ToLower() == normalizedRole)
                .ToListAsync();
        }

    }
}
