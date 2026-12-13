using DriverSimulator.Configuration;
using DriverSimulator.Sending;
using DriverSimulator.Simulation;
using System.Net.Http.Headers;

var options = SimulatorOptionsParser.Parse(args);
var error = SimulatorOptionsParser.Validate(options);
if (error is not null)
{
    Console.WriteLine(error);
    return 1;
}

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };   

var rnd = new Random();
var trips = new ApiTripClient(http, options.BaseUrl);   // one client for start and end
var tripId = options.TripId;
var token = options.Token;
var startedByUs = false;
IEventSender sender;

if (options.DryRun)
{
    tripId = string.IsNullOrEmpty(tripId) ? "dry-run" : tripId;
    sender = new ConsoleEventSender();
}
else
{
    if (string.IsNullOrWhiteSpace(token))
    {
        token = await new ApiAuthClient(http, options.BaseUrl).LoginAsync(options.Email, options.Password, cts.Token);
        if (token is null) return 1;
        Console.WriteLine($"Logged in as {options.Email}.");
    }

    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    if (string.IsNullOrWhiteSpace(tripId))
    {
        tripId = await trips.StartAsync(options.VehicleId, cts.Token);
        if (tripId is null) return 1;
        startedByUs = true;
    }

    sender = new ApiEventSender(http, options.BaseUrl, tripId, token);
}

Console.WriteLine($"Trip {tripId} running ({options.Profile}). Press Ctrl+C to stop.");

var vehicle = new VehicleState(rnd);
var generator = new EventGenerator(rnd, vehicle, options.IntervalSeconds, options.Profile);
var runner = new SimulationRunner(generator, sender, options.DurationSeconds);

try
{
    await runner.RunAsync(cts.Token);
}
finally
{
    if (startedByUs)
    {
        var distanceKm = Math.Max(0.1, Math.Round(vehicle.DistanceKm, 1));
        var ended = await trips.EndAsync(tripId!, distanceKm, CancellationToken.None);
        Console.WriteLine(ended
            ? $"Trip ended. Distance: {distanceKm} km."
            : "Could not end the trip. End it manually, or the driver will get 409 next time.");
    }
}

return 0;