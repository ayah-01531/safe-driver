using DriverSimulator.Dtos;
using DriverSimulator.Enums;

namespace DriverSimulator.Sending;

public class ConsoleEventSender : IEventSender
{
    public Task<SendResult> SendAsync(DrivingEvent drivingEvent, CancellationToken ct) =>
        Task.FromResult(SendResult.Success);
}