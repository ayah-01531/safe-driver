using Hangfire;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using SafeDrive.Core.Mappings;

namespace SafeDrive.Infra.Service
{
    public class NotificationService(
         INotificationRepository notificationRepository,
         IUserRepository userRepository,
         IBackgroundJobClient backgroundJobClient) : INotificationService
    {
        public async Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int page = 1, int pageSize = 10)
        {
            var pagedNotifications = await notificationRepository.GetByUserIdAsync(userId, page, pageSize);
            return pagedNotifications.ToDto();
        }

        public Task<int> GetUnreadCountAsync(int userId)
            => notificationRepository.GetUnreadCountAsync(userId);

        public Task<bool> MarkAsReadAsync(int notificationId, int userId)
            => notificationRepository.MarkAsReadAsync(notificationId, userId);

        public Task<int> MarkAllAsReadAsync(int userId)
            => notificationRepository.MarkAllAsReadAsync(userId);

        public async Task NotifyUserAsync(int userId, NotificationRequestDto request)
        {
            var notification = request.ToEntity(userId);
            await notificationRepository.AddAsync(notification);

            if (!request.SendEmail)
                return;

            var user = await userRepository.GetByIdAsync(userId);
            if (user is null || string.IsNullOrWhiteSpace(user.Email))
                return;

            var htmlBody = EmailTemplateBuilder.BuildNotificationEmail(user.FullName, request.Title, request.Message);

            backgroundJobClient.Enqueue<IEmailService>(email =>
                email.SendEmailAsync(user.Email, $"SafeDrive: {request.Title}", htmlBody));
        }

        public async Task NotifySafetyManagersAsync(NotificationRequestDto request)
        {
            var managers = await userRepository.GetUsersByRoleAsync("SafetyManager");
            if (managers.Count == 0)
                return;

            var now = DateTime.UtcNow;
            var notifications = managers.Select(m => request.ToEntity(m.Id, now)).ToList();

            await notificationRepository.AddRangeAsync(notifications);

            if (!request.SendEmail)
                return;

            foreach (var manager in managers)
            {
                if (string.IsNullOrWhiteSpace(manager.Email))
                    continue;

                var htmlBody = EmailTemplateBuilder.BuildNotificationEmail(manager.FullName, request.Title, request.Message);

                backgroundJobClient.Enqueue<IEmailService>(email =>
                    email.SendEmailAsync(manager.Email, $"SafeDrive: {request.Title}", htmlBody));
            }
        }
    }
}
