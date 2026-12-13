using Hangfire;
using SafeDrive.Core.BackgroundJob;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Infra.Service;


namespace SafeDrive.Infra.BackgroundJobs.Jobs
{
    public class SendWeeklyDriverSummary(
            IUserRepository userRepository,
            IDrivingEventRepository drivingEventRepository,
            IBackgroundJobClient backgroundJobClient) : ISendWeeklyDriverSummary
    {
        public async Task Execute()
        {
            int page = 1;
            const int pageSize = 50;
            var fromDate = DateTime.UtcNow.AddDays(-7);
            int delaySeconds = 0;

            while (true)
            {
                var users = await userRepository.GetUsersAsync("", page, pageSize);
                if (users is null || !users.Items.Any())
                {
                    break;
                }

                foreach (var user in users.Items)
                {
                 
                    if (!string.Equals(user.Role?.Name, "Driver", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (string.IsNullOrWhiteSpace(user.Email))
                        continue;

                    var topEvents = await drivingEventRepository.GetTopEventTypesAsync(user.Id, fromDate, topCount: 3);

                    var htmlBody = EmailTemplateBuilder.BuildWeeklySummary(
                        driverName: user.FullName,
                        score: user.CurrentScore,
                        riskLevel: user.RiskLevel.ToString(),
                        topEvents: topEvents
                    );
                    var delay = TimeSpan.FromSeconds(delaySeconds);
                    backgroundJobClient.Schedule<IEmailService>(
                        email => email.SendEmailAsync(
                            user.Email,
                            "Your Weekly SafeDrive Summary",
                            htmlBody),
                        delay);

                    delaySeconds += 3;
                }
                page++;
            }
        }
    }
}
