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
    public class EmployeeLeaveBalance
    {
        [Key]
        public int LeaveBalanceID { get; set; }

        [Required(ErrorMessage = "EmployeeID is Required...")]
        public int? EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public Staff? Staff { get; set; }

        [Required(ErrorMessage = "Leave Type Name is Required...")]
        public int? LeaveTypeId { get; set; }

        [ForeignKey(nameof(LeaveTypeId))]
        public LeaveType? LeaveType { get; set; }

        public int Year { get; set; }
        [Precision(18, 2)]
        public decimal OpeningBalance { get; set; }

        [Precision(18, 2)]
        public decimal LeavesTaken { get; set; }
        [Precision(18, 2)]
        public decimal Balance { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; } = null;
    }
}
