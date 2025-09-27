using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufacturingPoVM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels.MfgAndlabourViewModel.ManufscturingDcInvVM
{
    public class MfgDcInvVM
    {
        public int DcInvId { get; set; }

        [StringLength(10, ErrorMessage = "Prefix cannot exceed 10 characters.")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Suffix is Required")]
        public string Suffix { get; set; }

        [Required(ErrorMessage = "DC Number is required.")]
        public string DcNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "DC Date is required.")]
        public DateTime DcDate { get; set; } = DateTime.Now;

        public DateTime DcDateT { get; set; } = DateTime.Now;
        public string? PoNo { get; set; }
        public DateTime? PoDate { get; set; }
        public string? ModeOfTrasnport { get; set; }
        public string? SubSupplyType { get; set; }

        [Required(ErrorMessage = "Customer selection is required.")]
        public int CustId { get; set; }
        public string? CustName { get; set; }

        public int? AltCustId { get; set; }
        public string? CustomerIndirect { get; set; }

        public string? DcRemark { get; set; }
        public string? Towards { get; set; }
        public string? StoreId { get; set; }
        public string? TransFrom { get; set; }
        public string? TransTo { get; set; }

        [Required(ErrorMessage = "Vehicle No is required.")]
        [RegularExpression(@"^[A-Z]{2}[0-9]{1,2}[A-Z]{1,2}[0-9]{4}$", ErrorMessage = "Invalid Vehicle No (e.g., KA01AB1234).")]
        public string VehicleNo { get; set; } = string.Empty;

        public string? eSugamNo { get; set; }
        public DateTime? eSugamDate { get; set; }
        public bool WithoutPoDC { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        [MinLength(1, ErrorMessage = "At least one DC item is required.")]
        public List<MfgDcInvSubVM> MfgDcSubVM { get; set; } = new();
    }

}
