using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class DriverRepository(AppDbContext dbContext) : IDriverRepository
    {
        public async Task<PagedResult<DriverResponse>> GetAll(DriverQuery query)
        {
            var driver = dbContext.Users.Where(v => v.RoleId == 3);
            if(!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                driver = driver.Where(v => v.FullName.ToLower().Contains(term) || v.Email.ToLower().Contains(term));

            }
            if(query.RiskLevel is not null)
            {
                driver = driver.Where(v => v.RiskLevel == query.RiskLevel);
            }
            var totalCount = await driver.CountAsync();

            driver = ApplySort(driver, query.SortBy, query.Desc);
            var items = await driver
              .Skip((query.Page - 1) * query.PageSize)
              .Take(query.PageSize)
              .Select(u => new DriverResponse( u.Id, u.FullName, u.Email, u.PhoneNumber, u.PhotoUrl, u.LicenceNumber, u.CurrentScore, u.RiskLevel))
               .ToListAsync();

            return new PagedResult<DriverResponse>(items, query.Page, query.PageSize, totalCount);
        }
        public async Task<bool> DriverExistsAsync(int driverId)
        {
            return await dbContext.Users
                .AnyAsync(u => u.Id == driverId &&
                               u.Role.Name == "Driver");
        }

        private static IQueryable<User> ApplySort(IQueryable<User> drivers, string? sortBy, bool desc)
        {
            return (sortBy?.ToLower(), desc) switch
            {
                ("name", true) => drivers.OrderByDescending(u => u.FullName),
                ("name", false) => drivers.OrderBy(u => u.FullName),
                ("score", true) => drivers.OrderByDescending(u => u.CurrentScore),
                ("score", false) => drivers.OrderBy(u => u.CurrentScore),
                (_, true) => drivers.OrderByDescending(u => u.Id),
                _ => drivers.OrderBy(u => u.Id)
            };
        }
    }
}
