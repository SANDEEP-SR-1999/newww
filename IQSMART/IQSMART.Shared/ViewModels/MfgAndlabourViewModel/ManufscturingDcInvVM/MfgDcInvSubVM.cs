using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufscturingDcInvVM
{
    public class MfgDcInvSubVM
    {
        public int DcInvSubId { get; set; }
        public int DcInvId { get; set; }
        public int SlNo { get; set; }
        public string? LineId { get; set; }

        [Required(ErrorMessage = "Please select ItemCode.")]
        public int? ItemId { get; set; }

        public ItemVM? SelectedItem { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
        public string? HsnCode { get; set; }
        public string? MeasureUnit { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public decimal? Qty { get; set; }

        public decimal? BalQty { get; set; }

        [Required(ErrorMessage = "Unit price is required.")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Unit price must be greater than 0.")]
        public decimal? UnitPrice { get; set; }

        public string? Remarks { get; set; }

        public int RefPoId { get; set; }
        public string? RefPoNo { get; set; }
        public DateTime? RefPoDate { get; set; }
        public DateTime? PoDueDate { get; set; }
        public int RejQty { get; set; }
        public int RewQty { get; set; }

        [Required]
        public string TypeOfPo { get; set; } = string.Empty;

        public int? CostId { get; set; }
        public bool DcTally { get; set; } = false;


        public bool IsEditable { get; set; } = false;
    }

}
