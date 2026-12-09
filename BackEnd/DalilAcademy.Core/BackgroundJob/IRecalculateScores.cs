using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.BackgroundJob
{
    public interface IRecalculateScores
    {
        public Task Execute();
    }
}
