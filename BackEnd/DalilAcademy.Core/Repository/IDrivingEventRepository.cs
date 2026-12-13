using SafeDrive.Core.DTOs;

﻿using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DrivingEventDTOs;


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
        Task<List<TopEventTypeDto>> GetTopEventTypesAsync(int driverId, DateTime fromDate, int topCount = 3);
    }
}

