using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System;
using System.IO;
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

        // For image (logo) upload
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

                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs);

                var ext = Path.GetExtension(filePath).TrimStart('.').ToLower();
                var bytes = await File.ReadAllBytesAsync(filePath);

                // Return base64 string with full path (used for image preview)
                return $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}|{filePath}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("Error while saving the image file.");
                return string.Empty;
            }
        }

        // For general file uploads (correspondence, attachments)
        public async Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType)
        {
            try
            {
                var basePath = _tenantProvider.GetTenantCorrespondenceUploadPath(); // e.g., C:\TenantData\Uploads
                if (string.IsNullOrWhiteSpace(basePath))
                {
                    await _jsRuntime.ToastrError("Storage path not configured.");
                    return string.Empty;
                }

                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();
                var safeRefType = refType.Replace(" ", "").ToLower();

                string subfolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "drawings",
                    _ => "correspondences" // includes null, empty, and "correspondence"
                };

                // Final save path: basePath\subfolder\refType\
                var savePath = Path.Combine(basePath, subfolder, safeRefType);

                if (!Directory.Exists(savePath))
                    Directory.CreateDirectory(savePath);

                var fileName = $"{Guid.NewGuid()}_{file.Name}";
                var fullPath = Path.Combine(savePath, fileName);

                await using var stream = File.Create(fullPath);
                await file.OpenReadStream(maxAllowedSize: 20 * 1024 * 1024).CopyToAsync(stream); // 20 MB max

                // If you want to return the relative path to store in DB, do that here
                return new Uri(fullPath).AbsoluteUri; // Or return relative if needed
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.SaveFileAsync");
                await _jsRuntime.ToastrError("File upload failed.");
                return string.Empty;
            }
        }


        public async Task DeleteFileAsync(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePath))
                {
                    var localPath = new Uri(filePath).LocalPath;
                    if (File.Exists(localPath))
                        File.Delete(localPath);
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "MauiFileUploadService.DeleteFileAsync");
            }
        }
    }
}
