using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlBody);
    }
}
