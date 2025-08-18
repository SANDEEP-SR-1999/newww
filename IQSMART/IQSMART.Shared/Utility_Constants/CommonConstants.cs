using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Utility_Constants
{
    public static class CommonConstants
    {
        public static readonly List<decimal> TaxRates = new()
        {
            0.000m, 0.100m, 0.250m, 1.000m, 1.500m,
            3.000m, 5.000m, 6.000m, 7.500m, 12.000m,
            18.000m, 28.000m
        };

        public static readonly List<string> TaxTypes = new()
        {
            "GST", "IGST"
        };
    }
}
