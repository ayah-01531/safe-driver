using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DriverScoreHistory;

namespace SafeDrive.Core.Service
{
    public interface IDriverScoreHistoryService
    {
       Task AddDriverScore(int driverId);
    }
}
