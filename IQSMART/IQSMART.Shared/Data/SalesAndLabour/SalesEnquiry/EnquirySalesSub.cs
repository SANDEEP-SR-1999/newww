using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Inventory;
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
    public class EnquirySalesSub
    {
        [Key]
        public int EnquirySubId { get; set; }

        [Required]
        public int EnquiryId { get; set; }

        [ForeignKey(nameof(EnquiryId))]
        public EnquirySales EnquirySales { get; set; }

        public int SlNo { get; set; }

        [Required(ErrorMessage = "Please select Item,Item code should not be empty.")]
        public int ItemId { get; set; }
        [ForeignKey("ItemId")]
        public Item? Item { get; set; }

        [Required(ErrorMessage = "Please select Unit of Measurement")]
        public string UOM { get; set; }

        [Required(ErrorMessage = "Please enter a valid quantity. Quantity should not be empty.")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        [Precision(18, 3)]
        public decimal Qty { get; set; }



        [Precision(18, 4)]
        public decimal BalQty { get; set; }
        [Precision(18, 3)]
        public decimal Rate { get; set; }




        [StringLength(250, ErrorMessage = "Remark should not exceed 250 characters.")]
        public string? Remark { get; set; }

        public int? CostCenterId { get; set; }

        [ForeignKey("Id")]
        public CostCenter? CostCenter { get; set; }  // ← Make nullable




    }
}
