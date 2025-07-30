using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.HumanResourceMaster_Module
{
    public class StaffEducation
    {
        [Key]
        public int Slno { get; set; }

        [ForeignKey("Staff")]
        public int StaffID { get; set; } ///ForeignKey

        public Staff Staff { get; set; }   // navigate

        [StringLength(50, ErrorMessage = "Max 50 characters allowed")]
        public string? Degree { get; set; }//institute year remaing add

        [StringLength(150, ErrorMessage = "Max 150 characters allowed")]
        public string? Institution { get; set; }

        [StringLength(30)]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Enter a valid year(e.g. 2025)")]
        public string? FromYear { get; set; }

        [StringLength(30)]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Enter a valid year(e.g. 2025)")]
        public string? ToYear { get; set; }


    }
}
