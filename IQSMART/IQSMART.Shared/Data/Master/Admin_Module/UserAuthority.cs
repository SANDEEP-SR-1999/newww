using IQSMART.Shared.Data.Master.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Admin_Module
{
    public class UserAuthority
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="User Name is required")]
        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
        public bool IsPR { get; set; } = false;
        public string? IsPRLevel { get; set; }
        public bool IsPO { get; set; } = false;
        public string? IsPOLevel { get; set; }
        public bool IsLeave { get; set; } = false;
        public string? IsLeaveLevel { get; set; }
        public bool IsRc { get; set; } = false;
        public string? IsRcLevel { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; } = null;

    }
}
