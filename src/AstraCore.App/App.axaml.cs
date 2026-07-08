using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AstraCore.App.Services;
using Microsoft.Extensions.DependencyInjection;
namespace AstraCore.App
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
                // Log Main Window creation
                if (Program.ServiceProvider != null)
                {
                    var loggerService = Program.ServiceProvider.GetRequiredService<LoggerService>();
                    loggerService.LogInformation("Main Window Created");
                }
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}