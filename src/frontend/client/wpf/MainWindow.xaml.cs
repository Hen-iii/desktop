using System.Windows;
using MyApp.Client.Features.DailyMessage;

namespace MyApp.Client.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new DailyMessageViewModel(new DailyMessageApiService());
    }
}
