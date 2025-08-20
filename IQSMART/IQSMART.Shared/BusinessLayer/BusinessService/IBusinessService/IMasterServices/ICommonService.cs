using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices
{
    public interface ICommonService
    {
        Task<IEnumerable<State>> GetStatesAsync();
        Task<IEnumerable<Currency>> GetCurrenciesAsync();
    }
}
