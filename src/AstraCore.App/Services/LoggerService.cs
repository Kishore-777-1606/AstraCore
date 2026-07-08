using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.IO;
namespace AstraCore.App.Services
{
    public class LoggerService
    {
        public static void Initialize(IConfiguration configuration)
        {
            // Ensure Logs folder exists
            var logsFolder = Path.Combine(AppContext.BaseDirectory, "Logs");
            if (!Directory.Exists(logsFolder))
            {
                Directory.CreateDirectory(logsFolder);
            }
            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();
        }
        public void LogInformation(string message)
        {
            Log.Information(message);
        }
        public void LogWarning(string message)
        {
            Log.Warning(message);
        }
        public void LogError(string message)
        {
            Log.Error(message);
        }
        public void LogDebug(string message)
        {
            Log.Debug(message);
        }
        public void LogError(string message, System.Exception exception)
        {
            Log.Error(exception, message);
        }
    }
}
