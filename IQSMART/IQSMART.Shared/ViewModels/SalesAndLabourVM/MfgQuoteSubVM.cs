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
    public class MfgQuoteSubVM
    {
        public int Id { get; set; }
        public int? QuoteId { get; set; }
        public int? SlNo { get; set; }
        public string? RFQ { get; set; }

        // ---------------- ITEM ----------------
        [Required(ErrorMessage = "Please select Item Code")]
        public int? ItemId { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? HsnCode { get; set; }
        public string? UOM { get; set; }

        // ---------------- COST CENTER ----------------
        public int? CostId { get; set; }
        public string? CostCenterName { get; set; }

        // ---------------- QUANTITY & PRICE ----------------
        [Required(ErrorMessage = "Please enter the Quantity")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        [Precision(18, 4)]
        public decimal Qty { get; set; }

        [Precision(18, 4)]
        public decimal BalQty { get; set; }

        [Required(ErrorMessage = "Please enter the Unit Price")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        // ---------------- DISCOUNT ----------------
        [Precision(18, 3)]
        public decimal LineDiscountPercent { get; set; }

        [Precision(18, 4)]
        public decimal LineDiscountAmount { get; set; }

        // ---------------- TAX RATES ----------------
        [Precision(18, 2)]
        public decimal LineCGSTRate { get; set; }

        [Precision(18, 2)]
        public decimal LineSGSTRate { get; set; }

        [Precision(18, 2)]
        public decimal LineIGSTRate { get; set; }

        // ---------------- COMPUTED PROPERTIES ----------------
        public decimal LineGross => Qty * UnitPrice;

        public decimal LineBasicAmount => LineGross - LineDiscountAmount;

        public decimal LineCGSTAmount => (LineBasicAmount * LineCGSTRate / 100m);

        public decimal LineSGSTAmount => (LineBasicAmount * LineSGSTRate / 100m);

        public decimal LineIGSTAmount => (LineBasicAmount * LineIGSTRate / 100m);

        // ---------------- OTHER ----------------
        public string? Remarks { get; set; }
        public bool IsEditable { get; set; } = false;
    }

}
