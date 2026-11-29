using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Repository
{
    public interface IDriverRepository
    {
        Task<PagedResult<DriverResponse>> GetAll(DriverQuery query);
    }
}
