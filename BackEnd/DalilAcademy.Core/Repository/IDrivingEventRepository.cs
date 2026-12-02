using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IDrivingEventRepository
    {
        Task<List<DrivingEvent>> GetDriverEventsAsync(int driverId);
        Task<DrivingEvent> CreateDriverEventsAsync(DrivingEvent ev);
        Task<DrivingEvent?> GetByIdAsync(int id);
    }
}
