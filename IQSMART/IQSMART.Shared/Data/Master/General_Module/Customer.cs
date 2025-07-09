using IQSMART.Shared.Data.Master.Accounts;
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
    public class Customer
    {
        [Key]
        public int CustId { get; set; }

        [Required(ErrorMessage = "Please enter Customer Name")]
        [StringLength(100)]
        public string CustName { get; set; }

        [Required(ErrorMessage = "Please enter Customer Address")]
        [StringLength(250)]
        public string CustAddr { get; set; }

        [Required(ErrorMessage = "Please enter GST No")]
        [StringLength(15)]
        public string GSTNo { get; set; }

        [StringLength(10, ErrorMessage = "PAN No must be 10 characters")]
        public string? PANNo { get; set; }

        [StringLength(50)]
        public string? VenderCode { get; set; }

        [Phone(ErrorMessage = "Enter a valid contact number")]
        [StringLength(26)]
        public string? ContactNo { get; set; }

        [Required(ErrorMessage = "Please select State")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "State name is required")]
        [StringLength(100)]
        public string StateName { get; set; }

        [ForeignKey("StateId")]
        public State State { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Open Balance must be non-negative")]
        [Precision(18, 2)]
        public decimal? OpenBal { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Pending Balance must be non-negative")]
        [Precision(18, 2)]
        public decimal? OpenBalPndg { get; set; }


        public DateTime? OpenBalDate { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Enter valid Email Address")]
        public string? Email { get; set; }

        public bool Inactive { get; set; }

        [StringLength(40)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(40)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(250)]
        public string? Remark { get; set; }

        [Required]
        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "PIN code must be exactly 6 digits and cannot start with 0")]
        [StringLength(6)]
        public string PinCode { get; set; }

        [StringLength(100)]
        public string? Scope { get; set; }

        [Required(ErrorMessage = "Please select Business Type")]
        [StringLength(50)]
        public string BusiType { get; set; }

        [StringLength(50)]
        public string? TanNo { get; set; }

        [StringLength(50)]
        public string? CINNo { get; set; }

        public bool RejectRetrac { get; set; }

        [Required(ErrorMessage = "Please select Currency Type")]
        public int CurrId { get; set; }

        [ForeignKey("CurrId")]
        public Currency Currency { get; set; }

        [StringLength(500)]
        public string? BankDetails { get; set; }

        [Required(ErrorMessage = "Please enter a Location")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Location must contain only letters and spaces")]
        [StringLength(50)]
        public string Location { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Distance must be non-negative")]
        public float Distance { get; set; }

        public float? TDS { get; set; }

        public float? TDSExmptdAmt { get; set; }

        public float? TDSBillval { get; set; }

        public float? TDSDeductper { get; set; }

        public bool TdsDeduct { get; set; }

        [Required(ErrorMessage = "Please select Customer Type")]
        [StringLength(10)]
        public string SupTyp { get; set; }

        public bool TdsDeductInSales { get; set; }

        public bool LineId { get; set; }

        public bool TaxValidate { get; set; }


        // Relationships or Navigation Properties
        public ICollection<ItemSub> ItemSubs { get; set; } = new List<ItemSub>();

    }
}
