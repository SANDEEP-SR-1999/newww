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

        [StringLength(100,ErrorMessage = "Contact Person Name should not be exceed 100 characters.")]
        public string? ContactPerson { get; set; }

        [StringLength(10,ErrorMessage = "Contact No. should not be exceed 10 characters.")]
        public string? ContactNo { get; set; }

        [StringLength(100,ErrorMessage ="Email address should not be exceed 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        public string? Designation { get; set; }

        public string? Category { get; set; }


    }
}
