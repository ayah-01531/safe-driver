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
                    // يحوّل HarshBraking إلى Harsh Braking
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
    }
}
