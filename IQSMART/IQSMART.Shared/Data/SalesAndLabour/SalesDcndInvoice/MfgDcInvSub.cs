using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice
{
    public class MfgDcInvSub
    {
        [Key]
        public int DcInvSubId { get; set; }

        public int DcInvId { get; set; }
        [ForeignKey(nameof(DcInvId))]
        public MfgDcInv MfgDcInv { get; set; }

        public int SlNo { get; set; }
        public string? LineId { get; set; }

        [Required(ErrorMessage = "Please select ItemCode.")]
        public int? ItemId { get; set; }
        [ForeignKey(nameof(ItemId))]
        public Item? Item { get; set; }

        [Required(ErrorMessage = "Please enter the quantity.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        [Precision(18, 3)]
        public decimal Qty { get; set; }


        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        [Precision(18, 3)]
        public decimal PoBalQty { get; set; }

        public string? Remarks { get; set; }

        public int RefPoId { get; set; }
        public string? RefPoNo { get; set; }
        public DateTime? RefPoDate { get; set; }
        public DateTime? PoDueDate { get; set; }

        [Required]
        public string TypeOfPo { get; set; } = string.Empty;



        public int? CostId { get; set; }
        [ForeignKey(nameof(CostId))]
        public CostCenter? CostCenter { get; set; }
    }

}
