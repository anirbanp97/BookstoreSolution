using Bookstore.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Common.Helpers
{
    /// <summary>
    /// Basic file-based logger implementation.
    /// Logs messages to a specified folder (configured via appsettings.json).
    /// Creates one log file per day.
    /// </summary>
    public class FileLogger : ILoggerService
    {
        private readonly string _logFolder;

        public FileLogger(IConfiguration configuration)
        {
            _logFolder = configuration["Logging:LogFolder"] ?? "Logs";

            // Ensure the log folder exists
            if (!Directory.Exists(_logFolder))
            {
                Directory.CreateDirectory(_logFolder);
            }
        }

        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogError(string message, Exception ex)
        {
            WriteLog("ERROR", $"{message}\n{ex}");
        }

        private void WriteLog(string level, string message)
        {
            var filePath = Path.Combine(_logFolder, $"api-{DateTime.UtcNow:yyyyMMdd}.log");
            var logLine = $"{DateTime.UtcNow:O} [{level}] {message}{Environment.NewLine}";
            File.AppendAllText(filePath, logLine);
        }
    }
}
