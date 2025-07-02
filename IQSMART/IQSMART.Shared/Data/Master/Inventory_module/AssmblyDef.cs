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
    [Index(nameof(AssmblyID), nameof(ItemId), IsUnique = true)]
    public class AssmblyDef
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Assembly Name is required")]
        public int AssmblyID { get; set; }

        [Required(ErrorMessage = "Item-Code/Part No. is required")]
        public int ItemId { get; set; }

        [ForeignKey(nameof(AssmblyID))]
        public Item? AssemblyItem { get; set; }

        [ForeignKey(nameof(ItemId))]
        public Item? PartItem { get; set; }

        [Required(ErrorMessage = "Utility Qty. is required")]
        [Precision(18, 3)]
        [Range(0, 999999999999.999, ErrorMessage = "Utility Qty. must be non-negative")]
        public decimal UtilQty { get; set; }

        public int SlNo { get; set; }

        public int CostCentreID { get; set; }

        [Precision(18, 3)]
        [Range(0, 999999999999.999, ErrorMessage = "Bal Qty. must be non-negative")]
        public decimal BalQty { get; set; }

        public bool Cancel { get; set; }

        public int? ProcessId { get; set; }

        [ForeignKey(nameof(ProcessId))]
        public Process? Process { get; set; }

        public bool Stock { get; set; }
        public bool PR { get; set; }
        public bool SubConPR { get; set; }
        public bool Completed { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Returns the display-friendly name of the Assembly (ItemCode of the AssemblyItem).
        /// </summary>
        [NotMapped]
        public string AssemblyNameDisply =>
            !string.IsNullOrWhiteSpace(AssemblyItem?.ItemCode) ? AssemblyItem.ItemCode : "N/A";

        /// <summary>
        /// Returns the display-friendly ItemCode of the part item.
        /// </summary>
        [NotMapped]
        public string ItemCodeDisply =>
            !string.IsNullOrWhiteSpace(PartItem?.ItemCode) ? PartItem.ItemCode : "N/A";

        /// <summary>
        /// Indicates whether the row is editable in the UI (not stored in DB).
        /// </summary>
        [NotMapped]
        public bool IsEditable { get; set; } = false;


    }

}
