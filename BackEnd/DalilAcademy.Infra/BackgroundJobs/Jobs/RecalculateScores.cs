using SafeDrive.Core.BackgroundJob;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.BackgroundJobs.Jobs
{
    public class RecalculateScores(IUserRepository userRepository, IDriverScoreHistoryService driverScoreHistoryService) : IRecalculateScores
    {
        public async Task Execute()
        {
            int page = 1;
            const int pageSize = 50;
            ParallelOptions parallelOptions = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 5,
            };
            while (true) {
                var users = await userRepository.GetUsersAsync("", page, pageSize);
                if (users is null || !users.Items.Any()) { 
                    break;
                }
                await Parallel.ForEachAsync(users.Items, parallelOptions,async (user,token) => { 
                    await driverScoreHistoryService.AddDriverScore(user.Id);
                });
                page++;
            }
        }
    }
}