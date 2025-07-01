using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.Inventory
{
    public class UOM
    {
        [Key]
        public string UnitCode { get; set; }

        public string? UnitDescription { get; set; }
        public bool IsSystemDefined { get; set; } = false;
    }
}
