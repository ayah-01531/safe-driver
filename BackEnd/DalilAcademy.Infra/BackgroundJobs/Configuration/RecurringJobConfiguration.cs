using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SafeDrive.Core.BackgroundJob;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.BackgroundJobs.Configuration
{
    public static class RecurringJobConfiguration
    {
        public static IApplicationBuilder UseRecurringJobs(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();


            recurringJobManager.AddOrUpdate<IRecalculateScores>(
                "Recalculate Scores",
                job => job.Execute(),
                Cron.Daily 
            );

            recurringJobManager.AddOrUpdate<ISendWeeklyDriverSummary>(
                "Send Weekly Driver Summary",
                job => job.Execute(),
                Cron.Weekly(DayOfWeek.Sunday, 8, 0)
            );

            return app;
        }
    }
}
