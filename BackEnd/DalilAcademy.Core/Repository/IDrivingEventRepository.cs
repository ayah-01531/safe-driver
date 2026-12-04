using SafeDrive.Core.DTOs;

﻿using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace SafeDrive.Core.Repository
{
    public interface IDrivingEventRepository
    {
        Task<List<DrivingEvent>> GetDriverEventsAsync(int driverId);
        Task<DrivingEvent> CreateDriverEventsAsync(DrivingEvent ev);
        Task<DrivingEvent?> GetByIdAsync(int id);
        Task<(List<DrivingEvent> Items, int Total)> GetAllAsync(DrivingEventQuery query, int? driverId);
        Task DeleteAsync(DrivingEvent ev);
        Task UpdateAsync(DrivingEvent drivingEvent);

    }
}

