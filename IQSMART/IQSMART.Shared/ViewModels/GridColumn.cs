using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class GridColumn
    {
        public string Title { get; set; }
        public string Field { get; set; }
        public bool IsVisible { get; set; } = false;
        public bool IsDate { get; set; } = false;
    }
}
