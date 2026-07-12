using Avalonia;
using AstraCore.App.Services;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;

namespace AstraCore.App
{
    internal class Program
    {
        // ServiceManager is the single coordinator
        public static ServiceManager ServiceManager { get; private set; } = new ServiceManager();

        // Expose ServiceProvider for existing references in other files
        public static ServiceProvider? ServiceProvider => ServiceManager.ServiceProvider;

        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            // Initialize all services through ServiceManager
            ServiceManager.InitializeServices();

            // Log startup messages through ServiceManager
            ServiceManager.LoggerService!.LogInformation("Application Started");
            ServiceManager.LoggerService!.LogInformation("Configuration Loaded");
            ServiceManager.LoggerService!.LogInformation("Logger Initialized");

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