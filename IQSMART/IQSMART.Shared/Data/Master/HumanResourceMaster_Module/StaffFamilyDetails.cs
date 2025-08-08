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
    public class StaffFamilyDetails
    {
        [Key]
        public int Slno { get; set; }

        [ForeignKey("Staff")]
        public int StaffID { get; set; } ///ForeignKey

        public Staff Staff { get; set; }   // navigate

        [StringLength(100, ErrorMessage = "Employee Family Name cannot exceed 100 characters.")]
        [RegularExpression(@"^{a-zA-Z }+$", ErrorMessage = "Only Name are allowed.")]
        public string? Name { get; set; }

        [StringLength(50, ErrorMessage = "Employee Family Relation cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Only Relation are allowed.")]
        public string? Relation { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Enter a valid mobile number.")]
        public string? Landline { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Enter a valid mobile number.")]
        public string? Mobno { get; set; }

    }
}
