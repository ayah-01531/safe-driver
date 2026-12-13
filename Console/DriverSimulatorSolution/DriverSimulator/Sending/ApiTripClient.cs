using System.Net.Http.Json;

namespace DriverSimulator.Sending;

public class ApiTripClient(HttpClient http, string baseUrl)
{
    private record TripResponse(int Id);

    public async Task<string?> StartAsync(int vehicleId, CancellationToken ct)
    {
        try
        {
            var response = await http.PostAsJsonAsync($"{baseUrl}/api/Trips/start", new { vehicleId }, ct);

            if (!response.IsSuccessStatusCode)
            {
                var hint = (int)response.StatusCode == 409
                    ? " (the driver or the vehicle already has a trip InProgress)" : "";
                Console.WriteLine($"   ! Start trip failed {(int)response.StatusCode}{hint}: {await response.Content.ReadAsStringAsync(ct)}");
                return null;
            }

            var trip = await response.Content.ReadFromJsonAsync<TripResponse>(ct);
            return trip?.Id.ToString();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"   ! Cannot reach the API: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> EndAsync(string tripId, double distanceKm, CancellationToken ct)
    {
        try
        {
            object id = int.TryParse(tripId, out var n) ? n : tripId;
            var request = new HttpRequestMessage(HttpMethod.Patch, $"{baseUrl}/api/Trips/end")
            {
                Content = JsonContent.Create(new { tripId = id, distanceKm })
            };

            var response = await http.SendAsync(request, ct);
            if (response.IsSuccessStatusCode) return true;

            Console.WriteLine($"   ! End trip failed {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(ct)}");
            return false;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"   ! Cannot reach the API: {ex.Message}");
            return false;
        }
    }
}
