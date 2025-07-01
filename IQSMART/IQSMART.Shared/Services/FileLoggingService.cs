using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public class FileLoggingService : ILoggingService
    {
        private readonly string _basePath;

        public FileLoggingService()
        {
#if ANDROID || WINDOWS || MACCATALYST
        _basePath = FileSystem.AppDataDirectory;
#else
            _basePath = Path.Combine(AppContext.BaseDirectory, "App_Data"); // Blazor Server
            Directory.CreateDirectory(_basePath);
#endif
        }

        public async Task LogUserAction(string UserName, string Machine, string IP_Address, string screen, string action, string additionalInfo = null)
        {
            string logFolder = Path.Combine(_basePath, "Logs", "UserLogs");
            Directory.CreateDirectory(logFolder);

            string logFile = Path.Combine(logFolder, $"{DateTime.Today:yyyy-MM-dd}_User_{UserName}.txt");

            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} |UserName:{UserName} | Machine:{Machine} | IP_Address:{IP_Address} | Screen: {screen} | Action: {action} | Info: {additionalInfo}";
            await File.AppendAllTextAsync(logFile, logEntry + Environment.NewLine);
        }

        public async Task LogDeveloperInfo(string message, string source = null)
        {
            await WriteDeveloperLog("INFO", message, source);
        }

        public async Task LogDeveloperError(Exception ex, string source = null)
        {
            string msg = $"EXCEPTION: {ex.Message}\nSTACKTRACE: {ex.StackTrace}";
            await WriteDeveloperLog("ERROR", msg, source);
        }

        private async Task WriteDeveloperLog(string level, string message, string source)
        {
            string logFolder = Path.Combine(_basePath, "Logs", "DeveloperLogs");
            Directory.CreateDirectory(logFolder);

            string logFile = Path.Combine(logFolder, $"{DateTime.Today:yyyy-MM-dd}_ErrorLog.txt");

            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | Level: {level} | Source: {source} | Message: {message}";
            await File.AppendAllTextAsync(logFile, logEntry + Environment.NewLine);
        }
    }
}
