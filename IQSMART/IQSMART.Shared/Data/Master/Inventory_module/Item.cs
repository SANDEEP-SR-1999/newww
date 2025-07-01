using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Item
    {
        // 🔹 Primary Key
        [Key]
        public int ItemId { get; set; }


        // 🔹 General Details
        [Required(ErrorMessage = "Item Code/Part No. is required.")]
        [StringLength(200,ErrorMessage = "Item code can't exceed 200 characters.")]
        public string ItemCode { get; set; }

        [Required(ErrorMessage = "Item Name/Description is required.")]
        [StringLength(250, ErrorMessage = "Item code can't exceed 250 characters.")]
        public string ItemName { get; set; }

        [StringLength(500, ErrorMessage = "Item Specification can't exceed 250 characters.")]
        public string? Specification { get; set; }

        [StringLength(50)]
        public string? DrawingNo { get; set; }

        public string? Barcode { get; set; }

        public string? QRCode { get; set; }

        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Please select Item-Type Brought-Out / Manufacturing")]
        public string BtOtorMfg { get; set; }
        public string? Remarks { get; set; }

        // 🔹 Categorization

        [Required(ErrorMessage = "Please select a Category")]
        public int? CategoryCode { get; set; }

        [ForeignKey(nameof(CategoryCode))]
        public Category? Category { get; set; }

        public bool Hide { get; set; }


        // 🔹 Units
        [Required(ErrorMessage = "Measure Unit is required.")]
        public string MeasureUnit { get; set; }

        [ForeignKey(nameof(MeasureUnit))]
        public UOM? UOM { get; set; }

        public string? PurchaseUnit { get; set; }

        [Precision(18, 4)]
        [Range(0.0001, double.MaxValue, ErrorMessage = "Unit conversion factor must be greater than 0.")]
        public double? UnitConvert { get; set; }



        // 🔹 Inventory
        public string? RackNo { get; set; }

        [Precision(18, 3)]
        public double? ROL { get; set; }

        [Precision(18, 3)]
        public double? MOL { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Lead Time must be a non-negative number.")]
        public int? leadTime { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Lead Time must be a non-negative number.")]
        public double PartWeight { get; set; }

        public string? BinLocation { get; set; }

        public bool ConsiderAsRm { get; set; }



        // 🔹 Physical Properties
        public string? Make { get; set; }

        public int? RmId { get; set; }

        [ForeignKey(nameof(RmId))]
        public RawMaterial? RawMaterial { get; set; }

        public string? Shape { get; set; }

        [Precision(18, 3)]
        public double Density { get; set; }

        [Precision(18, 3)]
        public double Length { get; set; }

        [Precision(18, 3)]
        public double Width { get; set; }

        [Precision(18, 3)]
        public double Height { get; set; }

        [Precision(18, 3)]
        public double Thickness { get; set; }

        [Precision(18, 3)]
        public double WallThickness { get; set; }


        [Precision(18, 3)]
        public double OuterDia { get; set; }


        [Precision(18, 3)]
        public double InnerDia { get; set; }


        [Precision(18, 3)]
        public double Weight { get; set; }

        // 🔹 Pricing & Tax

        [Precision(18, 3)]
        [Range(0, double.MaxValue, ErrorMessage = "Rate must be a non-negative value.")]
        public double Rate { get; set; }

        [Precision(18, 3)]
        [Range(0, double.MaxValue, ErrorMessage = "Alternate Rate must be a non-negative value.")]
        public double AltRate { get; set; }

        [Required(ErrorMessage ="HSNCode is Required")]
        [RegularExpression(@"^\d{4,8}$", ErrorMessage = "HSN Code must be 4 to 8 digits.")]
        public string HSNCode { get; set; }

        [Required(ErrorMessage = "SACCode is Required")]
        [RegularExpression(@"^\d{4,8}$", ErrorMessage = "SAC Code must be 4 to 8 digits.")]
        public string SACCode { get; set; }

        public string? IsServcS { get; set; }

        public string? IsServcL { get; set; }



        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "CGST must be between 0 and 100")]
        public double CGST { get; set; }

        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "SGST must be between 0 and 100")]
        public double SGST { get; set; }

        [Precision(5, 3)]
        [Range(0, 100, ErrorMessage = "IGST must be between 0 and 100")]
        public double IGST { get; set; }


        // 🔹 Revision
        public string? Rev { get; set; }

        public int? RevItemId { get; set; }



        // 🔹 Audit
        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Returns the display-friendly name of the Category.
        /// If the Category or CategoryName is null or empty, returns "N/A".
        /// This property is for UI display purposes only and is not stored in the database.
        /// </summary>
        [NotMapped]
        public string CategoryNameDisplay =>
            string.IsNullOrWhiteSpace(Category?.CategoryName) ? "N/A" : Category.CategoryName;

        /// <summary>
        /// Returns a human-readable version of the Item Type (BtOt or Mfg).
        /// </summary>
        [NotMapped]
        public string BtOtorMfgDisplay =>
            BtOtorMfg == "BtOt" ? "Brought-Out" :
            BtOtorMfg == "Mfg" ? "Manufacturing" : "N/A";



    }

}
