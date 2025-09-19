using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAccountsService
{
    public interface ICostCenterService
    {
        Task<(bool CanDelete, string Message)> CanDeleteCostCenterAsync(int CostId);
    }
}
