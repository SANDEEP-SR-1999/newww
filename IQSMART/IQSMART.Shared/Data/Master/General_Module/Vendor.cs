using IQSMART.Shared.Data.Master.Inventory_module;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.General
{
    public class Vendor
    {
        [Key]
        public int VendorCode { get; set; } // int

        [Required(ErrorMessage = "Please enter Supplier Name")]
        [StringLength(100)]
        public string VendorName { get; set; }
        [Required(ErrorMessage = "Please enter Supplier Address")]
        [StringLength(250)]
        public string VendorAddress { get; set; }

        [StringLength(10, ErrorMessage = "PAN No must be 10 characters")]
        public string? PANNo { get; set; }


        [StringLength(26)]
        public string? ContactNo { get; set; }

        [StringLength(250)]
        public string? Scope { get; set; }

        [Required(ErrorMessage = "Please enter GSTNo.")]
        [StringLength(15)]
        public string GSTNo { get; set; }

        [StringLength(15)]
        public string? CustomerCode { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Open Balance must be non-negative")]
        [Precision(18, 2)]
        public decimal? OpenBal { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Pending Balance must be non-negative")]

        [Precision(18, 2)]
        public decimal? OpenBalPndg { get; set; }

        public DateTime? OpenBalDate { get; set; }


        [EmailAddress(ErrorMessage = "Enter valid Email Address")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage = "Please select Business Type")]
        public string BusiType { get; set; }
        public bool Inactive { get; set; }
        public bool SSI { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(150)]
        public string? BankName { get; set; }

        [StringLength(20)]
        public string? BankAccountNo { get; set; }

        [StringLength(20)]
        public string? BankIFSCCode { get; set; }

        [StringLength(250)]
        public string? BankBranchName { get; set; }

        [Required(ErrorMessage = "State name is required")]
        [StringLength(100)]
        public string StateName { get; set; }
        [ForeignKey("StateCode")]
        public State State { get; set; }

        [Required(ErrorMessage = "Please select State")]
        public int StateCode { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [Required]
        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be exactly 6 digits and cannot start with 0")]
        [StringLength(6)]
        public string PinCode { get; set; }

        public float? TDS { get; set; }
        public float? TDSExmptdAmt { get; set; }
        public float? TDSBillval { get; set; }
        public float? TDSDeductper { get; set; }

        public bool TdsDeduct { get; set; }
        public bool IsitPurch { get; set; } = true;
        public bool IsitSubCon { get; set; } = true;

        [StringLength(500)]
        public string? Remarks { get; set; }

        [StringLength(50)]
        public string? TANNo { get; set; }

        [StringLength(50)]
        public string? CINNo { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        public bool RejectionRetract { get; set; }

        public bool RejectRetrackSCN { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Distance must be non-negative")]
        public float Distance { get; set; }
        public bool TaxValidate { get; set; }

        public string? TermsAndCondition { get; set; } // varchar(MAX)

        [StringLength(50)]
        public string? YearOfEstd { get; set; }

        [StringLength(50)]
        public string? PreviousYearTurnover { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "No of Employee must be non-negative")]

        public int NoofEmployee { get; set; }

        [StringLength(50)]
        public string? ProdMfg { get; set; }
        [StringLength(50)]
        public string? MajorCust { get; set; }
        [StringLength(50)]
        public string? MfgFacility { get; set; }
        [StringLength(50)]
        public string? InspectionFacility { get; set; }
        [StringLength(50)]
        public string? AnyQualSysFoll { get; set; }
        [StringLength(50)]
        public string? AnyProdApprvl { get; set; }

        [StringLength(5)]
        public string? CouldMeetQuantityReq { get; set; }

        [StringLength(50)]
        public string? CompnyType { get; set; }

        [StringLength(5)]
        public string? ManintngDocs { get; set; }
        [StringLength(5)]
        public string? FAIMaintained { get; set; }
        [StringLength(5)]
        public string? FODMaintained { get; set; }


        // Relationships or Navigation Properties
        public ICollection<ItemSub> ItemSubs { get; set; } = new List<ItemSub>();
    }
}
