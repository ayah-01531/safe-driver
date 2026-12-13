using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface INotificationService
    {
        Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 10);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
        Task<int> MarkAllAsReadAsync(int userId);

        Task NotifyUserAsync(int userId, NotificationRequestDto request);
        Task NotifySafetyManagersAsync(NotificationRequestDto request);
    }
}
