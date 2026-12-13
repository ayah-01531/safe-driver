using System.Net.Http.Json;

namespace DriverSimulator.Sending;

public class ApiAuthClient(HttpClient http, string baseUrl)
{
    private record LoginResponse(string Token);

    public async Task<string?> LoginAsync(string email, string password, CancellationToken ct)
    {
        try
        {
            var response = await http.PostAsJsonAsync($"{baseUrl}/api/auth/login", new { email, password }, ct);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"! Login failed {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(ct)}");
                return null;
            }

            var login = await response.Content.ReadFromJsonAsync<LoginResponse>(ct);
            return login?.Token;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"! Cannot reach the API: {ex.Message}");
            return null;
        }
    }
}