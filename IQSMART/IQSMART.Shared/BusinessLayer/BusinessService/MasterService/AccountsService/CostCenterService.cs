using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IAccountsService;
using IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.IMasterServices.IGeneralService;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.MasterService.AccountsService
{

    public class CostCenterService : ICostCenterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CostCenterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool CanDelete, string Message)> CanDeleteCostCenterAsync(int CostId)
        {
            try
            {

                // Enquiry
                bool hasEnquiry = await _unitOfWork.EnquirySalesSubs
                    .AnyAsync(es => es.CostCenterId == CostId);
                if (hasEnquiry)
                    return (false, "Can't delete. Project No. is referenced in Enquiry.");

                // Quotation
                bool hasQuote = await _unitOfWork.MfgQuoteSubs
                    .AnyAsync(q => q.CostId == CostId);
                if (hasQuote)
                    return (false, "Can't delete. Project No. is referenced in Quotation.");

                // Sales Order
                bool hasSalesOrder = await _unitOfWork.MfgPoSubs
                    .AnyAsync(so => so.CostId == CostId);
                if (hasSalesOrder)
                    return (false, "Can't delete. Project No. is referenced in Sales Order.");


                return (true, "Customer can be safely deleted.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking customer delete eligibility", ex);
            }
        }
    }

}
