using SafeDrive.Core.DTOs;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Infra.Service
{
    public class DriverService (IDriverRepository driverrepository,
        ITripRepository tripRepository,
        IScoreCalculator scoreCalculator
        ): IDriverService
    {
        public  Task<PagedResult<DriverResponse>> GetDriverAsync(DriverQuery query)
        {
            var normalized = query with
            {
                Page = Math.Max(query.Page, 1),
                PageSize = Math.Clamp(query.PageSize, 1, 50)
            };
            return driverrepository.GetAll(normalized);  
        }

        public async Task<double> CalculateDriverScore(int driverId)
        {
            TripQuery query = new TripQuery() {
                FromDate = DateTime.UtcNow.AddDays(-30),
                ToDate = DateTime.UtcNow,
                Page = 1,
                PageSize = int.MaxValue,
            };

            var trips = await tripRepository.GetAllAsync(query);
            if (trips is null) {
                return -1;
            }


            double score = scoreCalculator.CalculateDriverScore(trips.Items);
            return score;
        }
        
    }
}
