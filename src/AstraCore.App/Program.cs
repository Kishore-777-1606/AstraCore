using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using AstraCore.App.Services;
using Serilog;
namespace AstraCore.App
{
    internal class Program
    {
        public static ServiceProvider? ServiceProvider { get; private set; }
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            // Load configuration
            var configuration = ConfigurationService.LoadConfiguration();
            // Initialize logging
            LoggerService.Initialize(configuration);
            // Setup dependency injection
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton<ConfigurationService>();
            services.AddSingleton<LoggerService>();
            ServiceProvider = services.BuildServiceProvider();
            // Get logger service and log startup messages
            var loggerService = ServiceProvider.GetRequiredService<LoggerService>();
            loggerService.LogInformation("Application Started");
            loggerService.LogInformation("Configuration Loaded");
            loggerService.LogInformation("Logger Initialized");
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            // Ensure proper shutdown
            Log.CloseAndFlush();
        }
        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
#endif
                .WithInterFont()
                .LogToTrace();
    }
}
