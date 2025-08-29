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
        public decimal? Qty { get; set; }

        public decimal? BalQty { get; set; }

        [Required(ErrorMessage = "Please enter the Price")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal? Price { get; set; }

        // ---------------- DISCOUNT ----------------
        private decimal? _discountPercent;
        private decimal? _discountAmount;

        [Range(0, 100, ErrorMessage = "Discount % must be between 0 and 100")]
        public decimal? DiscountPercent
        {
            get => _discountPercent;
            set
            {
                _discountPercent = value;
                if (value.HasValue && GrossAmount > 0)
                {
                    _discountAmount = Math.Round(GrossAmount * (value.Value / 100), Precision);
                }
                else if (!value.HasValue)
                {
                    _discountAmount = null;
                }
            }
        }

        [Range(0, double.MaxValue, ErrorMessage = "Discount Amount cannot be negative")]
        public decimal? DiscountAmount
        {
            get => _discountAmount;
            set
            {
                _discountAmount = value;
                if (value.HasValue && GrossAmount > 0)
                {
                    _discountPercent = Math.Round((value.Value / GrossAmount) * 100, Precision);
                }
                else if (!value.HasValue)
                {
                    _discountPercent = null;
                }
            }
        }

        // ---------------- TAX ----------------
        [Range(0, 100, ErrorMessage = "CGST % must be between 0 and 100")]
        public decimal? CgstRate { get; set; }

        [Range(0, 100, ErrorMessage = "SGST % must be between 0 and 100")]
        public decimal? SgstRate { get; set; }

        [Range(0, 100, ErrorMessage = "IGST % must be between 0 and 100")]
        public decimal? IgstRate { get; set; }

        // ---------------- COMPUTED FIELDS ----------------
        public int Precision { get; set; } = 4;

        public decimal GrossAmount => Math.Round((Qty ?? 0) * (Price ?? 0), Precision);

        public decimal BasicAmount => Math.Round(GrossAmount - (DiscountAmount ?? 0), Precision);

        // ✅ Tax Calculations
        public decimal CgstAmount => Math.Round((BasicAmount * (CgstRate ?? 0)) / 100, Precision);

        public decimal SgstAmount => Math.Round((BasicAmount * (SgstRate ?? 0)) / 100, Precision);

        public decimal IgstAmount => Math.Round((BasicAmount * (IgstRate ?? 0)) / 100, Precision);


        // ---------------- OTHER ----------------
        public string? Remarks { get; set; }
        public bool IsEditable { get; set; } = false;
    }



}
