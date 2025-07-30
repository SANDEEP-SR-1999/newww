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

            // 1. Basic Details
            [Required(ErrorMessage = "Please enter Employee ID/Biometric ID.")]
            [StringLength(150, ErrorMessage = "Biometric ID cannot exceed 150 characters.")]
            public string? BioMetricId { get; set; }

            [Required(ErrorMessage = "Please enter the full name.")]
            [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
            public string? StaffName { get; set; }

            [Required(ErrorMessage = "Please enter the Date of Birth.")]
            public DateTime? DOB { get; set; }

            [Required(ErrorMessage = "Please select the gender.")]
            [StringLength(25, ErrorMessage = "Gender cannot exceed 25 characters.")]
            public string? Gender { get; set; }

            [Required(ErrorMessage = "Please select the Designation.")]
            [StringLength(150, ErrorMessage = "Designation cannot exceed 150 characters.")]
            public string? Designation { get; set; }

            [Required(ErrorMessage = "Please select the Department.")]
            [StringLength(150, ErrorMessage = "Department cannot exceed 150 characters.")]
            public string? Department { get; set; }

            [Required(ErrorMessage = "Please enter the Date of Joining.")]
            public DateTime? DOJ { get; set; }

            [Required(ErrorMessage = "Please select the Status.")]
            [StringLength(15, ErrorMessage = "Status cannot exceed 15 characters.")]
            public string? Status { get; set; }

            // 2. Contact Details
            [Required(ErrorMessage = "Please enter the mobile number.")]
            [StringLength(13, ErrorMessage = "Mobile number cannot exceed 13 characters.")]
            [RegularExpression(@"^(\+?\d{1,4}[- ]?)?\d{6,14}$", ErrorMessage = "Please enter a valid mobile number.")]
            public string? PhoneNo { get; set; }

            [StringLength(50)]
            [RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", ErrorMessage = "Please enter a valid Gmail address.")]
            public string? Email { get; set; }

            [Required(ErrorMessage = "Please enter the present address.")]
            [StringLength(250, ErrorMessage = "Present address cannot exceed 250 characters.")]
            public string? PresentAddress { get; set; }

            [StringLength(250, ErrorMessage = "Permanent address cannot exceed 250 characters.")]
            public string? PermanentAddress { get; set; }

            [Required(ErrorMessage = "Please enter the City.")]
            [StringLength(150, ErrorMessage = "City name cannot exceed 150 characters.")]
            public string? City { get; set; }

            // 3. Family / Personal Info
            [StringLength(50, ErrorMessage = "Relation type cannot exceed 50 characters.")]
            public string? RelationType { get; set; }

            [StringLength(150, ErrorMessage = "Relation name cannot exceed 150 characters.")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only alphabets are allowed in relation name.")]
            public string? RelationName { get; set; }

            // 4. Language & Reporting
            [Required(ErrorMessage = "Please select the reporting person.")]
            [StringLength(25, ErrorMessage = "Reporting field cannot exceed 25 characters.")]
            public string? Reporting { get; set; }

            [StringLength(250, ErrorMessage = "Languages Read field cannot exceed 250 characters.")]
            public string? LanguagesRead { get; set; }

            [StringLength(250, ErrorMessage = "Languages Write field cannot exceed 250 characters.")]
            public string? LanguagesWrite { get; set; }

            [StringLength(250, ErrorMessage = "Languages Speak field cannot exceed 250 characters.")]
            public string? LanguagesSpeak { get; set; }

            // 5. Experience & Skills
            [Range(0, float.MaxValue, ErrorMessage = "Total experience must be a positive number.")]
            public float TotalExp { get; set; }

            [Range(0, float.MaxValue, ErrorMessage = "Relevant experience must be a positive number.")]
            public float ReleventExp { get; set; }

            [StringLength(25, ErrorMessage = "Criteria field cannot exceed 25 characters.")]
            public string? Critieria { get; set; }

            // 6. Work Time Config
            [StringLength(20)]
            [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Working hours must be in HH:mm format (00:00 to 23:59).")]
            public string? WorkingHrs { get; set; }

            [StringLength(20)]
            [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Grace hours must be in HH:mm format (00:00 to 23:59).")]
            public string? GraceHrs { get; set; }

            public bool OtCount { get; set; }

            // 7. Health Info
            [Range(0, float.MaxValue, ErrorMessage = "Height must be a positive number.")]
            public float Height { get; set; }

            [StringLength(50, ErrorMessage = "Blood group cannot exceed 50 characters.")]
            public string? BloodGroup { get; set; }

            // 8. Image & Notes
            public string? OtherDetails { get; set; }
            public byte[]? ImgUrl { get; set; }

            // 9. Government IDs
            [StringLength(25)]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "UAN must be a 12-digit number.")]
            public string? UANNo { get; set; }

            [StringLength(25)]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar must be a 12-digit number.")]
            public string? Aadhaar { get; set; }

            [StringLength(25)]
            [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN number format.")]
            public string? PAN { get; set; }

            [StringLength(250)]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "ESIC number must be a 10-digit number.")]
            public string? ESICodeNo { get; set; }

            [StringLength(250)]
            [RegularExpression(@"^[A-Z]{2,5}[0-9]{2,7}[A-Z0-9]{1,10}$", ErrorMessage = "Invalid PF number format.")]
            public string? PFCodeNo { get; set; }

            // 10. Bank Info
            [StringLength(25)]
            [RegularExpression(@"^\d{9,18}$", ErrorMessage = "Account number must be between 9 and 18 digits.")]
            public string? AccNo { get; set; }

            [StringLength(50)]
            [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$", ErrorMessage = "Invalid IFSC code format.")]
            public string? IFSC { get; set; }

            [StringLength(150)]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Bank name should contain only alphabets.")]
            public string? BankName { get; set; }

            [StringLength(250, ErrorMessage = "Branch name cannot exceed 250 characters.")]
            public string? BranchName { get; set; }

            [StringLength(250, ErrorMessage = "Bank address cannot exceed 250 characters.")]
            public string? BankAddress { get; set; }

            [StringLength(50, ErrorMessage = "Bank state cannot exceed 50 characters.")]
            public string? BankState { get; set; }

            // 11. Login/Password
            [StringLength(150, ErrorMessage = "Password cannot exceed 150 characters.")]
            public string? Password { get; set; }

            // 12. Audit Info
            [StringLength(40, ErrorMessage = "CreatedBy cannot exceed 40 characters.")]
            public string? CreatedBy { get; set; }

            public DateTime? CreatedDate { get; set; }

            [StringLength(40, ErrorMessage = "ModifiedBy cannot exceed 40 characters.")]
            public string? ModifiedBy { get; set; }

            public DateTime? ModifiedDate { get; set; }

            // 13. Related Sub-Collections
            public List<StaffEmergency> EmergencyContacts { get; set; } = new();
            public List<StaffFamilyDetails> FamilyMembers { get; set; } = new();
            public List<StaffEducation> EducationHistory { get; set; } = new();
        }

    }

}
