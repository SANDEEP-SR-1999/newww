using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Services
{
    public class DesktopFileOpener : IFileOpener
    {
        private readonly ILoggingService _logs;

        public DesktopFileOpener(ILoggingService logs)
        {
            _logs = logs;
        }

        public async Task<bool> OpenAsync(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                    return false;

                var formattedPath = path.Replace("\\", "/");
                var uri = new Uri(formattedPath.StartsWith("file://") ? formattedPath : $"file:///{formattedPath}");

                await Launcher.Default.OpenAsync(uri);
                return true;
            }
            catch (Exception ex)
            {
                await _logs.LogDeveloperError(ex, "DesktopFile.OpenAsync");
                return false;
            }
        }
    }

}
