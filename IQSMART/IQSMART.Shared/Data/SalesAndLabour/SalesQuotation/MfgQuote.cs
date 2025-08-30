using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation
{
    public class MfgQuote
    {
        [Key]
        public int QuoteId { get; set; }

        [Required(ErrorMessage = "Please select Either Manufacturing Or Labour-Work")]
        public bool MfgOrLab { get; set; } = true; // true = Manufacturing, false = Labour

        [StringLength(10,ErrorMessage = "Prefix cannot be exceed 10 Characters")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage="Quotation Number is Required!..")]
        public string QuoteNo { get; set; }

        [Required(ErrorMessage = "Quotation Date is Required!..")]
        public DateTime QuoteDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; } = DateTime.Now;
        public DateTime? QuoteDateNow { get; set; } = null;

        [Required(ErrorMessage ="Please Select the customer Name!..")]
        public int? CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        public Customer Customer { get; set; }

        public string? KindAttn { get; set; }
        public bool IsSameAsShipping { get; set; } = true;

        public int? ShipAddrsId { get; set; } = null;

        [ForeignKey(nameof(ShipAddrsId))]
        public CustomerIndirect? Consinee { get; set; }

        public int? NoOfItems { get; set; }
        public string? MainRemark { get; set; }

        [Required (ErrorMessage = "Please Select the Currency!..")]
        public int CurrId { get; set; } = 1; // Default to INR

        [ForeignKey(nameof(CurrId))]
        public Currency Currency { get; set; }

        [Precision(18, 4)]
        public decimal TodayVal { get; set; }
        public bool IsCancel { get; set; } = false;

        public string? RefEnqNo { get; set; }
        public DateTime? RefEnqDate { get; set; } = null;
        public string? PayTerms { get; set; }
        public string? DeliveryTems { get; set; }

        [Precision(18, 4)]
        public decimal TotalGrossAmount { get; set; }

        //Discount Percent or Amount based on DiscAmtOrPer

        public bool DiscAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal DiscountPercent { get; set; }

        [Precision(18, 4)]
        public decimal DiscountAmount { get; set; }


        [Precision(18, 4)]
        public decimal TotalBasicAmount { get; set; }

        //Fright
        [Precision(18,4)]
        public decimal FreightCharges { get; set; }

        //packing
        public bool PackingAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal PackingPercent { get; set; }

        [Precision(18,4)]
        public decimal PackingCharges { get; set; }


        //Insurance
        public bool InsuranceAmtOrPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal InsurancePercent { get; set; }

        [Precision(18,4)]
        public decimal InsuranceCharges { get; set; }


        //Tax Rates and Amounts
        [Precision(18, 3)]
        public decimal CGstRate { get; set; }

        [Precision(18, 3)]
        public decimal SGstRate { get; set; }

        [Precision(18, 3)]
        public decimal IGstRate { get; set; }

        [Precision(18, 4)]
        public decimal TotalCGSTAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalSGSTAmount { get; set; }

        [Precision(18, 4)]
        public decimal TotalIGSTAmount { get; set; }

        //Other Charges

        [Precision(18,4)]
        public decimal OtherCharges { get; set; }

        //TCS 
        public bool TCSAmtorPer { get; set; } = true;

        [Precision(18, 4)]
        public decimal TCSPercent { get; set; }

        [Precision(18, 4)]
        public decimal TCSAmount { get; set; }



        [Precision(18, 4)]
        public decimal TotalTaxable { get; set; }

        [Precision(18, 4)]
        public decimal GrandTotal { get; set; }


        //Terms and Conditions
        public int? TermsId { get; set; }

        [ForeignKey(nameof(TermsId))]
        public TermsAndConditions TermsAndConditions { get; set; }


        //Additional Information
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Navigation Property Child Items
        public ICollection<MfgQuoteSub> MfgQuoteSub { get; set; }
    }

}
