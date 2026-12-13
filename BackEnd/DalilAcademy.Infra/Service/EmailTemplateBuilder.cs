using SafeDrive.Core.DTOs;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace SafeDrive.Infra.Service
{
    public static class EmailTemplateBuilder
    {
        public static string BuildWeeklySummary(
            string driverName,
            double score,
            string riskLevel,
            List<TopEventTypeDto> topEvents)
        {
            var safeName = WebUtility.HtmlEncode(driverName);

            var riskColor = riskLevel.ToLower() switch
            {
                "low" => "#16a34a",
                "medium" => "#d97706",
                "high" => "#dc2626",
                _ => "#374151"
            };

            var eventsHtml = new StringBuilder();
            if (topEvents.Count == 0)
            {
                eventsHtml.Append("""
                    <p style="color:#16a34a; margin:0;">
                        No driving events recorded this week. Great job keeping the roads safe!
                    </p>
                """);
            }
            else
            {
                eventsHtml.Append("<ul style=\"padding-left:20px; margin:8px 0;\">");
                foreach (var item in topEvents)
                {
                 
                    var readableName = Regex.Replace(item.EventType.ToString(), "([a-z])([A-Z])", "$1 $2");
                    eventsHtml.Append($"""
                        <li style="margin-bottom:6px;">
                            <strong>{readableName}</strong>: {item.Count} time(s)
                        </li>
                    """);
                }
                eventsHtml.Append("</ul>");
            }

            return $"""
            <!DOCTYPE html>
            <html>
            <body style="font-family: Arial, sans-serif; background-color:#f4f4f5; padding:20px; color:#18181b;">
                <div style="max-width:600px; margin:0 auto; background:#ffffff; border-radius:8px; padding:24px; border:1px solid #e4e4e7;">
                    <h2 style="margin-top:0; color:#1d4ed8;">SafeDrive Weekly Summary</h2>
                    <p>Hi <strong>{safeName}</strong>,</p>
                    <p>Here is your driving safety summary for the past 7 days:</p>

                    <div style="background:#f8fafc; border-radius:6px; padding:16px; margin:16px 0;">
                        <p style="margin:0 0 8px 0;">
                            <strong>Current Score:</strong> {score:F1} / 100
                        </p>
                        <p style="margin:0;">
                            <strong>Risk Level:</strong>
                            <span style="color:{riskColor}; font-weight:bold;">{WebUtility.HtmlEncode(riskLevel)}</span>
                        </p>
                    </div>

                    <h3 style="margin-bottom:8px;">Top Event Types This Week</h3>
                    {eventsHtml}

                    <hr style="border:none; border-top:1px solid #e4e4e7; margin:24px 0;" />
                    <p style="font-size:12px; color:#71717a; margin:0;">
                        This is an automated weekly report from SafeDrive.
                    </p>
                </div>
            </body>
            </html>
            """;
        }

        public static string BuildNotificationEmail(
            string recipientName,
            string title,
            string message,
            string? actionUrl = null)
        {
            var safeName = WebUtility.HtmlEncode(recipientName);
            var safeTitle = WebUtility.HtmlEncode(title);
            var safeMessage = WebUtility.HtmlEncode(message);

            var buttonHtml = string.IsNullOrWhiteSpace(actionUrl)
                ? string.Empty
                : $"""
           <div style="margin-top: 24px;">
               <a href="{WebUtility.HtmlEncode(actionUrl)}"
                  style="display: inline-block; background-color: #1e3a8a; color: #ffffff; text-decoration: none; padding: 10px 20px; border-radius: 6px; font-weight: bold; font-size: 14px;">
                   View in SafeDrive
               </a>
           </div>
           """;

            return $"""
        <!DOCTYPE html>
        <html>
        <body style="margin: 0; padding: 24px; background-color: #f3f4f6; font-family: Arial, sans-serif;">
            <div style="max-width: 600px; margin: 0 auto; background-color: #ffffff; border: 1px solid #e5e7eb; border-radius: 8px; overflow: hidden;">
                <div style="background-color: #1e3a8a; color: #ffffff; padding: 18px 24px;">
                    <h2 style="margin: 0; font-size: 18px;">SafeDrive Notification</h2>
                </div>
                <div style="padding: 24px; color: #1f2937;">
                    <p style="margin-top: 0; font-size: 15px;">Hi <strong>{safeName}</strong>,</p>
                    <h3 style="color: #111827; margin: 16px 0 8px 0; font-size: 16px;">{safeTitle}</h3>
                    <p style="line-height: 1.6; color: #374151; margin: 0; font-size: 14px;">{safeMessage}</p>
                    {buttonHtml}
                    <hr style="border: none; border-top: 1px solid #e5e7eb; margin: 24px 0 16px 0;" />
                    <p style="font-size: 12px; color: #6b7280; margin: 0;">
                        This is an automated message from SafeDrive. Please check your dashboard for full details.
                    </p>
                </div>
            </div>
        </body>
        </html>
        """;
        }
    }
}
