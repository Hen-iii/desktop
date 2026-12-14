using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MyApp.Client.Features.DailyMessage;

public partial class DailyMessageViewModel(DailyMessageApiService apiService) : ObservableObject
{
    [ObservableProperty]
    private string text = string.Empty;

    [ObservableProperty]
    private string windowTitle = "Napi üzenet";

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            Text = await apiService.GetAsync();
            WindowTitle = Text.Length == 0 ? "Napi üzenet – nincs üzenet" : "Napi üzenet";
        }
        catch (HttpRequestException)
        {
            WindowTitle = "Napi üzenet – a kérés sikertelen";
        }
    }
}
