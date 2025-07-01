using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.General
{
    public class CustomerIndirect
    {
        [Key]
        public int AltCustId { get; set; }  // Primary key

        [ForeignKey("Customer")]
        public int CustId { get; set; }     // Foreign key to Customer table

        public Customer Customer { get; set; } // Navigation property

        [StringLength(150)]
        public string? AltCustName { get; set; }

        [StringLength(250)]
        public string? AltCustAddr1 { get; set; }

        [StringLength(250)]
        public string? AltCustAddr2 { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Enter valid Email Address")]
        public string? Email { get; set; }

        [StringLength(15, ErrorMessage = "GST No. must be 15 characters")]
        [RegularExpression(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", ErrorMessage = "Invalid GST No format")]
        public string? GSTNo { get; set; }

        [StringLength(50)]
        public string? State { get; set; }


        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be exactly 6 digits and cannot start with 0")]
        [StringLength(6)]
        public string? Pincode { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [StringLength(26)]
        public string? ContactNo { get; set; }

        [StringLength(10, ErrorMessage = "PAN No must be 10 characters")]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN No format")]
        public string? PANNo { get; set; }

    }
}
