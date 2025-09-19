using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IInventoryService;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.InventoryService
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteItemAsync(int itemId)
        {
            try
            {
                //Enquiry
                bool hasEnquirySub = await _unitOfWork.EnquirySalesSubs
                    .AnyAsync(es => es.ItemId == itemId);
                if (hasEnquirySub)
                    return (false, "Cannot delete. Item is referenced in Enquiry Sales.");

                //Quotation
                bool hasQuoteSub = await _unitOfWork.MfgQuoteSubs
                    .AnyAsync(os => os.ItemId == itemId);
                if (hasEnquirySub)
                    return (false, "Cannot delete. Item is referenced in Enquiry Sales.");


                return (true, "Item can be safely deleted.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking item delete eligibility", ex);
            }
        }
    }

}
