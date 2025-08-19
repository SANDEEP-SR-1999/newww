using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.ViewModels
{
    public class CustomerVM
    {
        public int CustId { get; set; }
        public string CustName { get; set; }
        public string? CustAddress { get; set; }
        public string? CustContact { get; set; }
        public string? CustGstin { get; set; }
        public bool TaxValidate { get; set; }
        public string BusiType { get; set; }

        // Foreign key for Currency
        public int? CurrId { get; set; }

        public CurrencyVM? Currency { get; set; }


    }
}
