using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.ViewModels;
using IQSMART.Shared.ViewModels.MfgAndlabourViewModel.SalesEnquiryVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IEnquirySalesService
    {
        Task<Companydetails> get_Companydetails();
        Task<int> GetDecimalPlacesAsync();
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int custId, HashSet<int> usedCostCenterIds);
        Task<ItemVM?> GetItemByItemIdAsync(int? itemId);
        Task<int> GetCorrespondenceAttachmentsCountAsync(int refId, string refType);



        //Enquiry Related
        Task<EnquirySalesVM?> GetEnquiryDetailsByEnqId(int EnquiryId);
        Task<string> GetPrefixFromDb();
        Task<EnquirySalesVM> UpsertEnquirySales(EnquirySalesVM enquirySalesVM);
        Task DeleteEnqSubItemAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry);
        Task<List<EnquirySalesSubVM>> GetEnqSubByEnquiryIdAsync(int enqId);
        Task<bool> IsDuplicateEnquiryNoAsync(string EnquiryNo, int? EnquiryId = null, int? CustId = null);
        Task<IEnumerable<EnquirySalesVM>> GetAllEnquirySalesAsync();
        Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId);
        Task<bool> DeleteEnquiryAsync(int EnquiryId);
        Task<EnquirySalesSub> GetEnqSubItemDetailByEnqSubIdAsync(int subEnqId);

    }

}
