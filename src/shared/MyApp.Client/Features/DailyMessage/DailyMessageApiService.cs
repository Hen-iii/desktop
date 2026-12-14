using System.Net.Http.Json;
using MyApp.Shared.Dtos;

namespace MyApp.Client.Features.DailyMessage;

public class DailyMessageApiService
{
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("http://localhost:5056/")
    };

    public async Task<string> GetAsync()
    {
        var response = await Http.GetFromJsonAsync<DailyMessageDto>("api/daily-message");
        return response?.Text ?? string.Empty;
    }
}
