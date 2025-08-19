using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class CurrencyVM
    {
        public int CurrId { get; set; }
        public string CurrName { get; set; }   // Example: "Indian Rupee"
        public string CurrCode { get; set; }   // Example: "INR"
        public string? Symbol { get; set; }    // Example: "₹"
    }
}
