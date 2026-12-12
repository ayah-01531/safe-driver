using DriverSimulator.Dtos;
using DriverSimulator.Enums;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DriverSimulator.Sending;

public class ApiEventSender : IEventSender
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;
    private readonly string _url;
    private readonly object _tripId;   // number if the id is numeric (e.g. 162), otherwise text

    public ApiEventSender(HttpClient http, string baseUrl, string tripId, string token)
    {
        _http = http;
        // The API reads tripId from the URL: POST /api/DrivingEvents?tripId=165
        _url = $"{baseUrl}/api/DrivingEvents?tripId={Uri.EscapeDataString(tripId)}";
        _tripId = int.TryParse(tripId, out var id) ? id : tripId;

        if (!string.IsNullOrEmpty(token))
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<SendResult> SendAsync(DrivingEvent drivingEvent, CancellationToken ct)
    {
        try
        {
            // tripId is also kept in the body because the Swagger schema lists it there
            var payload = new
            {
                tripId = _tripId,
                type = drivingEvent.Type,
                severity = drivingEvent.Severity,
                speedKmh = drivingEvent.Speed,
                latitude = drivingEvent.Latitude,
                longitude = drivingEvent.Longitude
                // no occurredAt: the API sets the event time itself
            };

            var json = JsonSerializer.Serialize(payload, JsonOptions);
            var body = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(_url, body, ct);
            if (response.IsSuccessStatusCode) return SendResult.Success;

            Console.WriteLine($"   ! API returned {(int)response.StatusCode} {response.ReasonPhrase}: " +
                              await response.Content.ReadAsStringAsync(ct));
            Console.WriteLine($"   ! Sent body: {json}");

            return (int)response.StatusCode is 400 or 404 or 409
                ? SendResult.Rejected
                : SendResult.Failed;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            Console.WriteLine($"   ! Send failed: {ex.Message}");
            return SendResult.Failed;
        }
    }
}
