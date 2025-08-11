using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.HumanResourceMaster_Module
{
    public class LeaveApplication
    {
        [Key]
        public int LeaveAppID { get; set; }
        [Required(ErrorMessage = "EmployeeID is Required...")]
        public int EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public Staff? Staff { get; set; }

        public string? Department { get; set; }

        [Required(ErrorMessage = "LeaveType name is Required...")]
        public int LeaveTypeId { get; set; }
        [ForeignKey(nameof(LeaveTypeId))]
        public LeaveType? LeaveType { get; set; }

        public byte[]? ImageURL { get; set; }

        [Required(ErrorMessage = "FromDate is Required...")]
        public DateTime? FromDate { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "ToDate is Required...")]
        public DateTime? ToDate { get; set; } = DateTime.Now.AddDays(1);

        [Precision(18, 2)]
        [Required(ErrorMessage = "TotalDays is Required...")]
        public decimal TotalDays { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal BalDaysBeforeLeaveApp { get; set; }

        public string? LeaveStatus { get; set; }
        public string Reason { get; set; }
        [Required(ErrorMessage = "AppliedDate is Required...")]
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; } = null;
    }
}
