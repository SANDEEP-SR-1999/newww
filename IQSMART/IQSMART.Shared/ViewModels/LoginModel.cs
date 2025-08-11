using System.ComponentModel.DataAnnotations;

namespace IQSMART.Shared.ViewModels
{
    public class LoginModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
