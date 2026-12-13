using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Repository
{
    public class NotificationRepository(AppDbContext dbContext)
        : INotificationRepository
    {
        public async Task AddAsync(Notification notification)
        {
            await dbContext.Notifications.AddAsync(notification);
            await dbContext.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Notification> notifications)
        {
            await dbContext.Notifications.AddRangeAsync(notifications);
            await dbContext.SaveChangesAsync();
        }

        public async Task<PagedResult<Notification>> GetByUserIdAsync(int userId, int page, int pageSize)
        {
            var query = dbContext.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Notification>(items, page, pageSize, totalCount);
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await dbContext.Notifications
                .AsNoTracking()
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
        {
            var updatedRows = await dbContext.Notifications
                .Where(n => n.Id == notificationId && n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.IsRead, true));

            return updatedRows > 0;
        }

        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            return await dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.IsRead, true));
        }
    }
}
