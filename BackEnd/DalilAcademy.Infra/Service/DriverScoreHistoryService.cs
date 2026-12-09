using SafeDrive.Core.Entities;
using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.DriverScoreHistory;
using static SafeDrive.Core.DTOs.Trips;


namespace SafeDrive.Infra.Service
{
    public class DriverScoreHistoryService (IDriverScoreHistoryRepository DriverScoreHistoryRepository,
        ITripRepository tripRepository,
        IScoreCalculator scoreCalculator,
        IUserRepository userRepository
        ) : IDriverScoreHistoryService
    {

        public async Task AddDriverScore(int driverId)
        {
            var user = await userRepository.GetByIdAsync(driverId);
            if (user is null)
            {
                throw new NotFoundException("user is not found");
            }

            TripQuery query = new TripQuery()
            {
                DriverId = driverId,
                FromDate = DateTime.UtcNow.AddDays(-30),
                ToDate = DateTime.UtcNow,
                Page = 1,
                PageSize = int.MaxValue,
            };

            var trips = await tripRepository.GetAllAsync(query);
            if (trips is null)
            {
                return;
            }
            double score = scoreCalculator.CalculateDriverScore(trips.Items);
            if (score == -1) { 
                return;
            }

            await DriverScoreHistoryRepository.UpsertAsync(new CreateDriverScoreHistoryDto( driverId, DateOnly.FromDateTime(DateTime.UtcNow), score ));
            
            user.CurrentScore = score;
            user.RiskLevel = scoreCalculator.CalculateRiskLevel(score);
            await userRepository.UpdateAsync(user);
            
        }
    }
}
