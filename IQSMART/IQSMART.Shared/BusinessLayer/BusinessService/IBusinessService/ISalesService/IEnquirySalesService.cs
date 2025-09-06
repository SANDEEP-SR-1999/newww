using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.BusinessLayer.BusinessService.IBusinessService.ISalesService
{
    public interface IEnquirySalesService
    {
        Task<EnquirySales?> GetEnquiryAsync(int EnquiryId);
        Task<bool> IsDuplicateEnquiryNoAsync(string EnquiryNo, int? EnquiryId = null, int? CustId = null);

        Task<EnquirySales> CreateEnquiryAsync(EnquirySales enquiry);
        Task<EnquirySales> UpdateEnquiryAsync(EnquirySales enquiry);
        Task<IEnumerable<EnquirySales>> GetAllEnquiryAsync(string? keyword = null);
        Task<bool> DeleteEnquiryAsync(int EnquiryId);

        Task<List<ItemVM>> ToGetItemDetails();

        Task<List<CostCenterVM>> ToCostCentreDetails(int CustId);

        Task<bool> Check_exist(int EnquiryId);

        Task<bool> upDateEnquirSalesCancel(int EnquiryId);
        Task<bool> revertEnquirySales(int EnquiryId);
        public int Check_Attachment_Item(int itemId);
        Task<List<EnquirySales>> to_Get_Customer_EnquiryList();
        Task<Companydetails> get_Companydetails();
        Task RemoveEnquirySubItemAsync(int ItemId, int EnquiryId, int EnquirySubId);
        //Task<List<EnquirySalesSub>> ToGetEnuirySubWith_Items_CostCentre_Details();
    }

}
