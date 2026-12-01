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
        }
    }
}
