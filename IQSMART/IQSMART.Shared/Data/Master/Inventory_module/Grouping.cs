using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory
{
    public class Grouping
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "FRC Number is required.")]
        public string FRCNo { get; set; }

        [MaxLength(50)]
        [Display(Name = "Prefix")]
        public string? Prefix { get; set; }

        [MaxLength(50)]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        public DateTime? CreatedDate { get; set; }

        [MaxLength(50)]
        [Display(Name = "Modified By")]
        public string? ModifiedBy { get; set; }

        [Display(Name = "Modified Date")]
        public DateTime? ModifiedDate { get; set; }

        [Range(1, 365, ErrorMessage = "Lead Time must be between 1 and 365 days.")]
        public int LeadTime { get; set; }
    }
}
