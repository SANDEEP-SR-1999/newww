using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data.Utilities
{
    public class AutoIncrement
    {
        [Key]
        public int Id { get; set; }
        public string ScreenName { get; set; }
        public int LastNumber { get; set; }
        public string Suffix { get; set; }
    }
}
