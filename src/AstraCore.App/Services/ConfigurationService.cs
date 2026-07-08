using Microsoft.Extensions.Configuration;
using System;
namespace AstraCore.App.Services
{
    public class ConfigurationService
    {
        private IConfiguration? _configuration;
        public static IConfiguration LoadConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }
        public ConfigurationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string ApplicationName => _configuration?["Application:Name"] ?? "AstraCore";
        public string Version => _configuration?["Application:Version"] ?? "1.0.0";
        public string Theme => _configuration?["Application:Theme"] ?? "Dark";
    }
}
