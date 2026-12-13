using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.BackgroundJobs.Configuration
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "SafeDrive";
        public string Auth {  get; set; } = string.Empty;
    }
}
