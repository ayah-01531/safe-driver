using DriverSimulator.Dtos;
using Microsoft.Extensions.Configuration;

namespace DriverSimulator.Configuration;

public static class SimulatorOptionsParser
{
    public static SimulatorOptions Parse(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddCommandLine(args.Where(a => a != "--dry-run").ToArray())
            .Build();

        return new SimulatorOptions(
            BaseUrl: (config["url"] ?? "http://localhost:5000").TrimEnd('/'),
            Email: config["email"] ?? "",
            Password: Environment.GetEnvironmentVariable("SIM_PASSWORD") ?? "",
            VehicleId: config.GetValue("vehicle", 0),
            Profile: (config["profile"] ?? "safe").ToLowerInvariant(),
            IntervalSeconds: config.GetValue("interval", 3),
            DurationSeconds: config.GetValue("duration", 60),
            TripId: config["trip"] ?? "",
            Token: config["token"] ?? Environment.GetEnvironmentVariable("SIM_TOKEN") ?? "",
            DryRun: args.Contains("--dry-run"));
    }

    public static string? Validate(SimulatorOptions o)
    {
        if (o.Profile is not ("safe" or "risky"))
            return "--profile must be 'safe' or 'risky'.";
        if (o.IntervalSeconds <= 0)
            return "--interval must be a number greater than 0.";
        if (o.DurationSeconds < 0)
            return "--duration must be a number (0 = run until Ctrl+C).";

        if (o.DryRun) return null;

        var needsLogin = string.IsNullOrWhiteSpace(o.Token);
        var needsStart = string.IsNullOrWhiteSpace(o.TripId);

        if (needsLogin && (string.IsNullOrWhiteSpace(o.Email) || string.IsNullOrWhiteSpace(o.Password)))
            return "Missing --email and/or SIM_PASSWORD environment variable (or pass --token).";
        if (needsStart && o.VehicleId <= 0)
            return "Missing --vehicle <id> (or pass --trip to use an existing trip).";

        return null;
    }
}
