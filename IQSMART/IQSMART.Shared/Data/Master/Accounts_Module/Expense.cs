using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Accounts
{
    public class Expense
    {
        [Key]
        public int ExpenseCode { get; set; }

        [Required(ErrorMessage = "Please Enter Expense Name")]
        [StringLength(250)]
        public string ExpenseName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ExpenseDesc { get; set; }

        [Required(ErrorMessage = "Please specify if it's direct or not")]

        public bool IsDirect { get; set; }

        public string ExpenseType => IsDirect ? "Direct" : "Indirect";

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
