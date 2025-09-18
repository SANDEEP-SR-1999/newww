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
        Task<EnquirySalesVM?> GetEnquiryDetailsByEnqId(int EnquiryId);
        Task<Companydetails> get_Companydetails();
        Task<int> GetDecimalPlacesAsync();
        Task<CustomerVM?> GetCustomerByIdAsync(int custId);
        Task<List<ContactPerson>> GetContactPersonsAsync(int custId);
        Task<List<CostCenterVM>> GetCostCenterDetailsByCustId(int CustId);


        Task<string> GetPrefixFromDb();
        Task<EnquirySalesVM> UpsertEnquirySales(EnquirySalesVM enquirySalesVM);
        Task DeleteAndResequenceAsync(EnquirySalesSubVM subitem, EnquirySalesVM enquiry);
        Task<List<EnquirySalesSubVM>> GetEnqSubByEnquiryIdAsync(int enqId);
        Task<bool> IsDuplicateEnquiryNoAsync(string EnquiryNo, int? EnquiryId = null, int? CustId = null);
        Task<IEnumerable<EnquirySalesVM>> GetAllEnquirySalesAsync();
        Task<bool> HasAnyQuotationTransactionMadeAsync(int enquiryId);
        Task<bool> DeleteEnquiryAsync(int EnquiryId);




        Task<EnquirySales> CreateEnquiryAsync(EnquirySales enquiry);
        Task<EnquirySales> UpdateEnquiryAsync(EnquirySales enquiry);
        Task<List<ItemVM>> ToGetItemDetails();


        Task<bool> upDateEnquirSalesCancel(int EnquiryId);
        Task<bool> revertEnquirySales(int EnquiryId);
        public int Check_Attachment_Item(int itemId);
        Task RemoveEnquirySubItemAsync(int ItemId, int EnquiryId, int EnquirySubId);
        //Task<List<EnquirySalesSub>> ToGetEnuirySubWith_Items_CostCentre_Details();
    }

}
