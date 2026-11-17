using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class DrivingEventService(IDrivingEventRepository DrivingEventRepository) : IDrivingEventService
    {
    }
}
