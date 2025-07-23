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
        private readonly IJSRuntime _jsRuntime;
        private readonly ILoggingService _loggingService;
        private readonly ITenantProvider _tenantProvider;

        public MauiFileUploadService(IJSRuntime jsRuntime, ILoggingService loggingService, ITenantProvider tenantProvider)
        {
            _jsRuntime = jsRuntime;
            _loggingService = loggingService;
            _tenantProvider = tenantProvider;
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

                var uniqueName = Guid.NewGuid() + Path.GetExtension(fileName);
                var filePath = Path.Combine(logoPath, uniqueName);

                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fs);
                }

                var bytes = await File.ReadAllBytesAsync(filePath);
                var ext = Path.GetExtension(filePath).TrimStart('.').ToLower();

                // Return base64 image (used for <img src=...>)
                return $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}|{filePath}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("Error while saving the image file.");
                return string.Empty;
            }
        }

        public async Task DeleteFileAsync(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.DeleteFileAsync");
            }
        }
    }
}
