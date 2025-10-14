using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public interface IExcelTemplateService
    {
        Task<byte[]> CreateTemplateAsync(
             string sheetName,
             string[] headers,
             IEnumerable<object>? sampleData = null,
             bool freezeHeader = true,
             XLColor? headerColor = null,
             IEnumerable<string>? uomList = null,
             IEnumerable<string>? categoryList = null
         );
    }
}
