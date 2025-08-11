using IQSMART.Shared.Data.Enum;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.Inventory_module;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Admin
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]

        public int StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public Staff Staff { get; set; }
        public string UserName { get; set; }

        [Required]
        [MaxLength(250)]
        public string UserPassword { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public UserRole? Role { get; set; }

        public bool LevelAuthorization { get; set; } = false;

        [EmailAddress]
        public string? EmailId { get; set; }

        public string? EmailAppPassword { get; set; }

        public string? EmailServerName { get; set; }

        public string? EmailPortNo { get; set; }

        public string? StateCodesCsv { get; set; }

        [NotMapped]
        public List<int> StateCodes
        {
            get => string.IsNullOrWhiteSpace(StateCodesCsv)
                ? new List<int>()
                : StateCodesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            set => StateCodesCsv = value != null && value.Any()
                ? string.Join(",", value)
                : null;
        }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ICollection<UserRight> UserRights { get; set; } = new List<UserRight>();
        public ICollection<UserAuthority> UserAuthorities { get; set; } = new List<UserAuthority>();
    }

}