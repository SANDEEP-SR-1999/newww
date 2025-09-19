using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService
{
    public interface ICustomerService
    {
        Task<(bool CanDelete, string Message)> CanDeleteCustomerAsync(int custId);
    }
}
