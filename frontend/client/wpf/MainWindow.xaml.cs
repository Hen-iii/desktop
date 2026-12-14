using System.Windows;
using MyApp.Client.Features.Health;
using MyApp.Client.Features.MonthName;

namespace MyApp.Client.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MonthViewModel(new MonthApiService());
    }
}
