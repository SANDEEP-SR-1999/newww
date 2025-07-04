using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Accounts_Module
{
    public class Income
    {
        [Key]
        public int IncomeCode { get; set; }

        [Required(ErrorMessage = "Please enter income name")]
        [RegularExpression("^[a-zA-Z0-9 ]*$", ErrorMessage = "Only letters and numbers are allowed")]
        [StringLength(250)]
        public string IncomeName { get; set; }

        [StringLength(250)]
        public string? IncomeDesc { get; set; }

        [Required(ErrorMessage = "Please specify if it's direct or not")]
        public bool IsDirect { get; set; }

        public string IncomeType => IsDirect ? "Direct" : "Indirect";

        [StringLength(250)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(250)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
