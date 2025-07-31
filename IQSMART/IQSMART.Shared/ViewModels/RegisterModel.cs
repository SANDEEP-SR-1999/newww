using IQSMART.Shared.Data.Enum;
using IQSMART.Shared.Data.Master.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class RegisterModel
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string UserPassword { get; set; }

        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("UserPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

        public bool LevelAuthorization { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string? EmailId { get; set; }

        public string? EmailAppPassword { get; set; }

        [Compare("EmailAppPassword", ErrorMessage = "E-mail App Passwords do not match.")]
        public string? EmailConfirmAppPassword { get; set; }

        public string? EmailServerName { get; set; }

        public string? EmailPortNo { get; set; }

        public List<int> StateCodes { get; set; } = new();

        [Required(ErrorMessage = "User role is required.")]
        public UserRole? Role { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

}
