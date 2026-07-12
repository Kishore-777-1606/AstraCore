using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AstraCore.App.Services
{
    internal class ServiceManager
    {
        // Service references
        public ConfigurationService? ConfigurationService { get; private set; }
        public LoggerService? LoggerService { get; private set; }

        // ServiceProvider reference for DI
        public ServiceProvider? ServiceProvider { get; private set; }

        // Single entry point to initialize all services
        public void InitializeServices()
        {
            // Step 1: Load configuration
            var configuration = AstraCore.App.Services.ConfigurationService.LoadConfiguration();

            // Step 2: Initialize logger
            AstraCore.App.Services.LoggerService.Initialize(configuration);

            // Step 3: Setup dependency injection
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddSingleton<ConfigurationService>();
            services.AddSingleton<LoggerService>();

            ServiceProvider = services.BuildServiceProvider();

            // Step 4: Resolve and store service references
            ConfigurationService = ServiceProvider.GetRequiredService<ConfigurationService>();
            LoggerService = ServiceProvider.GetRequiredService<LoggerService>();
        }
    }
}