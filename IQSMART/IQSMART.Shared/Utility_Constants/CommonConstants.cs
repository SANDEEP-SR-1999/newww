using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Utility_Constants
{
    public static class CommonConstants
    {
        public static readonly List<decimal> IGSTRates = new()
        {
            0.0000m, 0.1000m, 0.2500m, 1.0000m, 1.5000m,
            3.0000m, 5.0000m, 6.0000m, 7.5000m, 12.0000m,
            18.0000m, 28.0000m
        };

                public static readonly List<decimal> GSTRates = new()
        {
            0.0000m, 0.0500m, 0.1250m, 0.5000m, 0.7500m,
            1.5000m, 2.5000m, 3.0000m, 3.7500m, 6.0000m,
            9.0000m, 14.0000m
        };
    }

    
}
