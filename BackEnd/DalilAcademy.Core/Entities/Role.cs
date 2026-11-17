using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation Properties
        public List<User> Users { get; set; } = new List<User>();
    }
}
