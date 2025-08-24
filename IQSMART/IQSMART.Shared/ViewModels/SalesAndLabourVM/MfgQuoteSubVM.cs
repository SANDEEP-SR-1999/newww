using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.SalesAndLabourVM
{
    using System.ComponentModel.DataAnnotations;

    public class MfgQuoteSubVM
    {
        public int Id { get; set; }
        public int? QuoteId { get; set; }

        [ForeignKey(nameof(QuoteId))]
        public MfgQuote MfgQuote { get; set; }
        public int? SlNo { get; set; }

        // ---------------- ITEM ----------------
        [Required(ErrorMessage = "Please select Item Code")]
        public int? ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public ItemVM ItemVM { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? HsnCode { get; set; }
        public string? UOM { get; set; }

        // ---------------- QUANTITY & PRICE ----------------
        [Required(ErrorMessage = "Please enter the Quantity")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal Qty { get; set; }

        public decimal BalQty { get; set; }

        [Required(ErrorMessage = "Please enter the Price")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        // ---------------- DISCOUNT ----------------
        [Range(0, 100, ErrorMessage = "Discount % must be between 0 and 100")]
        public decimal DiscountPercent { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discount Amount cannot be negative")]
        public decimal DiscountAmount { get; set; } = 0;

        // ---------------- TAX ----------------
        [Range(0, 100, ErrorMessage = "GST % must be between 0 and 100")]
        public decimal GSTRate { get; set; }    // e.g., 18 means 18%


        [Range(0, 100, ErrorMessage = "IGST % must be between 0 and 100")]
        public decimal IGSTRate { get; set; }   // e.g., 18 means 18%

        // ---------------- COMPUTED FIELDS (4 DECIMAL PLACES) ----------------
        public int Precision { get; set; } = 4; // user-defined rounding precision

        public decimal GrossAmount => Math.Round(Qty * Price, Precision);

        public decimal BasicAmount
        {
            get
            {
                var discount = DiscountPercent > 0
                    ? GrossAmount * (DiscountPercent / 100)
                    : DiscountAmount;
                return Math.Round(GrossAmount - discount, Precision);
            }
        }

        public decimal GSTAmount => Math.Round((BasicAmount * GSTRate) / 100, Precision);

        public decimal IGSTAmount => Math.Round((BasicAmount * IGSTRate) / 100, Precision);

        public decimal LineTotal => Math.Round(BasicAmount + GSTAmount + IGSTAmount, Precision);

        // ---------------- OTHER ----------------
        public string? Remarks { get; set; }

        public bool IsEditable { get; set; } = false;

    }

}
