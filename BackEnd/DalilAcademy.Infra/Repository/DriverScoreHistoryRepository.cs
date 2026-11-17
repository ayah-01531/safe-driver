using SafeDrive.Core.Repository;
using SafeDrive.Infra.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Repository
{
    public class DriverScoreHistoryRepository(AppDbContext dbContext) : IDriverScoreHistoryRepository
    {
    }
}
