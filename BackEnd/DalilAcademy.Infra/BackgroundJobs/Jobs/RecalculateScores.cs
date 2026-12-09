using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using SafeDrive.Core.BackgroundJob;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.BackgroundJobs.Jobs
{
    public class RecalculateScores(IUserRepository userRepository,
        IServiceScopeFactory scopeFactory) : IRecalculateScores
    {
        [AutomaticRetry(Attempts = 3)]
        public async Task Execute()
        {
            int page = 1;
            const int pageSize = 100;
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

                    await using var scope = scopeFactory.CreateAsyncScope();
                    var scoreService = scope.ServiceProvider.GetRequiredService<IDriverScoreHistoryService>();

                    await scoreService.AddDriverScore(user.Id);
                });
                page++;
            }
        }
    }
}