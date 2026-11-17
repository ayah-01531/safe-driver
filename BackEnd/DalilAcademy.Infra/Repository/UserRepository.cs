using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using Microsoft.EntityFrameworkCore;
using SafeDrive.Infra.Data;


namespace SafeDrive.Infra.Repository
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email) => context.Users.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
    }
}
