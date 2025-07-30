using IQSMART.Shared.Services;
using IQSMART.Shared.Services.Extensions;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;

namespace IQSMART.Web.Services
{
    public class WebFileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILoggingService _loggingService;
        private readonly IJSRuntime _jsRuntime;

        public WebFileUploadService(
            IWebHostEnvironment env,
            ILoggingService loggingService,
            IJSRuntime jsRuntime)
        {
            _env = env;
            _loggingService = loggingService;
            _jsRuntime = jsRuntime;
        }

        /// <summary>
        /// Save a file using a stream (generic uploads).
        /// </summary>
        public async Task<string> SaveFileAsync(string fileName, Stream fileStream)
        {
            try
            {
                var rootPath = _env.WebRootPath ?? "wwwroot";
                var uploadsFolder = Path.Combine(rootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueName = Guid.NewGuid() + Path.GetExtension(fileName);
                var filePath = Path.Combine(uploadsFolder, uniqueName);

                await using var fs = new FileStream(filePath, FileMode.Create);
                await fileStream.CopyToAsync(fs);

                var webPath = $"/uploads/{uniqueName}";
                return $"{webPath}|{filePath}";
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "WebFileUploadService.SaveFileAsync(Stream)");
                throw;
            }
        }

        /// <summary>
        /// Save a browser file under /uploads/Correspondences/{refType}/
        /// </summary>
        public async Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType)
        {
            try
            {
                refType = string.IsNullOrWhiteSpace(refType) ? "ManualUpload" : refType.Trim();
                var safeRefType = refType.Replace(" ", "").ToLower();

                var rootPath = _env.WebRootPath ?? "wwwroot";
                var fileName = $"{Guid.NewGuid()}_{file.Name}";

                string baseFolder = docType?.Trim().ToLower() switch
                {
                    "drawing" => "uploads/drawings",
                    _ => "uploads/correspondences" // Default for "correspondence" or null/empty
                };

                var relativePath = Path.Combine(baseFolder, safeRefType, fileName);
                var fullPath = Path.Combine(rootPath, relativePath);

                var directory = Path.GetDirectoryName(fullPath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory!);

                await using var stream = File.Create(fullPath);
                await file.OpenReadStream(20 * 1024 * 1024).CopyToAsync(stream); // 20 MB max

                return "/" + relativePath.Replace("\\", "/");
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "WebFileUploadService.SaveFileAsync(BrowserFile)");
                await _jsRuntime.ToastrError("File upload failed.");
                return string.Empty;
            }
        }

        /// <summary>
        /// Delete file from web path or absolute path.
        /// </summary>
        public Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return Task.CompletedTask;

            try
            {
                string path;

                if (fileUrl.Contains("uploads/") && !fileUrl.Contains(":\\") && !fileUrl.Contains(":/"))
                {
                    var rootPath = _env.WebRootPath ?? "wwwroot";
                    var relativePath = fileUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).TrimStart(Path.DirectorySeparatorChar);
                    path = Path.Combine(rootPath, relativePath);
                }
                else
                {
                    path = fileUrl;
                }

                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception ex)
            {
                _loggingService.LogDeveloperError(ex, "WebFileUploadService.DeleteFileAsync").ConfigureAwait(false);
                Console.Error.WriteLine($"Error deleting file: {ex.Message}");
            }

            return Task.CompletedTask;
        }
    }
}
