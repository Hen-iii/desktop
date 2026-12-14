using MyApp.Client.Services;
using MyApp.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MyApp.Client.Features.MonthName
{
    public sealed class MonthApiService
    {
        private static readonly HttpClient HttpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5056"),
            Timeout = TimeSpan.FromSeconds(3)
        };
        public async Task<MonthResponse> GetMonthAsync()
        {
            try
            {
                return await HttpClient.GetFromJsonAsync<MonthResponse>("api/month-name")
                    ?? throw new JsonException("A szerver üres időt adott");
            }
            catch (Exception exception) when(exception is HttpRequestException or OperationCanceledException or JsonException)
            {
                throw new ApiServiceException("A szerver idejét nem sikerült lekérdezni", exception);
            }
        }
    }
}
