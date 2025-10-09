using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService
{
    public interface IStockManagerService
    {
        Task AddStockAsync(int storeId, int itemId, decimal qty, decimal unitPrice, string batchNo, int screenCode, int subItemRefId, string referenceNo,
                                        DateTime refDate, string remarks);
        Task IssueStockAsync(int storeId, int itemId, decimal qty, decimal unitPrice, string batchNo, int screenCode, int subItemRefId, string referenceNo,
                                     DateTime refDate, string remarks);

    }
}
