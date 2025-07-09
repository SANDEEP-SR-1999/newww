using IQSMART.Shared.Data.Master.General;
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
    public class ItemSub
    {
        public int Id { get; set; }

        public int SlNo { get; set; }

        public int? ItemId { get; set; }

        public int? VendorId { get; set; }

        [ForeignKey(nameof(VendorId))]
        public Vendor Vendor { get; set; }

        public int? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        [Precision(18, 2)]
        [Required(ErrorMessage = "Please enter Item Rate")]
        public decimal Rate { get; set; }

        [Required(ErrorMessage = "Please Select Customer Or Vendor")]
        public int ClassId { get; set; } // 1 = Vendor, 2 = Customer
    }


}
