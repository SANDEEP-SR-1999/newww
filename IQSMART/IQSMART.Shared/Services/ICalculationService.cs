using IQSMART.Shared.Utility_Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public interface ICalculationService
    {
        Task UpdateTotalsAsync(ICalculationDocument document);
    }
}
