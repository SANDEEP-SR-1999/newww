using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IInventoryService;
using IQSMART.Shared.Data.Inventory_Stock_;
using IQSMART.Shared.Data.Inventory_Stock_.StoreTransferNote;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.InventoryService
{
    public class StockManagerService : IStockManagerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CurrentUserService _userService;

        public StockManagerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // =========================
        // ADDITION
        // =========================
        public async Task AddStockAsync(int storeId, int itemId, decimal qty, decimal unitPrice, string batchNo, int screenCode, int subItemRefId, string referenceNo,
                                        DateTime refDate, string remarks)
        {
            var addition = new StockAdd
            {
                AddDate = DateTime.Now,
                StoreId = storeId,
                ItemId = itemId,
                AddQty = qty,
                BalQty = qty,
                UnitPrice = unitPrice,
                BatchNo = batchNo,
                ScreenCode = screenCode,
                SubItemRefID = subItemRefId,
                RefNo = referenceNo,
                RefDate = refDate,
                Remarks = remarks,
                AddedBy = await _userService.GetUsernameAsync(),
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.StockAdds.CreateAsync(addition);
            await _unitOfWork.SaveAsync();
        }

        // =========================
        // ISSUE
        // =========================
        public async Task IssueStockAsync(int storeId, int itemId, decimal qty, decimal unitPrice, string batchNo, int screenCode, int subItemRefId, string referenceNo,
                                        DateTime refDate, string remarks)
        {
            var issue = new StockIssue
            {
                IssueDate = DateTime.Now,
                StoreId = storeId,
                ItemId = itemId,
                IssueQty = qty,
                UnitPrice = unitPrice,
                BatchNo = batchNo,
                ScreenCode = screenCode,
                SubItemRefID = subItemRefId,
                RefNo = referenceNo,
                RefDate = refDate,
                Remarks = remarks,
                IssuedBy = await _userService.GetUsernameAsync(),
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.StockIssues.CreateAsync(issue);
            await _unitOfWork.SaveAsync();
        }

    }
}
