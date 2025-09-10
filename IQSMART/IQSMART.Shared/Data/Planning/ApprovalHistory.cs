using IQSMART.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Planning
{
    public class ApprovalHistory
    {
        public int Id { get; set; }
        public int RecordId { get; set; }
        public ApprovalType ApprovalType { get; set; }
        public ApprovalLevel Level { get; set; }
        public ApprovalStatus Status { get; set; }
        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }
    }
}
