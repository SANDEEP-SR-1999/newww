using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice
{
    public class MfgDcInv
    {
        [Key]
        public int DcInvId { get; set; }

        [StringLength(10, ErrorMessage = "Prefix cannot exceed 10 characters.")]
        public string? Prefix { get; set; }
        [Required]
        public string Suffix { get; set; }

        [Required(ErrorMessage = "DC Number is required.")]
        public string DcNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "DC Date is required.")]
        public DateTime DcDate { get; set; } = DateTime.Now;

        public DateTime DcDateT { get; set; } = DateTime.Now;
        public string? PoNo { get; set; }
        public DateTime? PoDate { get; set; }
        public string? ModeOfTrasnport { get; set; }

        [Required(ErrorMessage = "Vehicle No is required.")]
        [RegularExpression(@"^[A-Z]{2}[0-9]{1,2}[A-Z]{1,2}[0-9]{4}$", ErrorMessage = "Invalid Vehicle No (e.g., KA01AB1234).")]
        public string VehicleNo { get; set; } = string.Empty;

        public string? SubSupplyType { get; set; }
        public string? StoreId { get; set; }

        [Required(ErrorMessage = "Customer selection is required.")]
        public int CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        public Customer Customer { get; set; }

        public int? AltCustId { get; set; }
        [ForeignKey(nameof(AltCustId))]
        public CustomerIndirect? Consignee { get; set; }

        public string? eSugamNo { get; set; }
        public DateTime? eSugamDate { get; set; }
        public string? TransFrom { get; set; }
        public string? TransTo { get; set; }
        public string? Towards { get; set; }
        public string? DcRemark { get; set; }
        public bool WithoutPoDc { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual ICollection<MfgDcInvSub> MfgDcSub { get; set; } = new List<MfgDcInvSub>();
    }
}
