using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace IQSMART.Services
{
    public class MauiFileUploadService : IFileUploadService
    {
        private readonly ITenantProvider _tenantProvider;
        private readonly IJSRuntime _jsRuntime;
        private readonly ILoggingService _loggingService;

        public MauiFileUploadService(
            ITenantProvider tenantProvider,
            IJSRuntime jsRuntime,
            ILoggingService loggingService)
        {
            _tenantProvider = tenantProvider;
            _jsRuntime = jsRuntime;
            _loggingService = loggingService;
        }

        public async Task<string> SaveFileAsync(string fileName, Stream fileStream)
        {
            try
            {
                var logoPath = _tenantProvider.GetTenantLogoPath();

                if (string.IsNullOrEmpty(logoPath))
                {
                    await _jsRuntime.ToastrError("Logo path not configured.");
                    return string.Empty;
                }

                if (!Directory.Exists(logoPath))
                    Directory.CreateDirectory(logoPath);

                var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
                var filePath = Path.Combine(logoPath, uniqueName);

                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fs);
                }

                var bytes = await File.ReadAllBytesAsync(filePath);
                var ext = Path.GetExtension(filePath).TrimStart('.').ToLower();

                return $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("Error while saving the image file.");
                return string.Empty;
            }
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            try
            {
                if (fileUrl.StartsWith("data:image"))
                    return;

                var uri = new Uri(fileUrl);
                var localPath = uri.LocalPath;

                if (File.Exists(localPath))
                    File.Delete(localPath);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.DeleteFileAsync");
            }
        }
    }
}
