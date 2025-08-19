using IQSMART.Shared.Data.Master.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation
{
    public class MfgQuoteSub
    {
        [Key]
        public int QuoteSubId { get; set; }
        public int QuoteId { get; set; }

        [ForeignKey(nameof(QuoteId))]
        public MfgQuote MfgQuote { get; set; }

        public int SlNo { get; set; }

        [Required(ErrorMessage="Please select ItemCode")]
        public int? ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public Item Item { get; set; }

        [Required(ErrorMessage="Please Enter the Quantity")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        [Precision(18, 3)]
        public decimal Qty { get; set; }

        [Precision(18, 3)]
        public decimal BalQty { get; set; }

        [Required(ErrorMessage="Please Enter the Pice")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        [Precision(18, 4)]
        public decimal Price { get; set; }
        public bool Quotetally { get; set; } = false; // true if the item is quoted fully, false if not


        [Precision(18, 3)]
        public decimal DiscountPercent { get; set; }

        [Precision(18, 4)]
        public decimal DiscountAmount { get; set; }
        [Precision(18, 4)]
        public decimal GrossAmount { get; set; }// Qty * Rate (before discount)
        [Precision(18, 4)]
        public decimal BasicAmount { get; set; }// GrossAmount - DiscountAmount (taxable value before tax)

        [Precision(18, 4)]
        public decimal GSTRate { get; set; }         // e.g., 9 + 9 = 18%

        [Precision(18, 4)]
        public decimal GSTAmount { get; set; }
        
        public decimal IGSTRate { get; set; }         // e.g., 18

        [Precision(18, 4)]
        public decimal IGSTAmount { get; set; }

        // ---- Line Total ----
        // LineTotal = BasicAmount + CGSTAmount + SGSTAmount + IGSTAmount
        [Precision(18, 4)]
        public decimal LineTotal { get; set; }
        public string? Remarks { get; set; }
    }
}
