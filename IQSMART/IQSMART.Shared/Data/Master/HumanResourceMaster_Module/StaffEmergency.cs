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
    public class StaffEmergency
    {
        [Key]
        public int SlNo { get; set; } // Assuming this is the primary key


        [ForeignKey("Staff")]
        public int StaffID { get; set; } ///ForeignKey

        public Staff Staff { get; set; }   // navigate

        [StringLength(150, ErrorMessage = "Emergency Name cannot exceed 150 characters.")]
        public string? Name { get; set; }

        [StringLength(50, ErrorMessage = "Emergency Relation cannot exceed 50 characters.")]
        [RegularExpression(@"^{a-zA-z }+$", ErrorMessage = "Enter a Valid Relation.")]
        public string? Relation { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Enter a valid mobile number.")]
        public string? Landline { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Enter a valid mobile number.")]
        public string? MobileNo { get; set; }
    }
}
