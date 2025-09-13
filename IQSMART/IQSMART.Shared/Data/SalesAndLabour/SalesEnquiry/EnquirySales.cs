using IQSMART.Shared.Data.Master.General;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry
{
    public class EnquirySales
    {
        [Key]
        public int EnquiryId { get; set; }

        [Required(ErrorMessage = "Enquiry No. should not be empty.")]
        [StringLength(30, ErrorMessage = "Enquiry No. cannot exceed 30 characters.")]
        public string EnquiryNo { get; set; }

        [Required(ErrorMessage = "Enquiry Date. should not be empty.")]
        public DateTime EnquiryDate { get; set; }= DateTime.Now;

        public DateTime EnquiryDateNow { get; set; } = DateTime.Now;

        [StringLength(10, ErrorMessage = "Prefix cannot exceed 10 characters.")]
        public string? Prefix { get; set; }

        [Required(ErrorMessage = "Please select Customer Is required.")]
        public int? CustId { get; set; }

        [ForeignKey("CustId")]
        public Customer Customer { get; set; }

        [NotMapped]
        public string CustomerName { get; set; }

        public int NoOfItems { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? MainRemarks { get; set; }

        [StringLength(80, ErrorMessage = "Kind Of Attention cannot exceed 80 characters.")]
        public string? KindOfAttention { get; set; }
        [Precision(18, 4)]
        public decimal TotalValue { get; set; }

        public bool EnquiryTally { get; set; } = false;
        public bool MfgORLab { get; set; } = true;
        public bool Cancel { get; set; }
        public DateTime? CancelDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? POCName { get; set; }
        public string? POCContactNo { get; set; }
        public DateTime? ExpactedReplayDate { get; set; }

        public ICollection<EnquirySalesSub> EnquirySalesSub { get; set; }
        //public List<EnquirySalesSub> EnquirySalesSubs { get; set; } = new();
    }
}
