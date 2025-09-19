using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService
{
    public interface IItemService
    {
        Task<(bool CanDelete, string Message)> CanDeleteItemAsync(int itemId);
    }

}
