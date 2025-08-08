using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.HumanResourceMaster_Module
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    namespace IQSMART.Shared.Data.Master.HumanResourceMaster_Module
    {
        public class Staff
        {
            [Key]
            public int StaffID { get; set; }

            [StringLength(150, ErrorMessage = "Employee BioMetricId cannot exceed 150 characters.")]
            public string? BioMetricId { get; set; }

            [Required(ErrorMessage = "Please enter Employee ID.")]
            [StringLength(150)]
            public string? StaffRefId { get; set; }

            [Required(ErrorMessage = "Please enter full name.")]
            [StringLength(150, ErrorMessage = "Employee StaffName cannot exceed 150 characters.")]
            public string? StaffName { get; set; }
            [Required(ErrorMessage = "Please enter Employee Date Of Birth.")]
            public DateTime? DOB { get; set; }

            [Required(ErrorMessage = "Please select gender.")]
            [StringLength(25)]
            public string? Gender { get; set; }

            [Required(ErrorMessage = "Please select Employee Designation.")]
            [StringLength(150, ErrorMessage = "Employee Designation cannot exceed 150 characters.")]
            public string? Designation { get; set; }

            [Required(ErrorMessage = "Please select Employee Department.")]
            [StringLength(150, ErrorMessage = "Employee Department cannot exceed 150 characters.")]
            public string? Department { get; set; }

            [Required(ErrorMessage = "Please enter Employee Date of Joining.")]
            public DateTime? DOJ { get; set; }

            [Required(ErrorMessage = "Please enter Employee mobile number.")]
            [StringLength(13)]
            [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Enter a valid mobile number.")]
            public string? PhoneNo { get; set; } // phone number

            [StringLength(50)]
            [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage = "Enter the valid gmail...")]
            public string? Gmail { get; set; }    // mail

            [Required(ErrorMessage = "Please enter Employee present address.")]
            [StringLength(250, ErrorMessage = "Employee present address cannot exceed 250 characters.")]
            public string? presentAddr { get; set; } /// present address

            [StringLength(250, ErrorMessage = "Employee permnent address cannot exceed 250 characters.")]
            public string? permnentAddr { get; set; } ///permnent address


            [Required(ErrorMessage = "Please select Employee RelationType")]
            [StringLength(100)]
            public string? RelationType { get; set; }

            [StringLength(150, ErrorMessage = "Employee Father/HusbName cannot exceed 150 characters.")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only alphabets are allowed.")]
            public string? FatherHusbName { get; set; }

            [Required(ErrorMessage = "Please enter Employee City.")]
            [StringLength(150, ErrorMessage = "Employee City cannot exceed 150 characters.")]
            public string? City { get; set; }

            [Range(0, float.MaxValue, ErrorMessage = "Height must be a positive number.")]
            public float Height { get; set; }
            [StringLength(50)]
            public string? BloodGroup { get; set; }

            [StringLength(25)]
            public string? Critieria { get; set; }

            [Required(ErrorMessage = "Please Select Employee Reporting.")]
            [StringLength(25)]
            public string? Reporting { get; set; }

            [StringLength(250, ErrorMessage = "Employee language read cannot exceed 250 characters.")]
            public string? LRead { get; set; }
            [StringLength(250)]
            public string? LWrite { get; set; }
            [StringLength(250)]
            public string? LSpeek { get; set; }

            [Range(0, float.MaxValue, ErrorMessage = "Total experience must be a positive number.")]
            public float TotExp { get; set; }

            [Range(0, float.MaxValue, ErrorMessage = "Relevant experience must be a positive number.")]
            public float RelExp { get; set; }

            [StringLength(15)]
            [Required(ErrorMessage = "Please select Status.")]
            public string? Status { get; set; }


            [StringLength(20)]
            [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Grace Hours must be in HH:mm format (00:00 to 23:59).")]
            public string? WorkingHrs { get; set; }


            [StringLength(20)]
            [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Grace Hours must be in HH:mm format (00:00 to 23:59).")]
            public string? GraceHrs { get; set; }

            public bool OtCount { get; set; }
            public bool IsUser { get; set; }

            public string? OtherDet { get; set; }

            public byte[]? Img { get; set; }



            [StringLength(25)]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "UAN must be a 12-digit number.")]

            public string? UANNo { get; set; }

            [StringLength(25)]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar must be a 12-digit number.(eg.456541755057)")]
            public string? Aadhaar { get; set; }

            [StringLength(25)]
            [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN card number.(eg.KOIPS6386P)")]
            public string? PAN { get; set; }
            [StringLength(250)]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "ESIC must be a 10-digit number.(eg.3214567890)")]
            public string? ESICodeNo { get; set; }
            [StringLength(250)]
            [RegularExpression(@"^[A-Z]{2,5}[0-9]{2,7}[A-Z0-9]{1,10}$", ErrorMessage = "Invalid PF number.(eg:IN1234567XY)")]
            public string? PFCodeNo { get; set; }

            [StringLength(150)]
            public string? Password { get; set; }

            [StringLength(25)]

            [RegularExpression(@"^\d{9,18}$", ErrorMessage = "Account number must be between 9 and 18 digits.(eg.0530108039858)")]
            public string? AccNo { get; set; }

            [StringLength(50)]
            [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Enter Valid IFSC Code..(eg.CNRB0000530)")]
            public string? IFSC { get; set; }

            [StringLength(150, ErrorMessage = "Employee Bank Name cannot exceed 150 characters.")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only alphabets are allowed.(eg.CANARA BANK)")]
            public string? BankName { get; set; }

            [StringLength(250, ErrorMessage = "Employee Branch Name cannot exceed 250 characters.")]
            public string? BranchName { get; set; }

            [StringLength(250, ErrorMessage = "Employee Bank Address cannot exceed 250 characters.")]
            public string? BankAddress { get; set; }


            [StringLength(50, ErrorMessage = "Employee BankState cannot exceed 50 characters.")]
            public string? BankState { get; set; }

            [StringLength(40)]
            public string? CreatedBy { get; set; }

            public DateTime? CreatedDate { get; set; }

            [StringLength(40)]
            public string? ModifiedBy { get; set; }

            public DateTime? ModifiedDate { get; set; }

        }

    }

}
