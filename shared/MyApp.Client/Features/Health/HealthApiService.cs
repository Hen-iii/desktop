using System.Net.Http.Json;
using MyApp.Client.Services;
using MyApp.Shared.Dtos;

namespace MyApp.Client.Features.Health;

public sealed class HealthApiService
{
    private static readonly HttpClient HttpClient = new()
    {
        BaseAddress = new Uri("http://localhost:5056/"),
        Timeout = TimeSpan.FromSeconds(3)
    };

    public async Task<HealthResponse> GetHealthAsync()
    {
        try
        {
            return await HttpClient.GetFromJsonAsync<HealthResponse>("api/health");
               
        }
        catch (Exception exception)
        {
            throw new ApiServiceException("A szerver állapotát nem sikerült lekérdezni.", exception);
        }
    }
}
