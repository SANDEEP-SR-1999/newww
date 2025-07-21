using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Company_Module
{
    public class Companydetail
    {
        [Key]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Company Name is required.")]
        [MaxLength(150, ErrorMessage = "Company Name cannot exceed 150 characters.")]
        public string CompanyName { get; set; }

        [MaxLength(20, ErrorMessage = "Company Code cannot exceed 20 characters.")]
        public string? CompanyCode { get; set; }

        [MaxLength(100, ErrorMessage = "Business Type cannot exceed 100 characters.")]
        public string? BusinessType { get; set; }

        [MaxLength(100, ErrorMessage = "Industry Type cannot exceed 100 characters.")]
        public string? IndustryType { get; set; }

        [Required(ErrorMessage = "Registered Address is required.")]
        [MaxLength(300, ErrorMessage = "Registered Address cannot exceed 300 characters.")]
        public string RegisteredAddress { get; set; }

        [MaxLength(300, ErrorMessage = "Billing Address cannot exceed 300 characters.")]
        public string? BillingAddress { get; set; }

        [MaxLength(300, ErrorMessage = "Shipping Address cannot exceed 300 characters.")]
        public string? ShippingAddress { get; set; }

        [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string? City { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [MaxLength(100, ErrorMessage = "State cannot exceed 100 characters.")]
        public string State { get; set; }

        public int StateCode { get; set; }

        [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string? Country { get; set; }

        [Required(ErrorMessage = "ZipCode/PinCode is required.")]
        [MaxLength(20, ErrorMessage = "Zip Code cannot exceed 20 characters.")]
        public string ZipCode { get; set; }

        [MaxLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters.")]
        [RegularExpression(@"^\+?[0-9\- ]{7,20}$", ErrorMessage = "Phone Number must contain only digits, spaces, dashes or an optional '+' sign.")]
        public string? PhoneNumber { get; set; }

        [MaxLength(15, ErrorMessage = "Mobile Number cannot exceed 15 digits.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Mobile Number must be a valid 10-digit Indian number starting with 6-9.")]
        public string? MobileNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string? EmailId { get; set; }

        [MaxLength(100, ErrorMessage = "Website cannot exceed 100 characters.")]
        public string? Website { get; set; }

        [Required(ErrorMessage = "GSTIN is required.")]
        [MaxLength(15, ErrorMessage = "GSTIN must be 15 characters.")]
        [RegularExpression(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}[Z]{1}[0-9A-Z]{1}$", ErrorMessage = "Invalid GSTIN format.")]
        public string GSTIN { get; set; }

        [Required(ErrorMessage = "PAN is required.")]
        [MaxLength(10, ErrorMessage = "PAN must be 10 characters.")]
        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN format.")]
        public string PAN { get; set; }

        [MaxLength(30, ErrorMessage = "IEC Number cannot exceed 30 characters.")]
        public string? IECNumber { get; set; }

        public bool IsEOURegistered { get; set; }

        [MaxLength(50, ErrorMessage = "EOU Type cannot exceed 50 characters.")]
        public string? EOUType { get; set; }

        [MaxLength(50, ErrorMessage = "LUT Number cannot exceed 50 characters.")]
        public string? LUTNumber { get; set; }

        [MaxLength(30, ErrorMessage = "Bank AD Code cannot exceed 30 characters.")]
        public string? BankAuthorizedDealerCode { get; set; }

        [MaxLength(50, ErrorMessage = "EOU Registration No. cannot exceed 50 characters.")]
        public string? EOURegistrationNo { get; set; }

        public DateTime? EOURegistrationDate { get; set; }

        [MaxLength(20, ErrorMessage = "EOU Status cannot exceed 20 characters.")]
        public string? EOUStatus { get; set; }

        public DateTime? EOUValidityTill { get; set; }

        [Required(ErrorMessage = "Select Financial Year Type.")]
        [MaxLength(20, ErrorMessage = "Financial Year Type cannot exceed 20 characters.")]
        public string FinancialYearType { get; set; } // e.g., Apr-Mar, Jan-Dec

        [Range(0, double.MaxValue, ErrorMessage = "Opening Balance must be 0 or a positive value.")]
        public decimal OpeningBalance { get; set; }

        [Required(ErrorMessage = "Opening Balance Date is required.")]
        public DateTime? OpeningBalanceDate { get; set; }

        public byte[]? LogoImage { get; set; }

        [MaxLength(250, ErrorMessage = "Logo URL cannot exceed 250 characters.")]
        public string? LogoUrl { get; set; }

        [MaxLength(5, ErrorMessage = "Currency code must be 3-5 characters.")]
        public string? CurrencyCode { get; set; } // e.g., INR

        [MaxLength(100, ErrorMessage = "TimeZone cannot exceed 100 characters.")]
        public string? TimeZone { get; set; } // e.g., Asia/Kolkata

        [MaxLength(21, ErrorMessage = "CIN cannot exceed 21 characters.")]
        public string? CIN { get; set; }

        [MaxLength(15, ErrorMessage = "TIN cannot exceed 15 characters.")]
        public string? TIN { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(100, ErrorMessage = "CreatedBy cannot exceed 100 characters.")]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; } = DateTime.Now;

        [MaxLength(100, ErrorMessage = "ModifiedBy cannot exceed 100 characters.")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}
