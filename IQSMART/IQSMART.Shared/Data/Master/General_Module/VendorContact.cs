using IQSMART.Shared.Data.Master.General;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.General_Module
{

    public class VendorContact
    {
        [Key]
        public int Id { get; set; }  // Primary Key

        public int? VendorCode { get; set; }  // Foreign Key

        [ForeignKey(nameof(VendorCode))]
        public Vendor? Vendor { get; set; }

        [StringLength(100, ErrorMessage = "Contact Person Name cannot exceed 100 characters.")]
        public string? ContactPerson { get; set; }

        [RegularExpression(@"^\d+$", ErrorMessage = "Contact Number must contain digits only.")]
        [StringLength(15, ErrorMessage = "Contact Number cannot exceed 15 digits.")]
        public string? ContactNo { get; set; }


        [StringLength(100, ErrorMessage = "Email address cannot exceed 100 characters.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string? Email { get; set; }
    }
}
