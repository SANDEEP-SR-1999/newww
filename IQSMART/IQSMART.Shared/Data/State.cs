using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data
{
    public class State
    {
        [Key]
        public int StateId { get; set; }

        public int StateCode { get; set; }
        public string StateName { get; set; }

        public bool IsSystemDefined { get; set; } = false;
    }
}
    