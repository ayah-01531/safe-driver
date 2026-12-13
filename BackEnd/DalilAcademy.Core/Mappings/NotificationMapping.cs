using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Mappings
{
    public static class NotificationMapping
    {
        public static NotificationDto ToDto(this Notification notification) => new(
            notification.Id,
            notification.Title,
            notification.Message,
            notification.Link,
            notification.IsRead,
            notification.CreatedAt
        );

        public static PagedResult<NotificationDto> ToDto(this PagedResult<Notification> pagedNotifications) => new(
            pagedNotifications.Items.Select(n => n.ToDto()).ToList(),
            pagedNotifications.Page,
            pagedNotifications.PageSize,
            pagedNotifications.TotalCount
        );

        public static Notification ToEntity(this NotificationRequestDto request, int userId, DateTime? createdAt = null) => new()
        {
            UserId = userId,
            Title = request.Title,
            Message = request.Message,
            Link = request.Link,
            IsRead = false,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
    }
}
