using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public interface IFileUploadService
    {
        Task<string> SaveFileAsync(string fileName, Stream fileStream);
        Task DeleteFileAsync(string fileUrl);
        Task<string> SaveCorresFileAsync(IBrowserFile file, string refType, string docType);
    }
}
