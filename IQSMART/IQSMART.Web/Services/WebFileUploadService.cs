using IQSMART.Shared.Services;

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

                return $"/uploads/{uniqueName}";
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error saving file: {ex.Message}");
                throw; // rethrow to see it in stack trace
            }
        }

        public Task DeleteFileAsync(string fileUrl)
        {
            var relativePath = fileUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).TrimStart(Path.DirectorySeparatorChar);
            var path = Path.Combine(_env.WebRootPath, relativePath);
            if (File.Exists(path))
                File.Delete(path);
            return Task.CompletedTask;
        }
    }
}
