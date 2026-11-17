using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Entities
{
    public class ScoreRule
    {
        public int Id { get; set; }
        public EventType EventType { get; set; }
        public int PenaltyPoints { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
