using AstraCore.App.Services;
using AstraCore.App.ViewModel;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
namespace AstraCore.App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            if (Program.ServiceProvider != null)
            {
                var configService = Program.ServiceProvider.GetRequiredService<ConfigurationService>();
                DataContext = new MainWindowViewModel(configService);
            }
        }
    }
}