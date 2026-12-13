using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public record NotificationDto(
        int Id,
        string Title,
        string Message,
        string? Link,
        bool IsRead,
        DateTime CreatedAt
    );


    public record NotificationRequestDto(
        string Title,
        string Message,
        string? Link = null,
        bool SendEmail = true
    );

}
