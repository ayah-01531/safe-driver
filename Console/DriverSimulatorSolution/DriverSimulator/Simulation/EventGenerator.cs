using DriverSimulator.Dtos;
using DriverSimulator.Enums;



namespace DriverSimulator.Simulation
{
    public class EventGenerator(Random rng, VehicleState vehicle, int intervalSeconds, string profile)
    {
        private static readonly EventType[] Types = Enum.GetValues<EventType>();
        private readonly bool _risky = profile == "risky";

        public double NextDelaySeconds()
            => intervalSeconds * (_risky ? 0.5 : 1.5);

        public DrivingEvent Next(double secondsSinceLast)
        {
            var type = Types[rng.Next(Types.Length)];

            vehicle.Speed = _risky ? rng.Next(70, 130) : rng.Next(40, 90);
            if (type == EventType.Speeding)
                vehicle.Speed = rng.Next(85, 130);

            vehicle.Heading += rng.Next(-30, 31);   // small turn
            vehicle.Move(secondsSinceLast);

            return new DrivingEvent(type, PickSeverity(), vehicle.Speed,
                vehicle.Latitude, vehicle.Longitude, DateTime.UtcNow);
        }

        private Severity PickSeverity()
        {
            var roll = rng.Next(100);
            return _risky
                ? (roll < 30 ? Severity.Low : roll < 70 ? Severity.Medium : Severity.High)
                : (roll < 75 ? Severity.Low : roll < 97 ? Severity.Medium : Severity.High);
        }
    }
}