using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DriverScoreHistory;

namespace SafeDrive.Core.Repository
{
    public interface IDriverScoreHistoryRepository
    {
        Task<DriverScoreHistory?> GetByIdAsync(int id);

        Task<DriverScoreHistory?> GetByDriverIdAsync(int driverId);

        //Task<List<DriverScoreHistory>> GetByAllDriverIdAsync(int driverId);

        Task<DriverScoreHistory?> GetByDriverAndDateAsync(int driverId,DateOnly date);

        //Task<List<DriverScoreHistory>> GetAllAsync();

        Task<DriverScoreHistory> AddAsync(CreateDriverScoreHistoryDto history);

        //Task UpdateAsync(DriverScoreHistory history);

        //Task DeleteAsync(DriverScoreHistory history);

        Task UpsertAsync(CreateDriverScoreHistoryDto historyDto);
    }
}
