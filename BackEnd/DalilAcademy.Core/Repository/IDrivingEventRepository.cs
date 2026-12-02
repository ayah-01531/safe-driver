using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace SafeDrive.Core.Repository
{
    public interface IDrivingEventRepository
    {

        Task<List<DrivingEvent>> GetDriverEventsAsync(int driverId);

        Task<DrivingEvent?> GetDrivingEventByIdAsync(int id);

        Task UpdateAsync(DrivingEvent drivingEvent);

    }
}

