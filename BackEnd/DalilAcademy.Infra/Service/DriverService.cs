using SafeDrive.Core.DTOs;
using SafeDrive.Core.Interfaces;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using static SafeDrive.Core.DTOs.Trips;

namespace SafeDrive.Infra.Service
{
    public class DriverService (IDriverRepository driverrepository): IDriverService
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
    }
}
