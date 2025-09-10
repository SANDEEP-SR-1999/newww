using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.PlanningViewModel
{
    public class ApprovalVM
    {
        public int ID { get; set; }
        public string DocNo { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public string Reason { get; set; }
        public string RequestedBy { get; set; }
        public string Type { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Status { get; set; }
        public bool IsSelected { get; set; }
    }
}
