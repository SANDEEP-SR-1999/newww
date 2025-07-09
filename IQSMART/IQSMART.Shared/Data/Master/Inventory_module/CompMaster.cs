using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory_module
{
    public class CompMaster
    {
        [Key]
        public int CompId { get; set; }
        public int? ItemId { get; set; }

        [Required(ErrorMessage ="Please select Raw-Material")]
        public int? RMId { get; set; }

        [Precision(18,3)]
        [Required(ErrorMessage = "Please Enter Raw-Material Weight")]
        public decimal Weight { get; set; }
        public string? OtherDet { get; set; }
        public bool LabWORM { get; set; } = false;

    }
}
