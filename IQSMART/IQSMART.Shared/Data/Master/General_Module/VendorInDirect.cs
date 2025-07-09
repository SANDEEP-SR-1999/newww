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
    public class VendorInDirect
    {
        [Key]
        public int AltVendorCode { get; set; }

        public int? VendorCode { get; set; }

        [ForeignKey(nameof(VendorCode))]
        public Vendor? Vendor { get; set; }

        [StringLength(100)]
        public string? AltVendorName { get; set; }
        [StringLength(250)]
        public string? AltVendorAddr1 { get; set; }
        [StringLength(250)]
        public string? AltVendorAddr2 { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? GSTNo { get; set; }

        [StringLength(80)]
        public string? StateName { get; set; }

        [StringLength(6)]
        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be exactly 6 digits and cannot start with 0")]
        public string? PinCode { get; set; }

        [StringLength(10)]
        public string? PANNo { get; set; }

        [StringLength(50)]
        public string? ContactPerson { get; set; }

        [StringLength(26)]
        public string? ContactNo { get; set; }

    }

}
