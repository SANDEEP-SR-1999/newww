using IQSMART.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class RegisterModel
    {

        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required]
        [MinLength(6)]
        public string UserPassword { get; set; }

        [Required]
        [Compare("UserPassword", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [EmailAddress]
        public string? Email_Id { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public UserRole? Role { get; set; }
    }
}
