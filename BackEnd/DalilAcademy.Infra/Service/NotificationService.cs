using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class NotificationService (INotificationRepository NotificationRepository) : INotificationService
    {
    }
}
