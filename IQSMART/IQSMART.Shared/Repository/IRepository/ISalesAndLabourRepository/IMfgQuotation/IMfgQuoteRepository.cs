using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.SalesAndLabourRepository.MfgQuotation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation
{
    public interface IMfgQuoteRepository: IRepository<MfgQuote>
    {
        Task<IEnumerable<MfgQuote>> GetAllWithItemsAsync();
        Task<string> GetLastQuoteNoAsync(string suffix);
    }
}
