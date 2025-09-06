using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM
{
    public class EnquirySubItemVM
    {
        [Required(ErrorMessage = "Please select ItemCode? ItemCode is required.")]
        public int ItemId { get; set; }
        public int EnquirySubId { get; set; }

        public int Slno { get; set; }

        public string ItemName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please select ItemCode? ItemCode is required.")]
        public string ItemCode { get; set; } = string.Empty;
        public string Uom { get; set; } = string.Empty;
        public string Hsn { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public int CostId { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string Remarks { get; set; } = string.Empty;

        private decimal _qty;

        [Required(ErrorMessage = "Please enter a valid quantity. Quantity should not be empty.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        [Precision(18, 3)]
        public decimal Qty
        {
            get => _qty;
            set
            {
                _qty = value;

                if (BalQty <= 0)
                    BalQty = value;
            }
        }

        public decimal BalQty { get; set; }

        public ItemVM? SelectedItem { get; set; }

        public bool IsEditing { get; set; } = false;

    }

}
