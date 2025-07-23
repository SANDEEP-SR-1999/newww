using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class ExcelRowData
    {
        public int RowIndex { get; set; }
        public Dictionary<string, string> Data { get; set; } = new();
        public List<string> Errors { get; set; } = new();
        public List<string> Cells { get; set; } = new();

    }
}
