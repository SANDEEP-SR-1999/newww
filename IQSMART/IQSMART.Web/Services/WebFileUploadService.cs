using IQSMART.Shared.Services;
using Microsoft.AspNetCore.Components.Forms;

namespace IQSMART.Web.Services
{
    public class WebFileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;

        public WebFileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(string fileName, Stream fileStream)
        {
            try
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);
                var filePath = Path.Combine(uploadsFolder, uniqueName);

                using var fs = new FileStream(filePath, FileMode.Create);
                await fileStream.CopyToAsync(fs);

                // Return both the web path and physical path separated by |
                var webPath = $"/uploads/{uniqueName}";
                return $"{webPath}|{filePath}";
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error saving file: {ex.Message}");
                throw;
            }
        }

        //Corespondence File Upload
        public async Task<string> SaveFileAsync(IBrowserFile file)
        {
            var fileName = $"{Guid.NewGuid()}_{file.Name}";
            var relativePath = Path.Combine("uploads", "correspondences", fileName);
            var fullPath = Path.Combine(_env.WebRootPath!, relativePath);

            var directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory!);

            await using var stream = File.Create(fullPath);
            await file.OpenReadStream(20 * 1024 * 1024).CopyToAsync(stream); // 20 MB

            return "/" + relativePath.Replace("\\", "/");
        }

        public Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return Task.CompletedTask;

            // Accept either web path or full physical path
            string path;

            if (fileUrl.Contains("uploads/") && !fileUrl.Contains(":\\"))
            {
                // Convert web path to physical path
                var relativePath = fileUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).TrimStart(Path.DirectorySeparatorChar);
                path = Path.Combine(_env.WebRootPath, relativePath);
            }
            else
            {
                // Already physical path
                path = fileUrl;
            }

            if (File.Exists(path))
                File.Delete(path);

            return Task.CompletedTask;
        }
    }
}
