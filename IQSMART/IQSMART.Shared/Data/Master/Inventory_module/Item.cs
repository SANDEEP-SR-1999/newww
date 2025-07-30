using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory
{
    using IQSMART.Shared.Data.Master.Inventory_module;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Item
    {
        [Key]
        public int ItemId { get; set; }

        // General Details
        [Required(ErrorMessage = "Item Code/Part No. is required.")]
        [StringLength(200, ErrorMessage = "Item code can't exceed 200 characters.")]
        public string ItemCode { get; set; }

        [Required(ErrorMessage = "Item Name/Description is required.")]
        [StringLength(250, ErrorMessage = "Item name can't exceed 250 characters.")]
        public string ItemName { get; set; }

        [StringLength(500, ErrorMessage = "Item Specification can't exceed 500 characters.")]
        public string? Specification { get; set; }

        [StringLength(50, ErrorMessage = "Drawing No. can't exceed 50 characters.")]
        public string? DrawingNo { get; set; }

        public string? Barcode { get; set; }
        public string? QRCode { get; set; }
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Please select Item-Type Brought-Out / Manufacturing")]
        public string BtOtorMfg { get; set; }

        public string? Remarks { get; set; }

        // Categorization
        [Required(ErrorMessage = "Please select a Category")]
        public int? CategoryCode { get; set; }

        [ForeignKey(nameof(CategoryCode))]
        public Category? Category { get; set; }

        public bool Hide { get; set; }

        // Units
        [Required(ErrorMessage = "Measure Unit is required.")]
        public string MeasureUnit { get; set; }

        [ForeignKey(nameof(MeasureUnit))]
        public UOM? UOM { get; set; }

        public string? PurchaseUnit { get; set; }

        [Precision(18, 4)]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Unit conversion factor must be greater than 0.")]
        public decimal? UnitConvert { get; set; }


        // Inventory
        public string? RackNo { get; set; }

        [Precision(18, 3)]
        public decimal? ROL { get; set; }

        [Precision(18, 3)]
        public decimal? MOL { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Lead Time must be a non-negative number.")]
        public int? leadTime { get; set; }

        [Precision(18, 3)]
        [Range(0, (double)decimal.MaxValue, ErrorMessage = "Part Weight must be a non-negative number.")]
        public decimal PartWeight { get; set; }

        public string? BinLocation { get; set; }
        public bool ConsiderAsRm { get; set; }

        // Physical Properties
        public string? Make { get; set; }

        public int? RmId { get; set; }

        [ForeignKey(nameof(RmId))]
        public RawMaterial? RawMaterial { get; set; }

        public string? Shape { get; set; }

        [Precision(18, 3)]
        public decimal Density { get; set; }

        [Precision(18, 3)]
        public decimal Length { get; set; }

        [Precision(18, 3)]
        public decimal Width { get; set; }

        [Precision(18, 3)]
        public decimal Height { get; set; }

        [Precision(18, 3)]
        public decimal Thickness { get; set; }

        [Precision(18, 3)]
        public decimal WallThickness { get; set; }

        [Precision(18, 3)]
        public decimal OuterDia { get; set; }

        [Precision(18, 3)]
        public decimal InnerDia { get; set; }

        [Precision(18, 3)]
        public decimal Weight { get; set; }

        [Precision(18, 3)]
        [Range(0, (double)decimal.MaxValue, ErrorMessage = "Rate must be a non-negative value.")]
        public decimal Rate { get; set; }

        [Precision(18, 3)]
        [Range(0, (double)decimal.MaxValue, ErrorMessage = "Alternate Rate must be a non-negative value.")]
        public decimal AltRate { get; set; }


        [Required(ErrorMessage = "HSNCode is Required")]
        [RegularExpression(@"^\d{4,8}$", ErrorMessage = "HSN Code must be 4 to 8 digits.")]
        public string HSNCode { get; set; }

        [Required(ErrorMessage = "SACCode is Required")]
        [RegularExpression(@"^\d{4,8}$", ErrorMessage = "SAC Code must be 4 to 8 digits.")]
        public string SACCode { get; set; }

        public string? IsServcS { get; set; }
        public string? IsServcL { get; set; }

        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "CGST must be between 0 and 100")]
        public decimal CGST { get; set; }

        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "SGST must be between 0 and 100")]
        public decimal SGST { get; set; }

        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "IGST must be between 0 and 100")]
        public decimal IGST { get; set; }

        // Revision
        public string? Rev { get; set; }
        public int? RevItemId { get; set; }

        // Audit
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }


        // UI Only
        [NotMapped]
        public string CategoryNameDisplay =>
            string.IsNullOrWhiteSpace(Category?.CategoryName) ? "N/A" : Category.CategoryName;

        [NotMapped]
        public string BtOtorMfgDisplay =>
            BtOtorMfg == "BtOt" ? "Brought-Out" :
            BtOtorMfg == "Mfg" ? "Manufacturing" : "N/A";
    }

}
