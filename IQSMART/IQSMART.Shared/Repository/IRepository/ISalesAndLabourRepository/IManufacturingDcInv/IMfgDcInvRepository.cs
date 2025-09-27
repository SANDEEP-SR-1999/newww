using IQSMART.Shared.Data.SalesAndLabour.SalesDcndInvoice;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IManufacturingDcInv
{
    public interface IMfgDcInvRepository : IRepository<MfgDcInv>
    {
        Task<IEnumerable<MfgDcInv>> GetAllWithItemsAsync();
        Task<string> GetLastDcNoAsync(string prefix);
    }
}
