using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Master.General
{
    public class State
    {
        [Key]
        public int StateCode { get; set; }
        public string StateName { get; set; }
        public bool IsSystemDefined { get; set; } = false;
    }
}
    