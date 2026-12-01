using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
    }
}
