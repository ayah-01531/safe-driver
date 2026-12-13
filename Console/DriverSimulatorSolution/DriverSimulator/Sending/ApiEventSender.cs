using DriverSimulator.Dtos;
using DriverSimulator.Enums;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace DriverSimulator.Sending;

public class ApiEventSender : IEventSender
{
    private readonly HttpClient _http;
    private readonly int _tripId;
    private readonly string _url;

    public ApiEventSender(HttpClient http, string baseUrl, string tripId, string token)
    {
        _http = http;
        _tripId = int.Parse(tripId);
        _url = $"{baseUrl}/api/DrivingEvents?tripId={_tripId}";
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<SendResult> SendAsync(DrivingEvent drivingEvent, CancellationToken ct)
    {
        try
        {
            var payload = new
            {
                tripId = _tripId,
                type = drivingEvent.Type.ToString(),
                severity = drivingEvent.Severity.ToString(),
                speedKmh = drivingEvent.Speed,
                latitude = drivingEvent.Latitude,
                longitude = drivingEvent.Longitude
            };

            var response = await _http.PostAsJsonAsync(_url, payload, ct);
            if (response.IsSuccessStatusCode) return SendResult.Success;

            Console.WriteLine($"! API returned {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(ct)}");
            Console.WriteLine($"! Sent body: {JsonSerializer.Serialize(payload)}");   // only on failure, for debugging

            return (int)response.StatusCode is 400 or 404 or 409
                ? SendResult.Rejected
                : SendResult.Failed;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }   // Ctrl+C only
        catch (Exception ex)
        {
            Console.WriteLine($"! Send failed: {ex.Message}");
            return SendResult.Failed;
        }
    }
}