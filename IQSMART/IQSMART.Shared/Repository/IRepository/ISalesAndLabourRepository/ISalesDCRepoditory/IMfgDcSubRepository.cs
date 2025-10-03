using IQSMART.Shared.Data.SalesAndLabour.SalesDC;
using IQSMART.Shared.Data.SalesAndLabour.SalesPo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesDCRepoditory
{
    public interface IMfgDcSubRepository : IRepository<MfgDcSub>
    {
        Task<List<MfgDcSub>> GetMfgSubDataByDcId(int dcId);
    }
}
