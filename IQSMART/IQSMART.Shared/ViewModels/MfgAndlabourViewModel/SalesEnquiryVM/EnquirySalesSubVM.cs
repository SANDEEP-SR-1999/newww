using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM
{
    public class EnquirySalesSubVM
    {
        public int EnquirySubId { get; set; }

        [Required]
        public int EnquiryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Serial number must be greater than zero.")]
        public int SlNo { get; set; }

        public ItemVM? SelectedItem { get; set; }

        [Required(ErrorMessage = "Please select an Item. Item-Code is Required!..")]
        public int? ItemId { get; set; }

        public string? ItemCode { get; set; } 
        public string? ItemName { get; set; } 

        [Required(ErrorMessage = "Unit of Measurement is Required")]
        [StringLength(20, ErrorMessage = "UOM cannot exceed 20 characters.")]
        public string UOM { get; set; }
        public string? HsnCode { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal? Qty { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Balance quantity cannot be negative.")]
        public decimal? BalQty { get; set; }

        public decimal UnitPrice { get; set; }

        [StringLength(250, ErrorMessage = "Remark should not exceed 250 characters.")]
        public string? Remark { get; set; }

        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }   // for UI dropdown

        public bool IsEditable { get; set; } = true;
    }

}
