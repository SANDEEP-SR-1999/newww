using IQSMART.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public string UserName { get; set; }

        [Required]
        [MaxLength(250)]
        public string UserPassword { get; set; }  // Will store hashed password later

        [EmailAddress]
        public string? email_id { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }


        public bool IsActive { get; set; } = true;

        public UserRole? Role { get; set; }

        public ICollection<UserRight> UserRights { get; set; }

    }
}
