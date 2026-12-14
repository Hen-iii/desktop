using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Client.Features.Health;
using MyApp.Client.Services;
using System;
using System.Collections.Generic;
using System.Text;
using MyApp.Shared.Dtos;


namespace MyApp.Client.Features.MonthName
{
    public partial class MonthViewModel(MonthApiService monthApiService):ObservableObject
    {
        [ObservableProperty]
        private string monthName = string.Empty;
        private int monthNumber=0;

        [RelayCommand]
        private async Task CheckMonthAsync()
        {
            try
            {
                var response = await monthApiService.GetMonthAsync();
                
                MonthName = response.MonthName;

            }
            catch (ApiServiceException)
            {
                MonthName = "A szerver nem ad vissza hónapot";
            }
        }
    }
}
