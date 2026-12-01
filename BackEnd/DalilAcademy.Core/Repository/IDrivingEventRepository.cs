using SafeDrive.Core.Entities;

namespace SafeDrive.Core.Repository
{
    public interface IDrivingEventRepository
    {
        Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId,
            List<int> eventIds);

        Task<List<DrivingEvent>> GetDriverEventsAsync(
            int driverId);
    }
}
