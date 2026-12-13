using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using static SafeDrive.Core.DTOs.DriverScoreHistory;

namespace SafeDrive.Infra.Repository
{
    public class DriverScoreHistoryRepository(AppDbContext dbContext) : IDriverScoreHistoryRepository
    {

        public async Task<DriverScoreHistory?> GetByIdAsync(int id)
        {
            return await dbContext.DriverScoreHistories.FindAsync(id);
        }

        public async Task<DriverScoreHistory?> GetByDriverIdAsync(int driverId)
        {
            return await dbContext.DriverScoreHistories.FirstOrDefaultAsync(h => h.DriverId == driverId);
        }

        public async Task<DriverScoreHistory> AddAsync(CreateDriverScoreHistoryDto history)
        {
            DriverScoreHistory driverScoreHistory = new()
            {
                Date = history.Date,
                DriverId = history.DriverId,
                Score = history.Score
            };

            await dbContext.DriverScoreHistories.AddAsync(driverScoreHistory);
            await dbContext.SaveChangesAsync();
            return driverScoreHistory;
        }

        public async Task<DriverScoreHistory?> GetByDriverAndDateAsync(int driverId, DateOnly date) {
            return await dbContext.DriverScoreHistories
                .Where(h => h.Date == date)
                .FirstOrDefaultAsync(h => h.DriverId == driverId);
        }

        public async Task UpsertAsync(CreateDriverScoreHistoryDto historyDto)
        {
            var existing = await dbContext.DriverScoreHistories
                .FirstOrDefaultAsync(x => x.DriverId == historyDto.DriverId && x.Date == historyDto.Date);

            if (existing is not null)
            {
                existing.Score = historyDto.Score;
            }
            else
            {
                await dbContext.DriverScoreHistories.AddAsync(new DriverScoreHistory
                {
                    DriverId = historyDto.DriverId,
                    Date = historyDto.Date,
                    Score = historyDto.Score
                });
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
