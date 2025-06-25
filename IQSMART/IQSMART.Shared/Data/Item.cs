using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data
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

        [Range(0.001, double.MaxValue, ErrorMessage = "Part Weight must be at least 0.001 and greater than zero.")]
        public double? PartWeight { get; set; }

        public string? BinLocation { get; set; }

        public bool ConsiderAsRm { get; set; }



        // 🔹 Physical Properties
        public string? Make { get; set; }

        public int? RmId { get; set; }

        [ForeignKey(nameof(RmId))]
        public RawMaterial? RawMaterial { get; set; }

        public string? Shape { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Density must be numeric.")]
        public string? Density { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Length must be numeric.")]
        public string? Leghth { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Width must be numeric.")]
        public string? Width { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Height must be numeric.")]
        public string? Height { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Thickness must be numeric.")]
        public string? Thickness { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Wall Thickness must be numeric.")]
        public string? WallThickness { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Outer Diameter must be numeric.")]
        public string? OuterDia { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Inner Diameter must be numeric.")]
        public string? InnerDia { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Weight must be numeric.")]
        public string? Weight { get; set; }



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

        public static readonly double[] ValidGstRates =
        {
            0.000, 0.100, 0.250, 1.000, 1.500, 3.000,
            5.000, 6.000, 7.500, 12.000, 18.000, 28.000
        };

        [Precision(5, 3)] // Total 5 digits, 3 after decimal (e.g., 28.000)
        [GstRateValidation]
        public double CGST { get; set; }

        [Precision(5, 3)]
        [GstRateValidation]
        public double SGST { get; set; }

        [Precision(5, 3)]
        [GstRateValidation]
        public double IGST { get; set; }



        // 🔹 Revision
        public string? Rev { get; set; }

        public int? RevItemId { get; set; }



        // 🔹 Audit
        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public class GstRateValidationAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value is double rate)
                {
                    if (ValidGstRates.Contains(Math.Round(rate, 3)))
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        return new ValidationResult("Invalid GST rate. Allowed values: " +
                            string.Join(", ", ValidGstRates));
                    }
                }

                return new ValidationResult("GST rate must be a number.");
            }
        }

    }

}
