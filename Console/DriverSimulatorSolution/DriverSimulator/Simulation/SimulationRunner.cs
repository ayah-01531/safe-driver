using DriverSimulator.Enums;
using DriverSimulator.Sending;

namespace DriverSimulator.Simulation
{
    public class SimulationRunner(EventGenerator generator, IEventSender sender, int durationSeconds)
    {
        private readonly EventGenerator _generator = generator;
        private readonly IEventSender _sender = sender;
        private readonly int _durationSeconds = durationSeconds; 

        public async Task RunAsync(CancellationToken ct)
        {
            var startedAt = DateTime.UtcNow;
            int sent = 0, failed = 0;

            while (!ct.IsCancellationRequested)
            {
                if (_durationSeconds > 0 &&
                    (DateTime.UtcNow - startedAt).TotalSeconds >= _durationSeconds)
                    break;

                // The car drives for "delay" seconds, then the event is sent
                var delay = _generator.NextDelaySeconds();
                var e = _generator.Next(delay);
                Console.WriteLine($"[{e.Time:HH:mm:ss}] {e.Type,-18} {e.Severity,-6} {e.Speed,5:F0} km/h  ({e.Latitude:F5}, {e.Longitude:F5})");

                try
                {
                    var result = await _sender.SendAsync(e, ct);
                    if (result == SendResult.Success) sent++;
                    else failed++;

                    if (result == SendResult.Rejected)
                    {
                        Console.WriteLine("   Trip rejected the event, stopping.");
                        break;
                    }

                    await Task.Delay(TimeSpan.FromSeconds(delay), ct);
                }
                catch (OperationCanceledException) { break; }
            }

            Console.WriteLine($"\nDone. sent={sent}, failed={failed}");
        }
    }
}
