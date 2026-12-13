using DriverSimulator.Dtos;
using DriverSimulator.Enums;
namespace DriverSimulator.Sending;


public interface IEventSender
{
    Task<SendResult> SendAsync(DrivingEvent drivingEvent, CancellationToken ct);
}