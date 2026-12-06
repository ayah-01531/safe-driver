using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.DTOs
{
    public class DriverScoreHistory
    {
        public record CreateDriverScoreHistoryDto(
            int DriverId,
            DateOnly Date,
            double Score
        );

        public record UpdateDriverScoreHistoryDto(
            DateOnly Date,
            double Score
        );

        public record DriverScoreHistoryDto(
            int Id,
            int DriverId,
            DateOnly Date,
            double Score
        );
    }
}
