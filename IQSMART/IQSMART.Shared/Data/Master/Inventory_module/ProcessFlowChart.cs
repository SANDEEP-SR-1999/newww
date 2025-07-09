using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.Inventory;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory_module
{
    public class ProcessFlowChart
    {
        [Key]
        public int Id { get; set; }
        public int ItemId { get; set; }

        [ForeignKey (nameof(ItemId))]
        public Item? Item { get; set; }

        [Required]
        public int SlNo { get; set; }

        [Required(ErrorMessage ="Please select the Process.")]
        public int ProcId { get; set; }

        [ForeignKey(nameof(ProcId))]
        public Process? Process { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "RM Weight must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal RmWt { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Component Weight must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal CompWt { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Scrap Weight must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal ScrapWt { get; set; }

        public int? ScrapEndBit { get; set; }

        [ForeignKey(nameof(ScrapEndBit))]
        public RawMaterial? RawMaterial { get; set; }

        public int MachId { get; set; }
        [ForeignKey(nameof(MachId))]
        public Machine? Machine { get; set; }

        public int VendorCode { get; set; }
        [ForeignKey(nameof(VendorCode))]
        public Vendor? Vendor { get; set; }

        public string? Remarks { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Rate must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal Rate { get; set; }

        public string? Program { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Cycle Time must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal CycleTime { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Setting Time must be a non-negative number.")]
        [Precision(18, 2)]
        public decimal SettingTime { get; set; }

        public bool BOM { get; set; }=false;
        public bool Inspection { get; set; } = false;
        public bool ProcessSkip { get; set; } = false;
        public int FRCId { get; set; }
        [ForeignKey(nameof(FRCId))]
        public Grouping? Grouping { get; set; }

    }
}
