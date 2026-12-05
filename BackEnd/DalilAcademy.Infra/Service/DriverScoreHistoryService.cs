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

        public async Task<double> AddDriverScore(int driverId)
        {
            var user = await userRepository.GetByIdAsync(driverId);
            if (user is null) {
                throw new NotFoundException("user is not found");
            }
            TripQuery query = new TripQuery()
            {
                FromDate = DateTime.UtcNow.AddDays(-30),
                ToDate = DateTime.UtcNow,
                Page = 1,
                PageSize = int.MaxValue,
            };

            var trips = await tripRepository.GetAllAsync(query);
            if (trips is null)
            {
                return -1;
            }
            double score = scoreCalculator.CalculateDriverScore(trips.Items);

            await DriverScoreHistoryRepository.AddAsync(new CreateDriverScoreHistoryDto( driverId, DateOnly.FromDateTime(DateTime.UtcNow), score ));

            return score;
        }
    }
}
