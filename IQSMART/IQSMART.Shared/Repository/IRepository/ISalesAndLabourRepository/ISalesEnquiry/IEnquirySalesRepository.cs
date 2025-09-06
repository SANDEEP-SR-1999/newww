using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry
{
    public interface IEnquirySalesRepository : IRepository<EnquirySales>
    {
        Task<bool> CancelEnquirySalesAsync(int EnquiryId);

        Task<bool> RevertEnquirySalesAsync(int EnquiryId);

        Task<List<EnquirySales>> to_Get_Customer_EnquiryList();

        public int Check_Attachment_Item(int itemId);

    }
}
